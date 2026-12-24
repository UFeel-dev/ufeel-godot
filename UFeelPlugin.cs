#nullable enable

#if TOOLS
using System.IO;
using Godot;

namespace UFeel
{
    [Tool]
    public partial class UFeelPlugin : EditorPlugin
    {
        private const string AutoloadName = "UFeelAPI";
        private const string AutoloadPath = "res://addons/ufeel/Runtime/UFeelAPI.cs";
        private const string VersionFile = "res://addons/ufeel/UFEEL_VERSION";

        private UFeelExportPlugin? exporter;

        public override void _EnablePlugin()
        {
            AddAutoloadSingleton(AutoloadName, AutoloadPath);
        }

        public override void _DisablePlugin()
        {
            RemoveAutoloadSingleton(AutoloadName);
        }

        public override void _EnterTree()
        {
            exporter = new UFeelExportPlugin();
            AddExportPlugin(exporter);
            CheckPinnedVersion();
        }

        public override void _ExitTree()
        {
            if (exporter == null)
                return;

            RemoveExportPlugin(exporter);
            exporter = null;
        }

        private static void CheckPinnedVersion()
        {
            string file = ProjectSettings.GlobalizePath(VersionFile);
            string pinned = File.Exists(file) ? File.ReadAllText(file).Trim() : "missing";
            if (pinned != NativeVersion.Required)
            {
                GD.PushError(
                    $"The UFeel addon is pinned to {pinned} (UFEEL_VERSION) but holds the C# adapter of UFeel {NativeVersion.Required}: " +
                    "run addons/ufeel/tools/update-ufeel.sh.");
            }
        }
    }
}
#endif
