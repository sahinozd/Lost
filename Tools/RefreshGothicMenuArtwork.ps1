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
using System.Drawing.Text;
using System.IO;

public static class LostGothicMenuArtwork
{
    static readonly Color Gold = Color.FromArgb(229, 193, 122);
    static readonly Color PaleGold = Color.FromArgb(255, 242, 197);
    static readonly Color Teal = Color.FromArgb(104, 189, 181);

    static void Quality(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
    }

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

    static void Diamond(Graphics g, float x, float y, float radius, Color color)
    {
        using (var fill = new SolidBrush(color))
            g.FillPolygon(fill, new[] {
                new PointF(x, y - radius), new PointF(x + radius * .55f, y),
                new PointF(x, y + radius), new PointF(x - radius * .55f, y)
            });
    }

    static void DisplayText(Graphics g, FontFamily family, string text, RectangleF bounds, float size)
    {
        using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
        using (var path = new GraphicsPath())
        {
            path.AddString(text, family, (int)FontStyle.Regular, size, bounds, format);
            using (var shadow = (GraphicsPath)path.Clone())
            using (var offset = new Matrix())
            using (var shadowPen = new Pen(Color.FromArgb(200, 1, 8, 13), 7) { LineJoin = LineJoin.Round })
            using (var shadowFill = new SolidBrush(Color.FromArgb(200, 1, 8, 13)))
            {
                offset.Translate(0, 4);
                shadow.Transform(offset);
                g.DrawPath(shadowPen, shadow);
                g.FillPath(shadowFill, shadow);
            }
            using (var outline = new Pen(Color.FromArgb(255, 73, 52, 33), 2.5f) { LineJoin = LineJoin.Round })
            using (var fill = new LinearGradientBrush(bounds, PaleGold, Color.FromArgb(188, 133, 63), 90))
            {
                g.DrawPath(outline, path);
                g.FillPath(fill, path);
            }
        }
    }

    static void Divider(Graphics g, float y, float left, float right)
    {
        using (var line = new Pen(Color.FromArgb(160, Gold), 1.5f))
        {
            g.DrawLine(line, left, y, 615, y);
            g.DrawLine(line, 665, y, right, y);
        }
        Diamond(g, 640, y, 7, Gold);
        Diamond(g, 625, y, 3, Teal);
        Diamond(g, 655, y, 3, Teal);
    }

    static Bitmap Background(Bitmap master, FontFamily family, string title, bool selection, bool failed, bool panel = true, float titleSize = 100)
    {
        var bitmap = new Bitmap(1280, 768, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bitmap))
        {
            Quality(g);
            g.DrawImage(master, new Rectangle(0, 0, 1280, 768));
            using (var shade = new SolidBrush(Color.FromArgb(45, 0, 5, 10)))
                g.FillRectangle(shade, 0, 0, 1280, 768);
            using (var titleShade = new LinearGradientBrush(new Rectangle(220, 0, 840, 195),
                Color.FromArgb(190, 2, 12, 19), Color.FromArgb(0, 2, 12, 19), 90))
                g.FillRectangle(titleShade, 220, 0, 840, 195);
            if (panel)
            {
                using (var outline = Rounded(new RectangleF(252, 230, 800, 525), 16))
                using (var fill = new LinearGradientBrush(new Rectangle(252, 230, 800, 525),
                    failed ? Color.FromArgb(235, 35, 29, 42) : Color.FromArgb(235, 16, 43, 48),
                    Color.FromArgb(244, 5, 18, 27), 90))
                using (var edge = new Pen(Color.FromArgb(200, 176, 142, 84), 2))
                {
                    g.FillPath(fill, outline);
                    g.DrawPath(edge, outline);
                }
                using (var inner = Rounded(new RectangleF(259, 237, 786, 511), 11))
                using (var edge = new Pen(Color.FromArgb(100, 103, 158, 144), 1))
                    g.DrawPath(edge, inner);
            }
            DisplayText(g, family, title, new RectangleF(245, 20, 790, 130), selection ? 108 : titleSize);
            Divider(g, 158, 415, 865);
            if (selection)
            {
                using (var font = new Font("Georgia", 17, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var ink = new SolidBrush(Color.FromArgb(220, 235, 218, 179)))
                using (var format = new StringFormat { Alignment = StringAlignment.Center })
                    g.DrawString("CHOOSE YOUR PATH", font, ink, new RectangleF(390, 172, 500, 30), format);
            }
        }
        return bitmap;
    }

    static void Frame(Graphics g, RectangleF bounds, Color top, Color bottom)
    {
        float radius = Math.Min(15, bounds.Height / 4);
        using (var path = Rounded(bounds, radius))
        using (var fill = new LinearGradientBrush(bounds, top, bottom, 90))
        using (var edge = new Pen(Gold, 2))
        {
            g.FillPath(fill, path);
            g.DrawPath(edge, path);
        }
        bounds.Inflate(-5, -5);
        using (var path = Rounded(bounds, Math.Max(2, radius - 5)))
        using (var edge = new Pen(Color.FromArgb(110, 150, 178, 154), 1))
            g.DrawPath(edge, path);
    }

    static Bitmap Panel(int width, int height, bool corners)
    {
        var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bitmap))
        {
            Quality(g);
            Frame(g, new RectangleF(3, 3, width - 7, height - 7),
                Color.FromArgb(255, 31, 69, 69), Color.FromArgb(255, 7, 22, 31));
            if (corners)
            {
                Diamond(g, 14, 14, 4, Gold);
                Diamond(g, width - 14, 14, 4, Gold);
                Diamond(g, 14, height - 14, 4, Gold);
                Diamond(g, width - 14, height - 14, 4, Gold);
            }
        }
        return bitmap;
    }

    static void FitDisplayText(Graphics g, FontFamily family, string text, RectangleF bounds, float size)
    {
        while (size > 10)
        {
            using (var font = new Font(family, size, FontStyle.Regular, GraphicsUnit.Pixel))
                if (g.MeasureString(text, font).Width <= bounds.Width - 4)
                    break;
            size -= 1;
        }
        DisplayText(g, family, text, bounds, size);
    }

    static Bitmap Button(FontFamily family, int width, int height, string label)
    {
        var bitmap = Panel(width, height, false);
        using (var g = Graphics.FromImage(bitmap))
        {
            Quality(g);
            Diamond(g, 20, height / 2f, 6, Gold);
            Diamond(g, width - 20, height / 2f, 6, Gold);
            FitDisplayText(g, family, label, new RectangleF(32, 1, width - 64, height - 5), height * .58f);
        }
        return bitmap;
    }

    static Bitmap Switch(FontFamily family, bool enabled, bool paired)
    {
        int width = paired ? 350 : 130;
        var bitmap = new Bitmap(width, 50, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bitmap))
        {
            Quality(g);
            int count = paired ? 2 : 1;
            for (int i = 0; i < count; i++)
            {
                bool selected = paired ? (i == 0) == enabled : true;
                bool on = paired ? i == 0 : enabled;
                float x = paired ? 3 + i * 178 : 3;
                float w = paired ? 166 : 123;
                Color top = selected ? (on ? Color.FromArgb(46, 112, 93) : Color.FromArgb(106, 57, 57))
                    : Color.FromArgb(26, 51, 57);
                Frame(g, new RectangleF(x, 3, w, 43), top, Color.FromArgb(8, 24, 33));
                FitDisplayText(g, family, on ? "On" : "Off", new RectangleF(x + 5, 2, w - 10, 43), 31);
            }
        }
        return bitmap;
    }

    static Bitmap Meter(int count, int filled, bool volume)
    {
        int width = volume ? 350 : count == 3 ? 210 : 270;
        var bitmap = new Bitmap(width, 50, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bitmap))
        {
            Quality(g);
            int start = volume ? 48 : 3;
            int cellWidth = volume ? 56 : count == 3 ? 62 : 61;
            int gap = volume ? 7 : 6;
            for (int i = 0; i < count; i++)
            {
                var rect = new RectangleF(start + i * (cellWidth + gap), 4, cellWidth, 41);
                Frame(g, rect, i < filled ? Color.FromArgb(161, 119, 56) : Color.FromArgb(30, 55, 60),
                    i < filled ? Color.FromArgb(87, 60, 33) : Color.FromArgb(10, 26, 34));
                if (i < filled)
                    Diamond(g, rect.X + rect.Width / 2, 24, 7, PaleGold);
            }
            if (volume)
            {
                using (var line = new Pen(PaleGold, 3) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawLine(line, 14, 25, 30, 25);
                    g.DrawLine(line, 319, 25, 337, 25);
                    g.DrawLine(line, 328, 16, 328, 34);
                }
            }
        }
        return bitmap;
    }

    static Bitmap Heading(FontFamily family, string text)
    {
        var bitmap = new Bitmap(500, 90, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bitmap))
        {
            Quality(g);
            DisplayText(g, family, text, new RectangleF(0, 0, 500, 85), 72);
        }
        return bitmap;
    }

    static Bitmap Card(FontFamily family, int level)
    {
        var bitmap = new Bitmap(280, 175, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bitmap))
        {
            Quality(g);
            using (var path = Rounded(new RectangleF(3, 3, 273, 168), 14))
            using (var fill = new LinearGradientBrush(new Rectangle(0, 0, 280, 175),
                Color.FromArgb(255, 33, 75, 76), Color.FromArgb(255, 8, 24, 34), 90))
            using (var border = new Pen(Color.FromArgb(224, 179, 110), 2))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
            using (var path = Rounded(new RectangleF(9, 9, 261, 156), 9))
            using (var border = new Pen(Color.FromArgb(105, 150, 178, 154), 1))
                g.DrawPath(border, path);
            using (var separator = new Pen(Color.FromArgb(75, 180, 192, 158), 1))
            {
                g.DrawLine(separator, 24, 50, 256, 50);
                g.DrawLine(separator, 24, 110, 256, 110);
            }
            Diamond(g, 20, 29, 6, Gold);
            Diamond(g, 260, 29, 6, Gold);
            DisplayText(g, family, "Level  " + level, new RectangleF(32, 2, 216, 47), 39);
        }
        return bitmap;
    }

    static PointF[] StarPoints(float x, float y, float outer, float inner)
    {
        var points = new PointF[10];
        for (int i = 0; i < points.Length; i++)
        {
            double angle = -Math.PI / 2 + i * Math.PI / 5;
            float radius = i % 2 == 0 ? outer : inner;
            points[i] = new PointF(x + (float)Math.Cos(angle) * radius, y + (float)Math.Sin(angle) * radius);
        }
        return points;
    }

    static Bitmap Stars(int earned)
    {
        var bitmap = new Bitmap(400, 130, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bitmap))
        {
            Quality(g);
            for (int i = 0; i < 3; i++)
            {
                float x = 68 + 132 * i;
                bool lit = i < earned;
                var points = StarPoints(x, 64, 50, 23);
                using (var shadow = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                    g.FillPolygon(shadow, StarPoints(x + 2, 68, 51, 24));
                using (var brush = new LinearGradientBrush(new RectangleF(x - 50, 14, 100, 100),
                    lit ? Color.FromArgb(255, 252, 218, 137) : Color.FromArgb(255, 58, 84, 87),
                    lit ? Color.FromArgb(255, 168, 96, 37) : Color.FromArgb(255, 17, 34, 43), 90))
                using (var border = new Pen(lit ? PaleGold : Color.FromArgb(139, 151, 129), 2.5f) { LineJoin = LineJoin.Round })
                {
                    g.FillPolygon(brush, points);
                    g.DrawPolygon(border, points);
                }
                using (var inner = new Pen(lit ? Color.FromArgb(145, 122, 70, 32) : Color.FromArgb(110, 135, 159, 146), 1.4f))
                    g.DrawPolygon(inner, StarPoints(x, 64, 38, 17));
                Diamond(g, x, 64, 9, lit ? Color.FromArgb(255, 255, 238, 183) : Color.FromArgb(100, 115, 155, 150));
                if (lit)
                {
                    using (var sparkle = new Pen(Color.FromArgb(225, 255, 247, 215), 2))
                    {
                        g.DrawLine(sparkle, x + 36, 10, x + 36, 26);
                        g.DrawLine(sparkle, x + 29, 18, x + 43, 18);
                    }
                }
            }
        }
        return bitmap;
    }

    static Bitmap Record(FontFamily family)
    {
        var bitmap = new Bitmap(420, 220, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bitmap))
        {
            Quality(g);
            using (var glow = new SolidBrush(Color.FromArgb(65, 225, 176, 77)))
                g.FillEllipse(glow, 28, 12, 364, 196);
            using (var panel = Rounded(new RectangleF(13, 30, 394, 160), 22))
            using (var fill = new LinearGradientBrush(new Rectangle(13, 30, 394, 160),
                Color.FromArgb(255, 44, 79, 74), Color.FromArgb(255, 8, 25, 32), 90))
            using (var border = new Pen(Gold, 4))
            {
                g.FillPath(fill, panel);
                g.DrawPath(border, panel);
            }
            using (var inner = Rounded(new RectangleF(21, 38, 378, 144), 15))
            using (var border = new Pen(Color.FromArgb(130, PaleGold), 1.5f))
                g.DrawPath(border, inner);
            Diamond(g, 37, 110, 10, Gold);
            Diamond(g, 383, 110, 10, Gold);
            DisplayText(g, family, "New", new RectangleF(50, 34, 320, 62), 53);
            DisplayText(g, family, "Record!", new RectangleF(50, 89, 320, 77), 68);
        }
        return bitmap;
    }

    public static void Render(string root)
    {
        string screens = Path.Combine(root, "Content", "Assets", "Images", "Screens");
        using (var fonts = new PrivateFontCollection())
        using (var master = new Bitmap(Path.Combine(root, "Artwork", "menu-generated-master.png")))
        {
            fonts.AddFontFile(Path.Combine(root, "Artwork", "Fonts", "PirataOne-Regular.ttf"));
            FontFamily family = fonts.Families[0];
            using (var image = Background(master, family, "Lost!", false, false, false, 125))
                image.Save(Path.Combine(screens, "Main.png"), ImageFormat.Png);
            using (var image = Background(master, family, "Settings", false, false))
                image.Save(Path.Combine(screens, "Settings.png"), ImageFormat.Png);
            using (var image = Background(master, family, "Upgrades", false, false))
                image.Save(Path.Combine(screens, "Upgrades.png"), ImageFormat.Png);
            using (var image = Background(master, family, "Field Guide", false, false, false))
                image.Save(Path.Combine(screens, "Help.png"), ImageFormat.Png);
            using (var image = Background(master, family, "Practice", false, false, false))
                image.Save(Path.Combine(screens, "Tutorial.png"), ImageFormat.Png);
            using (var image = Background(master, family, "Levels", true, false))
                image.Save(Path.Combine(screens, "Level.png"), ImageFormat.Png);
            using (var image = Background(master, family, "Completed", false, false))
                image.Save(Path.Combine(screens, "LevelCompleted.png"), ImageFormat.Png);
            using (var image = Background(master, family, "Failed", false, true))
                image.Save(Path.Combine(screens, "LevelFailed.png"), ImageFormat.Png);
            for (int i = 1; i <= 9; i++)
                using (var image = Card(family, i))
                    image.Save(Path.Combine(screens, "LevelButtons", "Level" + i + ".png"), ImageFormat.Png);
            for (int i = 0; i <= 3; i++)
                using (var image = Stars(i))
                    image.Save(Path.Combine(screens, "LevelButtons", "Stars_" + i + ".png"), ImageFormat.Png);
            using (var image = Record(family))
                image.Save(Path.Combine(screens, "Controls", "New-Record.png"), ImageFormat.Png);
            using (var image = Heading(family, "Escaped!"))
                image.Save(Path.Combine(screens, "Controls", "Escaped.png"), ImageFormat.Png);
            using (var image = Panel(512, 128, true))
                image.Save(Path.Combine(screens, "Controls", "OrnatePanel.png"), ImageFormat.Png);
            foreach (var path in Directory.GetFiles(Path.Combine(screens, "Buttons"), "*.png"))
            {
                string label = Path.GetFileNameWithoutExtension(path);
                if (label.StartsWith("Buy-")) label = label.Substring(4) + " coins";
                if (label == "Start") label = "Play Level  1";
                if (label == "Help") label = "Field Guide";
                int width, height;
                using (var old = new Bitmap(path)) { width = old.Width; height = old.Height; }
                using (var image = Button(family, width, height, label))
                    image.Save(path, ImageFormat.Png);
            }
            foreach (bool on in new[] { false, true })
            {
                string state = on ? "On" : "Off";
                using (var image = Switch(family, on, true))
                    image.Save(Path.Combine(screens, "Controls", "OnOff_" + state + ".png"), ImageFormat.Png);
                using (var image = Switch(family, on, false))
                    image.Save(Path.Combine(screens, "Controls", state + ".png"), ImageFormat.Png);
            }
            for (int i = 0; i <= 4; i++)
                using (var image = Meter(4, i, true))
                    image.Save(Path.Combine(screens, "Controls", "Volume-" + i + ".png"), ImageFormat.Png);
            for (int count = 3; count <= 4; count++)
                for (int i = 0; i <= count; i++)
                    using (var image = Meter(count, i, false))
                        image.Save(Path.Combine(screens, "Controls", "Level-" + i + "of" + count + ".png"), ImageFormat.Png);
        }
    }
}
'@
[LostGothicMenuArtwork]::Render((Split-Path $PSScriptRoot))
