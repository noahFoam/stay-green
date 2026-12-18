using System;
using System.Runtime.InteropServices;

class IdleProbe
{
    [StructLayout(LayoutKind.Sequential)]
    struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }
    [DllImport("user32.dll")]
    static extern bool GetLastInputInfo(ref LASTINPUTINFO l);

    static void Main(string[] args)
    {
        int secs = args.Length > 0 ? int.Parse(args[0]) : 10;
        int step = args.Length > 1 ? int.Parse(args[1]) : 1000;
        int n = secs * 1000 / step;
        for (int i = 0; i < n; i++)
        {
            LASTINPUTINFO l = new LASTINPUTINFO();
            l.cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO));
            GetLastInputInfo(ref l);
            uint idle = unchecked((uint)Environment.TickCount - l.dwTime);
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + " idle_ms=" + idle);
            System.Threading.Thread.Sleep(step);
        }
    }
}
