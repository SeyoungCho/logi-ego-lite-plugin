namespace Loupedeck.EgoLitePlugin
{
    using System;

    // Base class for adjustments that press one shortcut per tick, in either direction.

    public abstract class ShortcutAdjustment : PluginDynamicAdjustment
    {
        // A fast spin can report many ticks at once; more key presses than this would only lag behind.
        private const Int32 MaxPressesPerEvent = 10;

        protected ShortcutAdjustment(String displayName, String description, String groupName, Boolean hasReset)
            : base(displayName, description, groupName, hasReset)
        {
        }

        protected abstract void Press(Boolean forward);

        protected override void ApplyAdjustment(String actionParameter, Int32 diff)
        {
            var presses = Math.Min(Math.Abs(diff), MaxPressesPerEvent);
            for (var i = 0; i < presses; i++)
            {
                this.Press(diff > 0);
            }
        }
    }

    public class ZoomAdjustment : ShortcutAdjustment
    {
        public ZoomAdjustment()
            : base("Zoom", "Zoom the page in or out; press to reset", Groups.Page, hasReset: true)
        {
        }

        protected override void Press(Boolean forward) =>
            this.Plugin.ClientApplication.SendKeyboardShortcut(forward ? VirtualKeyCode.Equals : VirtualKeyCode.Minus, Keys.Cmd);

        // Called when the reset command of the adjustment is executed.
        protected override void RunCommand(String actionParameter) =>
            this.Plugin.ClientApplication.SendKeyboardShortcut(VirtualKeyCode.Key0, Keys.Cmd);
    }

    public class SwitchTabAdjustment : ShortcutAdjustment
    {
        public SwitchTabAdjustment()
            : base("Switch Tab", "Move through the open tabs", Groups.Tabs, hasReset: false)
        {
        }

        protected override void Press(Boolean forward) =>
            this.Plugin.ClientApplication.SendKeyboardShortcut(VirtualKeyCode.Tab, forward ? Keys.Control : Keys.ControlShift);
    }

    public class HistoryAdjustment : ShortcutAdjustment
    {
        public HistoryAdjustment()
            : base("Back and Forward", "Move through the history of the tab", Groups.Navigation, hasReset: false)
        {
        }

        protected override void Press(Boolean forward) =>
            this.Plugin.ClientApplication.SendKeyboardShortcut(forward ? VirtualKeyCode.Oem6 : VirtualKeyCode.Oem4, Keys.Cmd);
    }
}
