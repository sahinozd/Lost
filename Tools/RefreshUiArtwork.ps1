$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$drawingReferences = @('System.Drawing.Common', 'System.Drawing.Primitives')
$drawingReferences += Get-ChildItem -LiteralPath $PSHOME -Filter 'System.Private.Windows.*.dll' |
    Select-Object -ExpandProperty FullName
Add-Type -ReferencedAssemblies $drawingReferences -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

public static class LostUiArtwork
{
    static GraphicsPath Rounded(RectangleF r, float radius)
    {
        var path = new GraphicsPath();
        float d = radius * 2;
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    static void Diamond(Graphics g, float x, float y, float size)
    {
        using (var fill = new LinearGradientBrush(new PointF(x, y - size), new PointF(x, y + size),
            Color.FromArgb(255, 237, 177), Color.FromArgb(141, 91, 35)))
            g.FillPolygon(fill, new[] { new PointF(x, y - size), new PointF(x + size / 2, y),
                new PointF(x, y + size), new PointF(x - size / 2, y) });
    }

    static Bitmap Panel(int width, int height, string label)
    {
        var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            var rectangle = new RectangleF(4, 4, width - 9, height - 9);
            float radius = Math.Min(18, height / 5f);
            using (var shadow = Rounded(new RectangleF(4, 7, width - 9, height - 9), radius))
            using (var brush = new SolidBrush(Color.FromArgb(130, 0, 0, 0)))
                g.FillPath(brush, shadow);
            using (var outline = Rounded(rectangle, radius))
            using (var fill = new LinearGradientBrush(rectangle, Color.FromArgb(255, 31, 65, 69),
                Color.FromArgb(255, 8, 24, 34), 90))
            using (var gold = new Pen(Color.FromArgb(211, 176, 105), 2))
            {
                g.FillPath(fill, outline);
                g.DrawPath(gold, outline);
            }
            rectangle.Inflate(-5, -5);
            using (var inner = Rounded(rectangle, Math.Max(4, radius - 5)))
            using (var pen = new Pen(Color.FromArgb(130, 101, 112, 91), 1))
                g.DrawPath(pen, inner);
            if (label.Length > 0)
            {
                Diamond(g, 23, height / 2f, Math.Min(9, height / 8f));
                Diamond(g, width - 24, height / 2f, Math.Min(9, height / 8f));
                float size = height * .38f;
                Font font = new Font("Georgia", size, FontStyle.Bold, GraphicsUnit.Pixel);
                while (g.MeasureString(label, font).Width > width - 76 && size > 8)
                {
                    font.Dispose();
                    font = new Font("Georgia", --size, FontStyle.Bold, GraphicsUnit.Pixel);
                }
                using (font)
                using (var text = new SolidBrush(Color.FromArgb(248, 229, 187)))
                using (var shadow = new SolidBrush(Color.FromArgb(210, 0, 0, 0)))
                using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(label, font, shadow, new RectangleF(2, 2, width, height), format);
                    g.DrawString(label, font, text, new RectangleF(0, 0, width, height), format);
                }
            }
        }
        return bitmap;
    }

    public static void Render(string root)
    {
        string controls = Path.Combine(root, "Content", "Assets", "Images", "GameControls");
        using (var master = new Bitmap(Path.Combine(root, "Artwork", "JumpButtonMaster.png")))
        using (var icon = new Bitmap(256, 256, PixelFormat.Format32bppArgb))
        {
            using (var g = Graphics.FromImage(icon))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(master, new Rectangle(0, 0, 256, 256));
            }
            icon.Save(Path.Combine(controls, "jump.png"), ImageFormat.Png);
        }
        using (var panel = Panel(512, 128, ""))
            panel.Save(Path.Combine(root, "Content", "Assets", "Images", "Screens", "Controls", "OrnatePanel.png"), ImageFormat.Png);
        foreach (var path in Directory.GetFiles(Path.Combine(root, "Content", "Assets", "Images", "Screens", "Buttons"), "*.png"))
        {
            string label = Path.GetFileNameWithoutExtension(path);
            if (label.StartsWith("Buy-")) label = label.Substring(4) + " coins";
            if (label == "Start") label = "Play Level 1";
            if (label == "Help") label = "Field Guide";
            int width, height;
            using (var old = new Bitmap(path)) { width = old.Width; height = old.Height; }
            using (var button = Panel(width, height, label))
                button.Save(path, ImageFormat.Png);
        }
    }
}
'@
[LostUiArtwork]::Render((Split-Path $PSScriptRoot))
