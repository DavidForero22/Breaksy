// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WpfApplication = System.Windows.Application;
using WpfMedia = System.Windows.Media;

namespace Breaksy.Services;

/// <summary>
/// Paints the tray menu (WinForms) with the current theme: colours come from the WPF palette,
/// the text uses the embedded Figtree font and the icons are drawn from the same geometries as the
/// character's menu. <see cref="Refresh"/> reads everything again after a theme change.
/// </summary>
public sealed class TrayMenuRenderer : ToolStripRenderer
{
    /// <summary>Marks an item drawn in the danger colour (Close).</summary>
    public const string DangerTag = "Danger";

    private Color _background, _text, _muted, _disabled, _hover, _border, _danger;

    public TrayMenuRenderer() => Refresh();

    public Color BorderColor => _border;

    public void Refresh()
    {
        _background = Read("RaisedBrush", Color.White);
        _text = Read("TextBrush", Color.Black);
        _muted = Read("MutedTextBrush", Color.DimGray);
        _disabled = Read("DisabledTextBrush", Color.Gray);
        _hover = Read("HoverBrush", Color.Gainsboro);
        _border = Read("BorderBrush", Color.Silver);
        _danger = Read("DangerBrush", Color.Firebrick);
    }

    private static Color Read(string key, Color fallback) =>
        WpfApplication.Current?.TryFindResource(key) is WpfMedia.SolidColorBrush brush
            ? Color.FromArgb(brush.Color.A, brush.Color.R, brush.Color.G, brush.Color.B)
            : fallback;

    /// <summary>Icon colour for normal items and for <see cref="DangerTag"/> items.</summary>
    public Color IconColor(bool danger) => danger ? _danger : _muted;

    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e) => e.Graphics.Clear(_background);

    // Windows 11 draws the border itself (see ApplyWindowStyle); a plain one is drawn only when it can't
    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        if (e.ToolStrip.Tag is true) return;
        using var pen = new Pen(_border);
        e.Graphics.DrawRectangle(pen, 0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
    }

    protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        if (!e.Item.Selected || !e.Item.Enabled) return;

        var rect = new Rectangle(4, 1, e.Item.Width - 8, e.Item.Height - 2);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = RoundedRect(rect, 8);
        using var brush = new SolidBrush(_hover);
        e.Graphics.FillPath(brush, path);
    }

    // Row layout in 96-dpi pixels: icon, gap, text
    private const int IconLeft = 14;
    private const int IconSize = 16;
    private const int IconGap = 12;

    private static int Scale(ToolStrip? strip, int value) => (int)Math.Round(value * (strip?.DeviceDpi ?? 96) / 96.0);

    /// <summary>Width the text needs, so the menu can be sized for the custom layout.</summary>
    public static int RowWidth(ToolStrip strip, ToolStripItem item) =>
        Scale(strip, IconLeft + IconSize + IconGap + 12) + TextRenderer.MeasureText(item.Text, item.Font).Width;

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        var color = !e.Item.Enabled ? _disabled
            : Equals(e.Item.Tag, DangerTag) ? _danger
            : _text;
        // Own layout: a fixed column after the icon, centred on the whole row height
        var x = Scale(e.ToolStrip, IconLeft + IconSize + IconGap);
        var rect = new Rectangle(x, 0, Math.Max(0, e.Item.Width - x - Scale(e.ToolStrip, 12)), e.Item.Height);
        TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, rect, color,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
    {
        if (e.Image == null) return;

        // Same left margin on every row and centred vertically, whatever WinForms computes
        var size = Scale(e.ToolStrip, IconSize);
        var target = new Rectangle(Scale(e.ToolStrip, IconLeft), (e.Item.Height - size) / 2, size, size);
        if (e.Item.Enabled)
        {
            e.Graphics.DrawImage(e.Image, target);
            return;
        }

        // Disabled: the same icon, faded
        using var attributes = new System.Drawing.Imaging.ImageAttributes();
        attributes.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix { Matrix33 = 0.4f });
        e.Graphics.DrawImage(e.Image, target, 0, 0, e.Image.Width, e.Image.Height, GraphicsUnit.Pixel, attributes);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        var y = e.Item.Height / 2;
        using var pen = new Pen(_border);
        e.Graphics.DrawLine(pen, 10, y, e.Item.Width - 10, y);
    }

    private static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        var d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    // === Window: rounded corners and border colour (Windows 11) ===

    private const int DwmwaWindowCornerPreference = 33;
    private const int DwmwaBorderColor = 34;
    private const int DwmwcpRound = 2;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    /// <summary>Asks Windows 11 for rounded corners and a themed border. Older versions ignore it.</summary>
    public void ApplyWindowStyle(ToolStrip menu)
    {
        try
        {
            var corner = DwmwcpRound;
            var border = _border.R | (_border.G << 8) | (_border.B << 16); // COLORREF is 0x00BBGGRR
            var ok = DwmSetWindowAttribute(menu.Handle, DwmwaWindowCornerPreference, ref corner, sizeof(int)) == 0
                     & DwmSetWindowAttribute(menu.Handle, DwmwaBorderColor, ref border, sizeof(int)) == 0;
            menu.Tag = ok;
        }
        catch (Exception)
        {
            menu.Tag = false; // dwmapi not available: the renderer draws the border
        }
    }

    // === Icons ===

    /// <summary>Draws a 24x24 stroke geometry from the WPF resources as a bitmap of <paramref name="size"/> pixels.</summary>
    public static Bitmap? RenderIcon(string geometryKey, Color color, int size)
    {
        if (WpfApplication.Current?.TryFindResource(geometryKey) is not WpfMedia.Geometry geometry) return null;

        var visual = new WpfMedia.DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.PushTransform(new WpfMedia.ScaleTransform(size / 24.0, size / 24.0));
            var pen = new WpfMedia.Pen(new WpfMedia.SolidColorBrush(WpfMedia.Color.FromArgb(color.A, color.R, color.G, color.B)), 2.0)
            {
                StartLineCap = WpfMedia.PenLineCap.Round,
                EndLineCap = WpfMedia.PenLineCap.Round,
                LineJoin = WpfMedia.PenLineJoin.Round
            };
            dc.DrawGeometry(null, pen, geometry);
        }

        var target = new System.Windows.Media.Imaging.RenderTargetBitmap(size, size, 96, 96, WpfMedia.PixelFormats.Pbgra32);
        target.Render(visual);

        var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
        encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(target));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        stream.Position = 0;
        using var decoded = new Bitmap(stream);
        return new Bitmap(decoded); // copy: a Bitmap needs its stream alive
    }

    // === Embedded font ===

    private static readonly PrivateFontCollection Fonts = new();
    private static readonly Dictionary<string, FontFamily?> Families = [];

    [DllImport("gdi32.dll")]
    private static extern IntPtr AddFontMemResourceEx(IntPtr pbFont, uint cbFont, IntPtr pdv, out uint pcFonts);

    /// <summary>A font from Fonts\ (e.g. "Figtree-Medium.ttf"), or Segoe UI if it can't be loaded.</summary>
    public static Font CreateFont(string file, float size)
    {
        var family = LoadFamily(file);
        return family != null ? new Font(family, size, GraphicsUnit.Point) : new Font("Segoe UI", size, GraphicsUnit.Point);
    }

    private static FontFamily? LoadFamily(string file)
    {
        if (Families.TryGetValue(file, out var cached)) return cached;

        FontFamily? family = null;
        try
        {
            var info = WpfApplication.GetResourceStream(new Uri($"pack://application:,,,/Breaksy;component/Fonts/{file}"));
            if (info != null)
            {
                using var stream = info.Stream;
                using var memory = new MemoryStream();
                stream.CopyTo(memory);
                var bytes = memory.ToArray();

                // The collection needs the bytes for its whole life, so they are never freed
                var data = Marshal.AllocCoTaskMem(bytes.Length);
                Marshal.Copy(bytes, 0, data, bytes.Length);
                var before = Fonts.Families.Select(f => f.Name).ToHashSet();
                Fonts.AddMemoryFont(data, bytes.Length);
                // GDI (TextRenderer, used by menus) only sees the font if it is also registered here
                AddFontMemResourceEx(data, (uint)bytes.Length, IntPtr.Zero, out _);

                family = Fonts.Families.FirstOrDefault(f => !before.Contains(f.Name)) ?? Fonts.Families.LastOrDefault();
            }
        }
        catch (Exception ex)
        {
            LogService.Log($"[TrayMenu] Could not load the font {file}: {ex.Message}");
        }

        Families[file] = family;
        return family;
    }
}
