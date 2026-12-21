namespace Loupedeck.EgoLitePlugin
{
    using System;

    // Base class for commands that press one keyboard shortcut in ego lite.

    public abstract class ShortcutCommand : PluginDynamicCommand
    {
        private readonly VirtualKeyCode _key;
        private readonly ModifierKey _modifiers;

        protected ShortcutCommand(String displayName, String description, String groupName, VirtualKeyCode key, ModifierKey modifiers)
            : base(displayName, description, groupName)
        {
            this._key = key;
            this._modifiers = modifiers;
        }

        protected override void RunCommand(String actionParameter) =>
            this.Plugin.ClientApplication.SendKeyboardShortcut(this._key, this._modifiers);
    }

    // Names shared by the action classes.

    internal static class Groups
    {
        public const String Tabs = "Tabs and Windows";
        public const String Navigation = "Navigation";
        public const String Page = "Page";
        public const String Library = "Bookmarks and History";
        public const String Tools = "Tools";
        public const String Profiles = "Open Profile Window";
    }

    internal static class Keys
    {
        public const ModifierKey Cmd = ModifierKey.Command;
        public const ModifierKey CmdShift = ModifierKey.Command | ModifierKey.Shift;
        public const ModifierKey CmdOption = ModifierKey.Command | ModifierKey.Option;
        public const ModifierKey CmdControl = ModifierKey.Command | ModifierKey.Control;
        public const ModifierKey Control = ModifierKey.Control;
        public const ModifierKey ControlShift = ModifierKey.Control | ModifierKey.Shift;
    }
}
