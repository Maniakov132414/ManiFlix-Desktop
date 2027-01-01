using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;

namespace ManiFlix;

internal sealed class WindowsColorDialog : Microsoft.Win32.CommonDialog
{
    [StructLayout(LayoutKind.Sequential)]
    struct Options
    {
        public int Size;
        public nint Owner, Instance;
        public int Result;
        public nint Custom;
        public int Flags;
        public nint Data, Callback, Template;
    }
    [DllImport("comdlg32.dll", EntryPoint = "ChooseColorW")]
    static extern bool ChooseColor(ref Options options);
    Color color;
    readonly int[] custom = Enumerable.Repeat(0xffffff, 16).ToArray();
    public override void Reset() => color = Colors.Black;
    internal Color? Pick(Window owner, Color start)
    {
        color = start;
        return ShowDialog(owner) == true ? color : null;
    }
    protected override bool RunDialog(nint owner)
    {
        var data = GCHandle.Alloc(custom, GCHandleType.Pinned);
        try
        {
            var options = new Options { Owner = owner, Size = Marshal.SizeOf<Options>(), Custom = data.AddrOfPinnedObject(), Result = color.R | color.G << 8 | color.B << 16, Flags = 3 };
            if (!ChooseColor(ref options)) return false;
            int v = options.Result;
            color = Color.FromRgb((byte)v, (byte)(v >> 8), (byte)(v >> 16)); return true;
        }
        finally { data.Free(); }
    }
}
