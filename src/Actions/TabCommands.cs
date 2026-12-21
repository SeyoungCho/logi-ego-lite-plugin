namespace Loupedeck.EgoLitePlugin
{
    public class NewTabCommand : ShortcutCommand
    {
        public NewTabCommand()
            : base("New Tab", "Open a new tab", Groups.Tabs, VirtualKeyCode.KeyT, Keys.Cmd)
        {
        }
    }

    public class CloseTabCommand : ShortcutCommand
    {
        public CloseTabCommand()
            : base("Close Tab", "Close the current tab", Groups.Tabs, VirtualKeyCode.KeyW, Keys.Cmd)
        {
        }
    }

    public class ReopenClosedTabCommand : ShortcutCommand
    {
        public ReopenClosedTabCommand()
            : base("Reopen Closed Tab", "Reopen the last closed tab", Groups.Tabs, VirtualKeyCode.KeyT, Keys.CmdShift)
        {
        }
    }

    public class NextTabCommand : ShortcutCommand
    {
        public NextTabCommand()
            : base("Next Tab", "Switch to the next tab", Groups.Tabs, VirtualKeyCode.Tab, Keys.Control)
        {
        }
    }

    public class PreviousTabCommand : ShortcutCommand
    {
        public PreviousTabCommand()
            : base("Previous Tab", "Switch to the previous tab", Groups.Tabs, VirtualKeyCode.Tab, Keys.ControlShift)
        {
        }
    }

    public class NewWindowCommand : ShortcutCommand
    {
        public NewWindowCommand()
            : base("New Window", "Open a new window", Groups.Tabs, VirtualKeyCode.KeyN, Keys.Cmd)
        {
        }
    }

    public class NewIncognitoWindowCommand : ShortcutCommand
    {
        public NewIncognitoWindowCommand()
            : base("New Incognito Window", "Open a new incognito window", Groups.Tabs, VirtualKeyCode.KeyN, Keys.CmdShift)
        {
        }
    }
}
