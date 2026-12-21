namespace Loupedeck.EgoLitePlugin
{
    public class BookmarkTabCommand : ShortcutCommand
    {
        public BookmarkTabCommand()
            : base("Bookmark Tab", "Bookmark the current tab", Groups.Library, VirtualKeyCode.KeyD, Keys.Cmd)
        {
        }
    }

    public class ToggleBookmarksBarCommand : ShortcutCommand
    {
        public ToggleBookmarksBarCommand()
            : base("Bookmarks Bar", "Show or hide the bookmarks bar", Groups.Library, VirtualKeyCode.KeyB, Keys.CmdShift)
        {
        }
    }

    public class BookmarkManagerCommand : ShortcutCommand
    {
        public BookmarkManagerCommand()
            : base("Bookmark Manager", "Open the bookmark manager", Groups.Library, VirtualKeyCode.KeyB, Keys.CmdOption)
        {
        }
    }

    public class HistoryCommand : ShortcutCommand
    {
        public HistoryCommand()
            : base("History", "Show the browsing history", Groups.Library, VirtualKeyCode.KeyY, Keys.Cmd)
        {
        }
    }

    public class DownloadsCommand : ShortcutCommand
    {
        public DownloadsCommand()
            : base("Downloads", "Show the downloads", Groups.Library, VirtualKeyCode.KeyJ, Keys.CmdShift)
        {
        }
    }

    public class ClearBrowsingDataCommand : ShortcutCommand
    {
        public ClearBrowsingDataCommand()
            : base("Clear Browsing Data", "Open the dialog that clears browsing data", Groups.Library, VirtualKeyCode.Back, Keys.CmdShift)
        {
        }
    }
}
