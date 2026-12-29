#nullable enable

#if TOOLS
using System;
using System.IO;
using System.Linq;
using Godot;

namespace UFeel
{
    [Tool]
    public partial class UFeelExportPlugin : EditorExportPlugin
    {
        private string? exportDirectory;
        private string? nativeFolder;

        public override string _GetName()
        {
            return "UFeel";
        }

        public override void _ExportBegin(string[] features, bool isDebug, string path, uint flags)
        {
            nativeFolder = NativeFolderFor(features);
            if (nativeFolder == null)
            {
                exportDirectory = null;
                return;
            }

            string output = Path.IsPathRooted(path) ? path : Path.Combine(ProjectSettings.GlobalizePath("res://"), path);
            exportDirectory = Path.GetDirectoryName(Path.GetFullPath(output));
        }

        private static string? NativeFolderFor(string[] features)
        {
            if (features.Contains("x86_64"))
            {
                if (features.Contains("linux"))
                    return UFeelPackagePaths.LinuxNativeFolder;

                if (features.Contains("windows"))
                    return UFeelPackagePaths.WindowsNativeFolder;
            }

            GD.PushWarning(
                "UFeel supports only Linux x86_64 and Windows x86_64. " +
                "The native library was not copied to this export.");
            return null;
        }

        public override void _ExportEnd()
        {
            if (exportDirectory == null || nativeFolder == null)
                return;

            string source = ProjectSettings.GlobalizePath(nativeFolder);
            string destination = Path.Combine(exportDirectory, UFeelPackagePaths.ExportFolder);
            foreach (string file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
            {
                string target = Path.Combine(destination, Path.GetRelativePath(source, file));
                Directory.CreateDirectory(Path.GetDirectoryName(target) ?? destination);
                File.Copy(file, target, true);
            }

            exportDirectory = null;
            nativeFolder = null;
        }
    }
}
#endif
