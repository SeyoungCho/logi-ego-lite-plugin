namespace Loupedeck.EgoLitePlugin
{
    using System;

    // Links the plugin to the ego lite browser, so that its profile is activated
    // when ego lite comes to the foreground.

    public class EgoLiteApplication : ClientApplication
    {
        public const String BundleName = "com.citrolabs.ego.lite";

        public EgoLiteApplication()
        {
        }

        // ego lite is supported on macOS only, so there is no Windows process to link to.
        protected override String GetProcessName() => "";

        protected override String GetBundleName() => BundleName;

        public override ClientApplicationStatus GetApplicationStatus() => ClientApplicationStatus.Unknown;
    }
}
