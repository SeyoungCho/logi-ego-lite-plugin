namespace Loupedeck.EgoLitePlugin
{
    public class FindInPageCommand : ShortcutCommand
    {
        public FindInPageCommand()
            : base("Find in Page", "Search for text on the page", Groups.Page, VirtualKeyCode.KeyF, Keys.Cmd)
        {
        }
    }

    public class PrintPageCommand : ShortcutCommand
    {
        public PrintPageCommand()
            : base("Print Page", "Print the page", Groups.Page, VirtualKeyCode.KeyP, Keys.Cmd)
        {
        }
    }

    public class SavePageCommand : ShortcutCommand
    {
        public SavePageCommand()
            : base("Save Page", "Save the page as a file", Groups.Page, VirtualKeyCode.KeyS, Keys.Cmd)
        {
        }
    }

    public class ZoomInCommand : ShortcutCommand
    {
        public ZoomInCommand()
            : base("Zoom In", "Make the page larger", Groups.Page, VirtualKeyCode.Equals, Keys.Cmd)
        {
        }
    }

    public class ZoomOutCommand : ShortcutCommand
    {
        public ZoomOutCommand()
            : base("Zoom Out", "Make the page smaller", Groups.Page, VirtualKeyCode.Minus, Keys.Cmd)
        {
        }
    }

    public class ResetZoomCommand : ShortcutCommand
    {
        public ResetZoomCommand()
            : base("Reset Zoom", "Show the page at its actual size", Groups.Page, VirtualKeyCode.Key0, Keys.Cmd)
        {
        }
    }

    public class ToggleFullScreenCommand : ShortcutCommand
    {
        public ToggleFullScreenCommand()
            : base("Full Screen", "Enter or leave full screen", Groups.Page, VirtualKeyCode.KeyF, Keys.CmdControl)
        {
        }
    }
}
