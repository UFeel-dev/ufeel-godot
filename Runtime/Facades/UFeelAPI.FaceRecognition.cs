#nullable enable

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

namespace UFeel
{
    public sealed partial class UFeelAPI
    {
        /// <summary>Recognizes the players who asked to be remembered, and gives each one their own calibrations. Off by default.</summary>
        public static class FaceRecognition
        {
            private const string PreferenceKey = "FaceRecognition";

            /// <summary>Raised when another player is recognized, with 0 for somebody who is not remembered.</summary>
            public static event Action<uint>? PersonChanged;

            public static bool IsSupported => people?.IsSupported ?? false;

            /// <summary>Gets or sets whether players are recognized. Saved for the next start.</summary>
            public static bool IsEnabled
            {
                get => UFeelPreferences.GetString(PreferenceKey) == "1";
                set
                {
                    if (value)
                        UFeelPreferences.SetString(PreferenceKey, "1");
                    else
                        UFeelPreferences.Remove(PreferenceKey);

                    people?.SetEnabled(value);
                }
            }

            /// <summary>Gets or sets whether the calibrations may change now. Set it to false during a round.</summary>
            public static bool CanChangePerson { get; set; } = true;

            public static FaceRecognitionResult Current => Snapshot.FaceRecognition;

            /// <summary>Gets the player whose calibrations are used, 0 for the shared ones.</summary>
            public static uint PersonId => people?.PersonId ?? 0;

            public static IReadOnlyList<uint> People => people?.People ?? Array.Empty<uint>();

            public static bool IsRemembering => people?.IsRemembering ?? false;

            /// <summary>
            /// Records the face closest to the camera. Returns the player, 0 when cancelled. Ask them first, this is biometric data.
            /// </summary>
            public static Task<uint> RememberAsync() => Running().RememberAsync();

            public static void CancelRemembering() => people?.CancelRemembering();

            /// <summary>Gets the name given to this player, null without one.</summary>
            public static string? NameOf(uint person) => people?.NameOf(person);

            /// <summary>An empty name removes it. False for an unknown player or when the file could not be changed.</summary>
            public static bool Rename(uint person, string name) => people?.Rename(person, name) ?? false;

            /// <summary>Removes the face, name and calibrations of this player. False when a file could not be changed.</summary>
            public static Task<bool> ForgetAsync(uint person) => Running().ForgetAsync(person);

            /// <summary>Removes every face, name and calibration. False when a file could not be removed.</summary>
            public static Task<bool> ForgetEveryoneAsync() => Running().ForgetEveryoneAsync();

            internal static void Start(PeopleRecognition recognition, UFeelProcessor processor)
            {
                recognition.Load(processor);
                recognition.Failed += LogException;
                recognition.PersonChanged += OnPersonChanged;
                people = recognition;
                ReadCalibrations();
                if (IsEnabled && recognition.IsSupported)
                    recognition.SetEnabled(true);
            }

            internal static void Update()
            {
                people?.Update(CanChangePerson && !EyeTracking.IsCalibrating && !Emotion.IsCalibrating);
            }

            internal static void Stop()
            {
                people?.Dispose();
                people = null;
            }

            internal static bool Erase()
            {
                UFeelPreferences.Remove(PreferenceKey);
                PeopleStore store = PeopleStore.CreateDefault();
                if (store.Remove())
                    return true;

                GD.PushError($"The remembered players could not be removed from {store.Path}");
                return false;
            }

            internal static void ReadCalibrations()
            {
                EyeTracking.Calibrated = people?.EyeTrackingProfile == ProfileLoadResult.Loaded;
                Emotion.Calibrated = people?.EmotionProfile == ProfileLoadResult.Loaded;
            }

            private static PeopleRecognition Running() => people ?? throw new InvalidOperationException("UFeel is unavailable.");

            private static void OnPersonChanged(uint person)
            {
                ReadCalibrations();
                PersonChanged?.Invoke(person);
            }
        }
    }
}
