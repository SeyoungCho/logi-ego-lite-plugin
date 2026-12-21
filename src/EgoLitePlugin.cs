namespace Loupedeck.EgoLitePlugin
{
    using System;

    // Plugin-level logic. All actions live in the Actions folder.

    public class EgoLitePlugin : Plugin
    {
        // The actions send keyboard shortcuts to ego lite, so this is not an API-only plugin.
        public override Boolean UsesApplicationApiOnly => false;

        // This is an application plugin: it is linked to ego lite by EgoLiteApplication.
        public override Boolean HasNoApplication => false;

        public EgoLitePlugin()
        {
            PluginLog.Init(this.Log);
        }

        public override void Load()
        {
        }

        public override void Unload()
        {
        }
    }
}
