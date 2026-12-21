namespace Loupedeck.EgoLitePlugin
{
    using System;

    // Opens a web address, chosen by the user in the action editor, in a new ego lite tab.

    public class OpenUrlCommand : ActionEditorCommand
    {
        private const String UrlControlName = "Url";

        public OpenUrlCommand()
        {
            this.Name = "OpenUrl";
            this.DisplayName = "Open URL";
            this.GroupName = Groups.Navigation;
            this.Description = "Open a web address in a new tab";

            this.ActionEditor.AddControlEx(
                new ActionEditorTextbox(UrlControlName, "URL:").SetRequired().SetPlaceholder("https://example.com"));
        }

        protected override Boolean RunCommand(ActionEditorActionParameters actionParameters)
        {
            if (!actionParameters.TryGetString(UrlControlName, out var text) || !TryGetWebUrl(text, out var url))
            {
                PluginLog.Warning("Open URL: the address is missing or is not a web address");
                return false;
            }

            return EgoLiteLauncher.OpenUrl(url);
        }

        // Accepts http and https addresses only; an address without a scheme is treated as https.
        internal static Boolean TryGetWebUrl(String text, out Uri url)
        {
            url = null;
            text = text?.Trim();
            if (String.IsNullOrEmpty(text))
            {
                return false;
            }

            if (!text.Contains("://", StringComparison.Ordinal))
            {
                text = "https://" + text;
            }

            return Uri.TryCreate(text, UriKind.Absolute, out url)
                && (url.Scheme == Uri.UriSchemeHttp || url.Scheme == Uri.UriSchemeHttps);
        }
    }
}
