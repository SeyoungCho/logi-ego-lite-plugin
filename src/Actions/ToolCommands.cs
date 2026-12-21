namespace Loupedeck.EgoLitePlugin
{
    public class DeveloperToolsCommand : ShortcutCommand
    {
        public DeveloperToolsCommand()
            : base("Developer Tools", "Open or close the developer tools", Groups.Tools, VirtualKeyCode.KeyI, Keys.CmdOption)
        {
        }
    }

    public class JavaScriptConsoleCommand : ShortcutCommand
    {
        public JavaScriptConsoleCommand()
            : base("JavaScript Console", "Open the JavaScript console", Groups.Tools, VirtualKeyCode.KeyJ, Keys.CmdOption)
        {
        }
    }

    public class ViewSourceCommand : ShortcutCommand
    {
        public ViewSourceCommand()
            : base("View Source", "Show the source of the page", Groups.Tools, VirtualKeyCode.KeyU, Keys.CmdOption)
        {
        }
    }

    public class SettingsCommand : ShortcutCommand
    {
        public SettingsCommand()
            : base("Settings", "Open the browser settings", Groups.Tools, VirtualKeyCode.Comma, Keys.Cmd)
        {
        }
    }
}
