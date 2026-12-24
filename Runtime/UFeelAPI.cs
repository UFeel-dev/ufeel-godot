#nullable enable

using System;
using System.IO;
using System.Runtime.InteropServices;
using Godot;

namespace UFeel
{
    public sealed partial class UFeelAPI : Node
    {
        private static readonly RuleSet Rules = new() { ErrorHandler = LogException };
        private static readonly UFeelFrameCapture FrameCapture = new();

        private static UFeelAPI? instance;
        private static UFeelSession? session;
        private static UFeelPackageLayout? layout;
        private static PeopleRecognition? people;
        private static UFeelSnapshot frameSnapshot = UFeelSnapshot.Initial;
        private static ulong frameSnapshotFrame = ulong.MaxValue;
        private static bool resolverRegistered;
        private static string? startError;
        private static string? requiredVersion;
        private static PerformanceMode performance;

        /// <remarks>Null when the native library failed to start or the player has not consented yet.</remarks>
        public static UFeelSession? Session => session;

        public static bool IsAvailable => session != null;

        /// <summary>Gets or sets how much processor time UFeel takes from the game, at any time.</summary>
        public static PerformanceMode Performance
        {
            get => performance;
            set
            {
                performance = value;
                if (session != null)
                    session.Scheduler.Mode = value;
            }
        }

        /// <summary>Gets why UFeel failed to start, null when it started or has not started yet.</summary>
        public static string? StartError => startError;

        /// <summary>Refuses to run UFeel unless the addon is pinned to <paramref name="version"/>, the ufeel version of the host.</summary>
        /// <remarks>Call it from an autoload listed before UFeelAPI, so that UFeel never starts with another version.</remarks>
        /// <param name="version">The exact ufeel version the host is written for, e.g. 2.3.0.</param>
        public static void RequireVersion(string version)
        {
            requiredVersion = version;
            if (VersionMismatch() is not { } mismatch)
                return;

            if (session != null)
                Shutdown();

            Refuse(mismatch);
        }

        /// <summary>Gets the video played instead of the camera, from <c>--ufeel-video PATH</c> or <c>UFEEL_VIDEO</c>.</summary>
        public static string? DemoVideo { get; } = FindDemoVideo();

        /// <summary>Gets <see cref="UFeelStatus.CameraUnavailable"/> while the camera is unplugged or used by another app.</summary>
        public static UFeelStatus FrameStatus => Snapshot.FrameStatus;

        /// <summary>Gets the session status message, null when the last step succeeded.</summary>
        public static string? StatusMessage => Snapshot.Message;

        internal static UFeelSnapshot Snapshot
        {
            get
            {
                ulong frame = Engine.GetProcessFrames();
                if (frame != frameSnapshotFrame)
                {
                    frameSnapshot = session?.Latest ?? UFeelSnapshot.Initial;
                    frameSnapshotFrame = frame;
                }

                return frameSnapshot;
            }
        }

        private static float UnscaledTime => Time.GetTicksMsec() / 1000f;

        public static FeatureTiming Timing(DetectionType feature)
        {
            UFeelSnapshot snapshot = Snapshot;
            return feature switch
            {
                DetectionType.Emotions => snapshot.EmotionsTiming,
                DetectionType.EyeTracking => snapshot.EyeTrackingTiming,
                DetectionType.HandTracking => snapshot.HandTrackingTiming,
                DetectionType.BodyTracking => snapshot.BodyTrackingTiming,
                DetectionType.FaceRecognition => snapshot.FaceRecognitionTiming,
                DetectionType.SpeechToText => snapshot.SpeechToTextTiming,
                DetectionType.HeartRate => snapshot.HeartRateTiming,
                _ => default,
            };
        }

        public static RuleKey AddRule(Func<bool> condition, Action action, bool onlyOnce)
        {
            return Rules.Add(condition, action, onlyOnce);
        }

        public static void RemoveRule(RuleKey key) => Rules.Remove(key);

        public override void _EnterTree()
        {
            if (instance != null && instance != this)
            {
                QueueFree();
                return;
            }

            instance = this;
            ProcessMode = ProcessModeEnum.Always;
            ProcessPriority = -1000;
            Begin();
        }

        public override void _ExitTree()
        {
            if (instance != this)
                return;

            Shutdown();
            Rules.Clear();
            instance = null;
        }

        public override void _Process(double delta)
        {
            SpeechToText.RaiseMicrophonesChanged();
            CameraFeed.Upload();
            FaceRecognition.Update();
            Rules.Evaluate();
        }

        internal static UFeelSnapshot Read(DetectionType feature)
        {
            session?.Demand.Request(feature);
            return Snapshot;
        }

        internal static void LogException(Exception exception)
        {
            GD.PushError(exception.ToString());
        }

        private static void Begin()
        {
            if (Consent.IsGiven)
                StartUFeel();
        }

        private static void StartUFeel()
        {
            if (session != null || instance == null)
                return;

            if (VersionMismatch() is { } mismatch)
            {
                Refuse(mismatch);
                return;
            }

            try
            {
                startError = null;
                StartSession();
            }
            catch (Exception exception) when (exception is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException or IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
            {
                startError = exception.Message;
                GD.PushError($"UFeel is unavailable: {exception.Message}");
                LogException(exception);
            }
        }

        private static string? VersionMismatch()
        {
            return requiredVersion == null || requiredVersion == NativeVersion.Required
                ? null
                : $"this game needs UFeel {requiredVersion}, the UFeel addon is pinned to {NativeVersion.Required}";
        }

        private static void Refuse(string reason)
        {
            startError = reason;
            GD.PushError($"UFeel is unavailable: {reason}");
        }

        private static void RequirePinnedNativeLibrary()
        {
            string? native = NativeVersion.Loaded();
            if (native != NativeVersion.Required)
            {
                throw new InvalidOperationException(
                    $"the UFeel native library is version {native ?? "older than 2.0.0"}, the UFeel addon is pinned to {NativeVersion.Required}");
            }
        }

        private static void StartSession()
        {
            string root = UFeelPackagePaths.NativeRoot;
            RegisterNativeLibrary(Path.Combine(root, UFeelPackagePaths.LibraryFile));
            RequirePinnedNativeLibrary();

            UFeelLog.SetHandler(LogNative);
            FrameSource source = DemoVideo is null ? FrameSource.Camera() : FrameSource.VideoFile(DemoVideo);
            layout = SpeechToText.LayoutFor(root);
            UFeelProcessor processor = new(layout, source);
            try
            {
                processor.SetHeartRatePairingCode(HeartRate.PairingCode);
                EyeTrackingCalibrationProfileStore eyeTrackingProfiles = EyeTrackingCalibrationProfileStore.CreateDefault();
                EmotionCalibrationProfileStore emotionProfiles = EmotionCalibrationProfileStore.CreateDefault();
                UFeelSession starting = new(processor, frameObserver: FrameCapture);
                starting.Scheduler.Mode = performance;
                PeopleRecognition recognition = new(starting, PeopleStore.CreateDefault(), eyeTrackingProfiles, emotionProfiles);
                FaceRecognition.Start(recognition, processor);
                processor.SetEyeTrackingHeadWeight(EyeTracking.HeadWeight);
                HandTracking.Configure(processor);
                GD.Print(
                    $"UFeel started (eye-tracking profile: {recognition.EyeTrackingProfile}, {eyeTrackingProfiles.Path}, " +
                    $"emotion profile: {recognition.EmotionProfile}, {emotionProfiles.Path}" +
                    (DemoVideo is null ? ")" : $", demo video: {DemoVideo})"));

                session = starting;
            }
            catch
            {
                FaceRecognition.Stop();
                processor.Dispose();
                throw;
            }

            SpeechToText.WatchMicrophones(session);
            session.Start();
            SpeechToText.RestoreMicrophone(session);
            Cameras.Restore(session);
        }

        private static void LogNative(UFeelLogLevel level, string message)
        {
            string text = "UFeel: " + message;
            switch (level)
            {
                case UFeelLogLevel.Error:
                    GD.PushError(text);
                    break;
                case UFeelLogLevel.Warning:
                    GD.PushWarning(text);
                    break;
                default:
                    GD.Print(text);
                    break;
            }
        }

        private static string? FindDemoVideo()
        {
            string[] arguments = [.. OS.GetCmdlineArgs(), .. OS.GetCmdlineUserArgs()];
            for (int i = 0; i < arguments.Length; i++)
            {
                if (arguments[i] == "--ufeel-video" && i + 1 < arguments.Length)
                    return NullIfBlank(arguments[i + 1]);

                if (arguments[i].StartsWith("--ufeel-video=", StringComparison.Ordinal))
                    return NullIfBlank(arguments[i]["--ufeel-video=".Length..]);
            }

            return NullIfBlank(System.Environment.GetEnvironmentVariable("UFEEL_VIDEO"));
        }

        private static string? NullIfBlank(string? path) => string.IsNullOrWhiteSpace(path) ? null : path;

        private static void RegisterNativeLibrary(string library)
        {
            if (resolverRegistered)
                return;

            NativeLibrary.SetDllImportResolver(
                typeof(UFeelAPI).Assembly,
                (name, _, _) => name == Interop.NativeMethods.Library ? NativeLibrary.Load(library) : IntPtr.Zero);
            resolverRegistered = true;
        }

        private static void Shutdown()
        {
            EyeTracking.CancelCalibration();
            Emotion.CancelCalibration();
            FaceRecognition.Stop();
            UFeelSession? running = session;
            session = null;
            frameSnapshotFrame = ulong.MaxValue;

            running?.Dispose();
            CameraFeed.Release();
            if (running != null)
                UFeelLog.SetHandler(null);
        }
    }
}
