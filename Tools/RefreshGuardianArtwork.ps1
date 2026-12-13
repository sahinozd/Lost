$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$references = @('System.Drawing.Common', 'System.Drawing.Primitives')
$references += Get-ChildItem -LiteralPath $PSHOME -Filter 'System.Private.Windows.*.dll' | Select-Object -ExpandProperty FullName
Add-Type -ReferencedAssemblies $references -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

public static class LostGuardianArtwork
{
    static void Heart(string path)
    {
        using (var image = new Bitmap(128, 128, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(image))
        using (var shape = new GraphicsPath())
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            shape.AddBezier(64, 106, 52, 94, 18, 72, 18, 46);
            shape.AddBezier(18, 46, 18, 18, 48, 12, 64, 34);
            shape.AddBezier(64, 34, 80, 12, 110, 18, 110, 46);
            shape.AddBezier(110, 46, 110, 72, 76, 94, 64, 106);
            shape.CloseFigure();
            using (var shadow = new Pen(Color.FromArgb(180, 51, 10, 22), 9) { LineJoin = LineJoin.Round })
                g.DrawPath(shadow, shape);
            using (var fill = new LinearGradientBrush(new Point(34, 24), new Point(85, 100),
                Color.FromArgb(255, 255, 115, 101), Color.FromArgb(255, 129, 10, 36)))
                g.FillPath(fill, shape);
            using (var edge = new Pen(Color.FromArgb(255, 247, 185, 112), 3) { LineJoin = LineJoin.Round })
                g.DrawPath(edge, shape);
            using (var highlight = new Pen(Color.FromArgb(175, 255, 224, 185), 5)
                { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawBezier(highlight, 31, 48, 30, 34, 40, 27, 49, 30);
            image.Save(path, ImageFormat.Png);
        }
    }

    static void Hammer(string path)
    {
        using (var large = new Bitmap(768, 768, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(large))
        using (var head = new GraphicsPath())
        using (var handle = new GraphicsPath())
        {
            g.ScaleTransform(3, 3);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.CompositingQuality = CompositingQuality.HighQuality;
            handle.AddBezier(65, 121, 93, 117, 129, 123, 170, 118);
            handle.AddLine(170, 118, 174, 138);
            handle.AddBezier(174, 138, 126, 133, 95, 140, 66, 135);
            handle.CloseFigure();
            using (var outline = new Pen(Color.FromArgb(255, 24, 21, 33), 5) { LineJoin = LineJoin.Round })
                g.DrawPath(outline, handle);
            using (var wood = new LinearGradientBrush(new Point(100, 119), new Point(100, 139),
                Color.FromArgb(172, 117, 65), Color.FromArgb(48, 29, 34)))
                g.FillPath(wood, handle);
            using (var wrap = new Pen(Color.FromArgb(47, 29, 36), 4))
            using (var rim = new Pen(Color.FromArgb(167, 119, 77), 1.5f))
                for (int x = 76; x < 142; x += 9)
                {
                    g.DrawLine(wrap, x, 121, x + 5, 135);
                    g.DrawLine(rim, x + 2, 122, x + 7, 133);
                }
            using (var cap = new LinearGradientBrush(new Point(62, 120), new Point(74, 137),
                Color.FromArgb(211, 176, 108), Color.FromArgb(71, 51, 43)))
                g.FillEllipse(cap, 60, 119, 15, 19);
            head.AddBezier(149, 83, 163, 73, 185, 71, 199, 82);
            head.AddBezier(199, 82, 208, 88, 207, 100, 201, 111);
            head.AddBezier(201, 111, 197, 122, 198, 139, 203, 151);
            head.AddBezier(203, 151, 210, 165, 201, 177, 190, 181);
            head.AddBezier(190, 181, 176, 188, 156, 182, 146, 174);
            head.AddBezier(146, 174, 142, 167, 150, 153, 151, 142);
            head.AddBezier(151, 142, 153, 126, 152, 109, 147, 98);
            head.AddBezier(147, 98, 144, 91, 145, 86, 149, 83);
            head.CloseFigure();
            var shadowState = g.Save();
            g.TranslateTransform(3, 4);
            using (var shadow = new Pen(Color.FromArgb(110, 8, 8, 18), 6) { LineJoin = LineJoin.Round })
                g.DrawPath(shadow, head);
            g.Restore(shadowState);
            using (var outline = new Pen(Color.FromArgb(255, 23, 24, 39), 5) { LineJoin = LineJoin.Round })
                g.DrawPath(outline, head);
            using (var steel = new LinearGradientBrush(new Point(150, 81), new Point(202, 177),
                Color.FromArgb(178, 191, 199), Color.FromArgb(39, 43, 65)))
            {
                steel.InterpolationColors = new ColorBlend {
                    Colors = new[] { Color.FromArgb(204, 207, 201), Color.FromArgb(111, 132, 150),
                        Color.FromArgb(66, 75, 99), Color.FromArgb(34, 36, 57) },
                    Positions = new[] { 0f, .28f, .65f, 1f }
                };
                g.FillPath(steel, head);
            }
            var clipped = g.Save();
            g.SetClip(head);
            using (var bevel = new Pen(Color.FromArgb(160, 224, 222, 197), 4))
                g.DrawBezier(bevel, 152, 88, 163, 79, 181, 78, 195, 86);
            using (var edge = new Pen(Color.FromArgb(150, 13, 19, 39), 7))
                g.DrawBezier(edge, 198, 88, 183, 116, 190, 151, 199, 171);
            using (var light = new Pen(Color.FromArgb(155, 176, 196, 204), 2))
                g.DrawBezier(light, 156, 99, 164, 120, 156, 151, 153, 163);
            var random = new Random(734);
            for (int i = 0; i < 170; i++)
            {
                var x = random.Next(147, 205);
                var y = random.Next(78, 183);
                using (var mark = new Pen(i % 2 == 0 ? Color.FromArgb(28, 228, 224, 205) :
                    Color.FromArgb(33, 13, 19, 37), .65f))
                    g.DrawLine(mark, x, y, x + random.Next(1, 5), y - 1);
            }
            using (var gold = new Pen(Color.FromArgb(184, 145, 85), 5) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var glint = new Pen(Color.FromArgb(238, 211, 143), 1.2f))
            {
                g.DrawBezier(gold, 147, 96, 166, 87, 191, 91, 205, 97);
                g.DrawBezier(gold, 147, 164, 166, 171, 190, 174, 205, 163);
                g.DrawBezier(glint, 150, 94, 166, 89, 190, 93, 201, 96);
                g.DrawBezier(glint, 151, 163, 166, 169, 188, 171, 201, 163);
            }
            g.Restore(clipped);
            using (var socket = new LinearGradientBrush(new Point(157, 113), new Point(182, 143),
                Color.FromArgb(194, 157, 96), Color.FromArgb(62, 43, 49)))
                g.FillEllipse(socket, 156, 111, 30, 34);
            using (var inset = new SolidBrush(Color.FromArgb(29, 35, 57)))
                g.FillEllipse(inset, 161, 116, 20, 24);
            var rune = new[] { new PointF(171, 119), new PointF(166, 127),
                new PointF(174, 127), new PointF(169, 136) };
            using (var glow = new Pen(Color.FromArgb(85, 111, 204, 244), 7) { LineJoin = LineJoin.Round })
            using (var light = new Pen(Color.FromArgb(218, 175, 231, 245), 2) { LineJoin = LineJoin.Round })
            {
                g.DrawLines(glow, rune);
                g.DrawLines(light, rune);
            }
            using (var image = new Bitmap(256, 256, PixelFormat.Format32bppArgb))
            using (var output = Graphics.FromImage(image))
            {
                output.InterpolationMode = InterpolationMode.HighQualityBicubic;
                output.DrawImage(large, new Rectangle(0, 0, 256, 256));
                image.Save(path, ImageFormat.Png);
            }
        }
    }

    static Rectangle Isolate(Bitmap image)
    {
        int width = image.Width, height = image.Height, best = 0, bestCount = 0, label = 0;
        var labels = new int[width * height];
        var queue = new int[labels.Length];
        for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
        {
            int start = y * width + x;
            if (labels[start] != 0 || image.GetPixel(x, y).A <= 8) continue;
            int head = 0, tail = 0;
            labels[start] = ++label;
            queue[tail++] = start;
            while (head < tail)
            {
                int current = queue[head++], cx = current % width, cy = current / width;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = cx + dx, ny = cy + dy;
                    if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;
                    int next = ny * width + nx;
                    if (labels[next] != 0 || image.GetPixel(nx, ny).A <= 8) continue;
                    labels[next] = label;
                    queue[tail++] = next;
                }
            }
            if (tail > bestCount) { bestCount = tail; best = label; }
        }
        if (bestCount < 100) throw new InvalidOperationException("Guardian pose is empty.");
        int left = width, top = height, right = 0, bottom = 0;
        for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
        {
            if (labels[y * width + x] != best) image.SetPixel(x, y, Color.Transparent);
            else { left = Math.Min(left, x); top = Math.Min(top, y); right = Math.Max(right, x); bottom = Math.Max(bottom, y); }
        }
        return Rectangle.FromLTRB(left, top, right + 1, bottom + 1);
    }

    static Color Sample(Bitmap image, double x, double y)
    {
        int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y);
        double fx = x - x0, fy = y - y0, a = 0, r = 0, g = 0, b = 0;
        for (int iy = 0; iy < 2; iy++) for (int ix = 0; ix < 2; ix++)
        {
            int sx = x0 + ix, sy = y0 + iy;
            if (sx < 0 || sy < 0 || sx >= 256 || sy >= 256) continue;
            double weight = (ix == 0 ? 1 - fx : fx) * (iy == 0 ? 1 - fy : fy);
            var c = image.GetPixel(sx, sy);
            double alpha = c.A / 255.0 * weight;
            a += alpha; r += c.R * alpha; g += c.G * alpha; b += c.B * alpha;
        }
        return a > .001 ? Color.FromArgb(Math.Clamp((int)(a * 255), 0, 255),
            Math.Clamp((int)(r / a), 0, 255), Math.Clamp((int)(g / a), 0, 255), Math.Clamp((int)(b / a), 0, 255))
            : Color.Transparent;
    }

    static void Sheet(Bitmap master, int[] rows, int row, int kind, string path)
    {
        var cuts = new Bitmap[4];
        var boxes = new Rectangle[4];
        int extent = 1;
        for (int column = 0; column < 4; column++)
        {
            int left = (int)Math.Round(column * master.Width / 4.0);
            int right = (int)Math.Round((column + 1) * master.Width / 4.0);
            int top = Math.Max(0, rows[row] - 30), bottom = Math.Min(master.Height, rows[row + 1] + 30);
            cuts[column] = master.Clone(new Rectangle(left, top, right - left, bottom - top), PixelFormat.Format32bppArgb);
            boxes[column] = Isolate(cuts[column]);
            extent = Math.Max(extent, Math.Max(boxes[column].Width, boxes[column].Height));
        }
        var poses = new Bitmap[4];
        for (int column = 0; column < 4; column++)
        {
            poses[column] = new Bitmap(256, 256, PixelFormat.Format32bppArgb);
            var box = boxes[column];
            float scale = 226f / extent;
            using (var g = Graphics.FromImage(poses[column]))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(cuts[column], new RectangleF(128 - box.Width * scale / 2, 128 - box.Height * scale / 2,
                    box.Width * scale, box.Height * scale), box, GraphicsUnit.Pixel);
            }
            cuts[column].Dispose();
        }
        using (var sheet = new Bitmap(2048, 512, PixelFormat.Format32bppArgb))
        {
            for (int f = 0; f < 16; f++)
            {
                double phase = f * Math.PI / 8;
                for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++)
                {
                    double edge = Math.Clamp((Math.Abs(x - 128) - 25) / 85.0, 0, 1);
                    double tail = Math.Clamp((y - 125) / 110.0, 0, 1);
                    double dx = (kind == 2 || kind == 5 || kind == 6 || kind == 9) ? 3 * Math.Sin(phase - y * .025) * tail : 0;
                    double dy = (kind == 3 || kind == 7 || kind == 8) ? 4 * Math.Sin(phase) * edge : Math.Sin(phase) * 1.5;
                    var c = Sample(poses[f / 4], x - dx, y - dy);
                    if (c.A > 0) sheet.SetPixel(f % 8 * 256 + x, f / 8 * 256 + y, c);
                }
            }
            sheet.Save(path, ImageFormat.Png);
        }
        foreach (var pose in poses) pose.Dispose();
    }

    public static void Render(string root)
    {
        var images = Path.Combine(root, "Content", "Assets", "Images");
        Hammer(Path.Combine(images, "boss_hammer.png"));
        Heart(Path.Combine(images, "Items", "heart_pickup.png"));
        using (var first = new Bitmap(Path.Combine(root, "Artwork", "guardians-1-5-master.png")))
        using (var last = new Bitmap(Path.Combine(root, "Artwork", "guardians-6-10-master.png")))
        {
            if (first.Width != 1310 || first.Height != 1200 || last.Width != 1122 || last.Height != 1402)
                throw new InvalidOperationException("Guardian master dimensions differ from their authored crop guides.");
            var firstRows = new[] { 0, 239, 498, 691, 945, 1200 };
            var lastRows = new[] { 0, 307, 546, 805, 1074, 1402 };
            for (int kind = 1; kind <= 10; kind++)
                Sheet(kind <= 5 ? first : last, kind <= 5 ? firstRows : lastRows, (kind - 1) % 5,
                    kind, Path.Combine(images, "boss_guardian_" + kind + ".png"));
        }
    }
}
'@
[LostGuardianArtwork]::Render((Split-Path $PSScriptRoot))
