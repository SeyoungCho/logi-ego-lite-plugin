namespace Loupedeck.EgoLitePlugin
{
    using System;

    // Opens a new ego lite window with one of the user's browser profiles.
    // Each profile is offered as a separate parameter of the command.

    public class OpenProfileWindowCommand : PluginDynamicCommand
    {
        public OpenProfileWindowCommand()
            : base()
        {
            // Profile names are the user's own text, so they are not sent to translation.
            this.SetLocalizeParameters(false);
        }

        // The profile list is read when the plugin is loaded. A profile created later
        // appears after Logi Plugin Service restarts or the plugin is reloaded.
        protected override Boolean OnLoad()
        {
            foreach (var (directory, name) in EgoLiteProfiles.Read())
            {
                this.AddParameter(directory, name, Groups.Profiles);
            }

            return true;
        }

        protected override void RunCommand(String actionParameter)
        {
            if (!EgoLiteProfiles.IsUserProfileDirectory(actionParameter))
            {
                PluginLog.Warning("Open Profile Window: unknown profile");
                return;
            }

            EgoLiteLauncher.OpenProfileWindow(actionParameter);
        }
    }
}
