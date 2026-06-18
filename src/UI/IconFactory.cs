using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Amphetamine.UI;

/// <summary>
/// Draws the tray icon at runtime as a pill (capsule) shape, so the app needs no
/// binary .ico resource. Three variants communicate state at a glance:
///   * inactive            -> grey outline
///   * active, display on  -> bright blue fill
///   * active, system only -> muted blue fill (display may sleep / lock)
/// </summary>
internal static class IconFactory
{
    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr handle);

    public static Icon Create(bool active, bool displayOn)
    {
        const int size = 32;
        using var bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using var path = CapsulePath(size);

            if (active)
            {
                Color fill = displayOn
                    ? Color.FromArgb(255, 64, 156, 255)   // bright blue
                    : Color.FromArgb(255, 130, 170, 205); // muted blue-grey
                using var brush = new SolidBrush(fill);
                g.FillPath(brush, path);
                using var pen = new Pen(Color.FromArgb(255, 30, 90, 160), 1.5f);
                g.DrawPath(pen, path);
            }
            else
            {
                using var pen = new Pen(Color.FromArgb(220, 150, 150, 150), 3f);
                g.DrawPath(pen, path);
            }
        }

        IntPtr handle = bmp.GetHicon();
        try
        {
            // Clone() copies the bitmap data into a managed icon, so we can
            // safely destroy the GDI handle without invalidating the result.
            using var temp = Icon.FromHandle(handle);
            return (Icon)temp.Clone();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    private static GraphicsPath CapsulePath(int size)
    {
        float w = size * 0.74f; // length
        float h = size * 0.34f; // thickness
        float left = -w / 2f;
        float top = -h / 2f;

        var path = new GraphicsPath();
        path.AddArc(left, top, h, h, 90, 180);          // left cap
        path.AddArc(left + w - h, top, h, h, 270, 180); // right cap
        path.CloseFigure();

        using var m = new Matrix();
        m.Translate(size / 2f, size / 2f);
        m.Rotate(-40f);
        path.Transform(m);
        return path;
    }
}
