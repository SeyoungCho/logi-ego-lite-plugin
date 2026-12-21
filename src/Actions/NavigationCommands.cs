namespace Loupedeck.EgoLitePlugin
{
    public class BackCommand : ShortcutCommand
    {
        public BackCommand()
            : base("Back", "Go to the previous page", Groups.Navigation, VirtualKeyCode.Oem4, Keys.Cmd)
        {
        }
    }

    public class ForwardCommand : ShortcutCommand
    {
        public ForwardCommand()
            : base("Forward", "Go to the next page", Groups.Navigation, VirtualKeyCode.Oem6, Keys.Cmd)
        {
        }
    }

    public class ReloadCommand : ShortcutCommand
    {
        public ReloadCommand()
            : base("Reload", "Reload the page", Groups.Navigation, VirtualKeyCode.KeyR, Keys.Cmd)
        {
        }
    }

    public class HardReloadCommand : ShortcutCommand
    {
        public HardReloadCommand()
            : base("Hard Reload", "Reload the page, ignoring the cache", Groups.Navigation, VirtualKeyCode.KeyR, Keys.CmdShift)
        {
        }
    }

    public class FocusAddressBarCommand : ShortcutCommand
    {
        public FocusAddressBarCommand()
            : base("Focus Address Bar", "Move the cursor to the address bar", Groups.Navigation, VirtualKeyCode.KeyL, Keys.Cmd)
        {
        }
    }
}
