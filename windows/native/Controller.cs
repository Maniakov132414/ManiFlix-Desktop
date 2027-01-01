using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
namespace ManiFlix;

public partial class Shell
{
    [StructLayout(LayoutKind.Sequential)]
    struct PadState { public uint Packet; public ushort Buttons; public byte Lt, Rt; public short X, Y, Rx, Ry; }
    [DllImport("xinput1_4.dll", ExactSpelling = true)]
    static extern uint XInputGetState(uint slot, out PadState state);
    void EnableController()
    {
        ushort previous = 0; long repeatAt = 0;
        var timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromMilliseconds(500);
        Closed += (_, _) => timer.Stop();
        timer.Tick += (_, _) =>
        {
            if (!IsActive || !IsEnabled) { previous = 0; return; }
            PadState state = default;
            uint slot = 0;
            try { while (slot < 4 && XInputGetState(slot, out state) != 0) slot++; }
            catch (DllNotFoundException) { timer.Stop(); return; }
            if (slot == 4) { timer.Interval = TimeSpan.FromMilliseconds(700); previous = 0; return; }
            timer.Interval = TimeSpan.FromMilliseconds(32);
            ushort key = state.Buttons;
            if (Math.Abs((int)state.X) > 19000) key |= (ushort)(state.X < 0 ? 4 : 8);
            if (Math.Abs((int)state.Y) > 19000) key |= (ushort)(state.Y < 0 ? 2 : 1);
            int down = key & ~previous;
            long now = Environment.TickCount64;
            if ((down & 15) != 0) repeatAt = now + 400;
            else if ((key & 15) != 0 && now >= repeatAt) { down |= key & 15; repeatAt = now + 150; }
            previous = key;
            if (down != 0) Controller(down);
        };
        timer.Start();
    }
    void Controller(int key)
    {
        bool Is(int bit) => (key & bit) != 0;
        bool stage = Movie.IsVisible || tab == Tab.Playing;
        if (Is(8192))
        {
            if (Overlay.IsVisible) DismissOverlay();
            else if (Movie.IsVisible) Stop();
            else if (full) Fullscreen();
            else if (tab == Tab.Playing) Navigate(Tab.Music);
            else if (tab == Tab.Detail) Navigate(origin, oldQuery, oldPage, previousScroll);
            else if (tab == Tab.Music && shelfDetail != null) BackToExplore();
            else Navigate(Tab.Home);
            return;
        }
        if (!Overlay.IsVisible && stage)
        {
            if (Is(4096)) Toggle();
            else if (Is(16384)) Fullscreen();
            else if (Is(32768)) Captions();
            else if (Is(4) || Is(8)) Relative(Is(4) ? -5 : 5);
            else if (Is(1) || Is(2)) Volume.Value += Is(1) ? 5 : -5;
            else if (Is(256) || Is(512)) { int dir = Is(256) ? -1 : 1; if (Movie.IsVisible) StepEpisode(dir); else Advance(dir); }
            else if (Is(16) && Movie.IsVisible && skip?.IsVisible == true) Jump((long)(destination * 1000) + 100);
            return;
        }
        if (!Overlay.IsVisible)
        {
            if (Is(32768)) { Query.Focus(); return; }
            if (Is(16384)) { Fullscreen(); return; }
            if (Is(256) || Is(512))
            {
                List<Tab> tabs = [Tab.Home, Tab.Music, Tab.Library, Tab.Settings, Tab.Account];
                if (prefs.Secret) tabs.Add(Tab.Secret);
                if (adminVisible && Catalog.Token != null) tabs.Add(Tab.Admin);
                int idx = Math.Max(0, tabs.IndexOf(tab));
                Navigate(tabs[(idx + (Is(256) ? tabs.Count - 1 : 1)) % tabs.Count]); return;
            }
        }
        var focused = Keyboard.FocusedElement as FrameworkElement;
        var root = Overlay.IsVisible ? (FrameworkElement)Overlay : Page;
        if (focused == null || focused == this || !focused.IsVisible || (Overlay.IsVisible && !Overlay.IsAncestorOf(focused)))
        {
            root.MoveFocus(new TraversalRequest(FocusNavigationDirection.First)); return;
        }
        if (Is(4096) && focused is Button button && button.IsEnabled) button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        if ((key & 15) == 0) return;
        var direction = Is(1) ? FocusNavigationDirection.Up : Is(2) ? FocusNavigationDirection.Down : Is(4) ? FocusNavigationDirection.Left : FocusNavigationDirection.Right;
        focused.MoveFocus(new TraversalRequest(direction));
        (Keyboard.FocusedElement as FrameworkElement)?.BringIntoView();
    }
}
