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

public static class LostBrandingArtwork
{
    static readonly Color Night = Color.FromArgb(7, 22, 32);
    static readonly Color Gold = Color.FromArgb(229, 196, 125);

    static void Quality(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
    }

    static Bitmap Resize(Bitmap image, int size)
    {
        var result = new Bitmap(size, size, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(result))
        {
            Quality(g);
            g.Clear(Night);
            g.DrawImage(image, new Rectangle(0, 0, size, size));
        }
        return result;
    }

    static Bitmap Emblem(Bitmap master, int size)
    {
        var result = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(result))
        {
            Quality(g);
            int margin = size / 6;
            g.DrawImage(master, new Rectangle(margin, margin, size - margin * 2, size - margin * 2));
        }
        return result;
    }

    static void SaveIcon(string path, Bitmap master)
    {
        int[] sizes = {16, 24, 32, 48, 64, 128, 256};
        var frames = new byte[sizes.Length][];
        for (int i = 0; i < sizes.Length; i++)
            using (var resized = Resize(master, sizes[i]))
            using (var stream = new MemoryStream())
            {
                resized.Save(stream, ImageFormat.Png);
                frames[i] = stream.ToArray();
            }
        using (var writer = new BinaryWriter(File.Create(path)))
        {
            writer.Write((short)0); writer.Write((short)1); writer.Write((short)sizes.Length);
            int offset = 6 + sizes.Length * 16;
            for (int i = 0; i < sizes.Length; i++)
            {
                writer.Write((byte)(sizes[i] == 256 ? 0 : sizes[i]));
                writer.Write((byte)(sizes[i] == 256 ? 0 : sizes[i]));
                writer.Write((byte)0); writer.Write((byte)0);
                writer.Write((short)1); writer.Write((short)32);
                writer.Write(frames[i].Length); writer.Write(offset);
                offset += frames[i].Length;
            }
            foreach (var frame in frames) writer.Write(frame);
        }
    }

    public static void Render(string root)
    {
        string resources = Path.Combine(root, "Resources");
        using (var master = new Bitmap(1024, 1024, PixelFormat.Format24bppRgb))
        {
            using (var g = Graphics.FromImage(master))
            using (var scene = new Bitmap(Path.Combine(root, "Content", "Assets", "Images", "Screens", "Main.png")))
            using (var wizard = new Bitmap(Path.Combine(root, "Artwork", "wizard-generated-master.png")))
            {
                Quality(g);
                g.Clear(Night);
                using (var circle = new GraphicsPath())
                {
                    circle.AddEllipse(40, 40, 944, 944);
                    g.SetClip(circle);
                    g.DrawImage(scene, new Rectangle(0, 0, 1024, 1024),
                        new Rectangle(356, 200, 568, 568), GraphicsUnit.Pixel);
                    using (var shade = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
                        g.FillRectangle(shade, 0, 0, 1024, 1024);
                    g.ResetClip();
                }
                using (var rim = new Pen(Gold, 18))
                    g.DrawEllipse(rim, 40, 40, 944, 944);
                using (var inner = new Pen(Color.FromArgb(120, Gold), 3))
                    g.DrawEllipse(inner, 60, 60, 904, 904);
                int frameWidth = wizard.Width / 4;
                float scale = Math.Min(764f / frameWidth, 824f / wizard.Height);
                int width = (int)(frameWidth * scale), height = (int)(wizard.Height * scale);
                g.DrawImage(wizard, new Rectangle((1024 - width) / 2, 100, width, height),
                    new Rectangle(0, 0, frameWidth, wizard.Height), GraphicsUnit.Pixel);
            }
            master.Save(Path.Combine(root, "Artwork", "AppIconMaster.png"), ImageFormat.Png);
            master.Save(Path.Combine(resources, "Icon.png"), ImageFormat.Png);
            SaveIcon(Path.Combine(resources, "Icon.ico"), master);
            using (var window = Resize(master, 256))
                window.Save(Path.Combine(resources, "Icon.bmp"), ImageFormat.Bmp);

            string[] densities = {"mdpi", "hdpi", "xhdpi", "xxhdpi", "xxxhdpi"};
            double[] scales = {1, 1.5, 2, 3, 4};
            for (int i = 0; i < densities.Length; i++)
            {
                string directory = Path.Combine(resources, "Android", "drawable-" + densities[i]);
                using (var icon = Resize(master, (int)(48 * scales[i])))
                    icon.Save(Path.Combine(directory, "icon.png"), ImageFormat.Png);
                using (var splash = Emblem(master, (int)(288 * scales[i])))
                    splash.Save(Path.Combine(directory, "splash.png"), ImageFormat.Png);
                using (var wordmark = new Bitmap((int)(200 * scales[i]), (int)(50 * scales[i]), PixelFormat.Format32bppArgb))
                {
                    using (var g = Graphics.FromImage(wordmark))
                    using (var font = new Font("Georgia", (float)(42 * scales[i]), FontStyle.Bold, GraphicsUnit.Pixel))
                    using (var brush = new SolidBrush(Gold))
                    using (var format = new StringFormat {Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center})
                    {
                        Quality(g);
                        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                        g.DrawString("Lost!", font, brush, new RectangleF(0, 0, wordmark.Width, wordmark.Height), format);
                    }
                    wordmark.Save(Path.Combine(directory, "splash_wordmark.png"), ImageFormat.Png);
                }
            }

            string iosIcons = Path.Combine(resources, "iOS", "AppIcon.xcassets", "AppIcon.appiconset");
            foreach (string path in Directory.GetFiles(iosIcons, "*.png"))
            {
                int size;
                using (var old = new Bitmap(path)) size = old.Width;
                using (var icon = Resize(master, size))
                    icon.Save(path, ImageFormat.Png);
            }
            using (var splash = Emblem(master, 576))
                splash.Save(Path.Combine(resources, "iOS", "LaunchEmblem.png"), ImageFormat.Png);
        }
    }
}
'@
[LostBrandingArtwork]::Render((Split-Path $PSScriptRoot))
