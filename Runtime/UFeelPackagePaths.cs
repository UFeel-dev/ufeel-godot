#nullable enable

using System.IO;
using Godot;

namespace UFeel
{
    public static class UFeelPackagePaths
    {
        public const string LinuxNativeFolder = "res://addons/ufeel/native/linux-x86_64";

        public const string WindowsNativeFolder = "res://addons/ufeel/native/windows-x86_64";

        public const string ExportFolder = "ufeel";

        public static string NativeFolder => IsWindows ? WindowsNativeFolder : LinuxNativeFolder;

        public static string LibraryFile => IsWindows ? "ufeel_wrapper.dll" : "libufeel_wrapper.so";

        public static string NativeRoot => OS.HasFeature("template")
            ? Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath()) ?? string.Empty, ExportFolder)
            : ProjectSettings.GlobalizePath(NativeFolder);

        private static bool IsWindows => OS.GetName() == "Windows";
    }
}
