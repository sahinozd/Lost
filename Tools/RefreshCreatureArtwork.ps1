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

public static class LostCreatureArtwork
{
    static PointF P(float x, float y) { return new PointF(x, y); }
    static void Shape(Graphics g, Color color, params PointF[] points)
    {
        using (var fill = new SolidBrush(color)) g.FillPolygon(fill, points);
        using (var edge = new Pen(Color.FromArgb(32, 30, 40), 3)) g.DrawPolygon(edge, points);
    }
    static void Oval(Graphics g, Color color, float x, float y, float w, float h)
    {
        using (var brush = new SolidBrush(color)) g.FillEllipse(brush, x, y, w, h);
    }
    static Bitmap Canvas(int width, int height) { return new Bitmap(width, height, PixelFormat.Format32bppArgb); }
    static Graphics Painter(Bitmap image)
    {
        var g = Graphics.FromImage(image);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        return g;
    }
    static Color Mix(Color a, Color b, double t)
    {
        return Color.FromArgb(255, (int)(a.R * (1-t) + b.R * t),
            (int)(a.G * (1-t) + b.G * t), (int)(a.B * (1-t) + b.B * t));
    }
    static void RepairFloor(string path)
    {
        using (var original = new Bitmap(path))
        using (var output = new Bitmap(original.Width, original.Height, PixelFormat.Format24bppRgb))
        {
            int w = original.Width, h = original.Height;
            bool seamless = true;
            for (int y=0;y<h;y++)
                seamless &= original.GetPixel(0,y).A == 255 && original.GetPixel(0,y) == original.GetPixel(w-1,y);
            for (int x=0;x<w;x++)
                seamless &= original.GetPixel(x,0).A == 255 && original.GetPixel(x,0) == original.GetPixel(x,h-1);
            if (seamless) return;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var c = original.GetPixel(x, y);
                    if (c.A < 255)
                        c = original.GetPixel(Math.Clamp(x, 16, w-17), Math.Clamp(y, 16, h-17));
                    output.SetPixel(x, y, Color.FromArgb(c.R, c.G, c.B));
                }
            // Equal, opaque opposite borders remove black corners and visible repetition seams.
            for (int y = 0; y < h; y++)
                for (int i = 0; i < 16; i++)
                {
                    var a = output.GetPixel(i, y); var b = output.GetPixel(w-1-i, y);
                    double t = .5 * (1 - i / 16.0);
                    output.SetPixel(i, y, Mix(a, b, t)); output.SetPixel(w-1-i, y, Mix(b, a, t));
                }
            for (int x = 0; x < w; x++)
                for (int i = 0; i < 16; i++)
                {
                    var a = output.GetPixel(x, i); var b = output.GetPixel(x, h-1-i);
                    double t = .5 * (1 - i / 16.0);
                    output.SetPixel(x, i, Mix(a, b, t)); output.SetPixel(x, h-1-i, Mix(b, a, t));
                }
            original.Dispose();
            output.Save(path, ImageFormat.Png);
        }
    }
    static void Zombie(Graphics g, int frame)
    {
        float sway = (float)Math.Sin(frame * Math.PI / 2) * 7;
        var skin = Color.FromArgb(128, 156, 105);
        Oval(g, Color.FromArgb(55, 0, 0, 0), 55, 220, 148, 18);
        Shape(g, Color.FromArgb(56, 57, 69), P(92,170),P(121,175),P(116+sway,219),P(83+sway,222));
        Shape(g, Color.FromArgb(67, 65, 76), P(131,173),P(159,168),P(176-sway,219),P(141-sway,221));
        Oval(g, Color.FromArgb(48, 36, 34), 74+sway,211,44,21);
        Oval(g, Color.FromArgb(48, 36, 34), 140-sway,212,47,21);
        Shape(g, Color.FromArgb(76, 86, 66), P(87,105),P(157,103),P(173,171),P(156,188),P(143,177),P(130,192),P(113,179),P(88,189));
        Shape(g, Color.FromArgb(94, 102, 80), P(87,110),P(70,124),P(42,112+sway),P(36,134+sway),P(75,148),P(95,134));
        Shape(g, Color.FromArgb(84, 94, 74), P(153,111),P(181,116),P(211,99-sway),P(221,119-sway),P(181,142),P(159,134));
        Oval(g, skin, 22,106+sway,29,30);
        Oval(g, skin, 204,94-sway,30,31);
        using (var pen = new Pen(Color.FromArgb(166, 183, 133), 4))
            for (int i=0;i<3;i++) { g.DrawLine(pen,25+i*7,113+sway,20+i*7,99+sway); g.DrawLine(pen,213+i*6,103-sway,216+i*6,88-sway); }
        Shape(g, Color.FromArgb(205, 184, 145), P(118,109),P(133,110),P(135,144),P(124,155),P(115,136));
        Shape(g, Color.FromArgb(68, 51, 60), P(123,115),P(130,115),P(127,130),P(135,159),P(126,168),P(119,158),P(123,131));
        Oval(g, Color.FromArgb(93, 124, 80), 86,43,82,82);
        Oval(g, skin, 83,35,84,81);
        Shape(g, Color.FromArgb(48, 45, 37), P(84,63),P(87,34),P(102,25),P(112,35),P(128,26),P(134,35),P(156,31),P(166,58),P(146,46),P(130,55),P(110,46));
        Oval(g, Color.FromArgb(84, 101, 69), 86,75,31,20);
        Oval(g, Color.FromArgb(84, 101, 69), 136,70,30,23);
        Oval(g, Color.FromArgb(240, 218, 145), 92,70,23,19);
        Oval(g, Color.FromArgb(240, 218, 145), 138,67,22,22);
        Oval(g, Color.FromArgb(35, 38, 29), 102,74,7,10);
        Oval(g, Color.FromArgb(35, 38, 29), 143,72,8,11);
        Shape(g, Color.FromArgb(100, 124, 81), P(125,77),P(116,96),P(130,95));
        Shape(g, Color.FromArgb(46, 37, 39), P(108,101),P(150,98),P(146,110),P(113,114));
        using (var tooth = new SolidBrush(Color.FromArgb(223, 212, 171)))
            for (int i=0;i<4;i++) g.FillRectangle(tooth,113+i*8,101,5,6);
        using (var stitch = new Pen(Color.FromArgb(46, 63, 42), 2)) { g.DrawLine(stitch,147,51,157,60); g.DrawLine(stitch,150,49,148,55); g.DrawLine(stitch,156,53,152,59); }
        using (var seam = new Pen(Color.FromArgb(148, 144, 106), 2)) { g.DrawLine(seam,98,128,95,162); g.DrawLine(seam,153,147,161,167); }
    }
    static void Bat(Graphics g, int frame)
    {
        float lift = (float)Math.Sin(frame * Math.PI / 2) * 27;
        Oval(g, Color.FromArgb(45, 0, 0, 0), 76,210,106,14);
        using (var wing = new GraphicsPath())
        {
            wing.AddBezier(122,112,89,55,48,70+lift,15,67+lift);
            wing.AddBezier(15,67+lift,25,111,20,147,32,175);
            wing.AddBezier(32,175,54,143,69,144,82,165);
            wing.AddBezier(82,165,94,141,108,148,124,159);
            wing.CloseFigure();
            using (var fill = new LinearGradientBrush(new Point(40,70),new Point(120,170), Color.FromArgb(123,93,145),Color.FromArgb(42,34,65))) g.FillPath(fill,wing);
            using (var outline = new Pen(Color.FromArgb(33,24,44),4)) g.DrawPath(outline,wing);
            using (var bones = new Pen(Color.FromArgb(150,116,158),3)) { g.DrawLine(bones,120,119,16,68+lift); g.DrawLine(bones,120,119,32,172); g.DrawLine(bones,120,119,82,162); }
            using (var mirror = new Matrix(-1,0,0,1,256,0))
            {
                wing.Transform(mirror);
                using (var fill = new LinearGradientBrush(new Point(136,70),new Point(225,170),Color.FromArgb(115,81,135),Color.FromArgb(42,34,65))) g.FillPath(fill,wing);
                using (var outline = new Pen(Color.FromArgb(33,24,44),4)) g.DrawPath(outline,wing);
            }
        }
        Shape(g, Color.FromArgb(71,51,85),P(107,108),P(100,59),P(126,86),P(145,62),P(151,115));
        Oval(g,Color.FromArgb(77,59,91),105,94,47,78);
        Oval(g,Color.FromArgb(128,99,140),113,132,31,29);
        Oval(g,Color.FromArgb(246,199,97),110,112,14,12);
        Oval(g,Color.FromArgb(246,199,97),135,112,14,12);
        Oval(g,Color.FromArgb(29,20,39),117,114,4,8);
        Oval(g,Color.FromArgb(29,20,39),137,114,4,8);
        Shape(g,Color.FromArgb(231,220,201),P(117,134),P(121,145),P(125,134));
        Shape(g,Color.FromArgb(231,220,201),P(132,134),P(136,145),P(140,134));
    }
    static void Fire(string images)
    {
        using (var atlas = Canvas(2048,128))
        {
            for (int frame=0;frame<16;frame++)
                for (int y=0;y<128;y++)
                    for (int x=0;x<128;x++)
                    {
                        double phase=frame*Math.PI*2/11;
                        double dx=(x-84)/18.0, dy=(y-64)/18.0;
                        double noise=.72+.18*Math.Sin(x*.37+y*.23+phase*2)+.10*Math.Sin(y*.71-x*.19-phase*3);
                        double heat, alpha;
                        if(frame<11)
                        {
                            double bend=5*Math.Sin((84-x)*.12-phase*2);
                            double spread=3+15*Math.Clamp(x/84.0,0,1);
                            double flow=Math.Exp(-Math.Pow(Math.Max(0,x-72)/17.0,2));
                            double tail=Math.Exp(-Math.Pow((y-64-bend)/spread,2))*Math.Pow(Math.Max(0,x)/84.0,.6)*noise*flow;
                            double core=Math.Exp(-(dx*dx+dy*dy)*1.5);
                            heat=Math.Clamp(core+tail*.72,0,1);
                            alpha=Math.Clamp((core+tail)*1.4,0,1);
                        }
                        else
                        {
                            double progress=(frame-11)/4.0, radius=12+progress*43;
                            double r=Math.Sqrt((x-64)*(x-64)+(y-64)*(y-64))/radius;
                            heat=Math.Clamp((1-r)*1.5*noise,0,1);
                            alpha=Math.Clamp((1-r)*3,0,1)*(1-progress*.88)*noise;
                        }
                        if(alpha<.012) continue;
                        int red=255, green=(int)(38+217*Math.Pow(heat,.7)), blue=(int)(232*Math.Pow(heat,4));
                        atlas.SetPixel(frame*128+x,y,Color.FromArgb((int)(255*Math.Clamp(alpha,0,1)),red,green,blue));
                    }
            atlas.Save(Path.Combine(images,"flame_spritesheet.png"),ImageFormat.Png);
        }
        using(var glow=Canvas(128,128))
        {
            for(int y=0;y<128;y++) for(int x=0;x<128;x++)
            {
                double r=Math.Sqrt((x-63.5)*(x-63.5)+(y-63.5)*(y-63.5))/64;
                glow.SetPixel(x,y,Color.FromArgb((int)(255*Math.Pow(Math.Max(0,1-r),2)),255,255,255));
            }
            glow.Save(Path.Combine(images,"fire_glow.png"),ImageFormat.Png);
        }
    }
    public static void Render(string root)
    {
        string images=Path.Combine(root,"Content","Assets","Images");
        foreach(string floor in new[]{"path","path2","path3","path4","path5","path_finish"})
            RepairFloor(Path.Combine(images,"Scenery",floor+".png"));
        foreach(bool bat in new[]{false,true})
            using(var sheet=Canvas(1024,256))
            {
                using(var g=Painter(sheet)) for(int f=0;f<4;f++)
                {
                    var state=g.Save(); g.TranslateTransform(f*256,0);
                    if(bat) Bat(g,f); else Zombie(g,f);
                    g.Restore(state);
                }
                sheet.Save(Path.Combine(images,bat?"bat_spritesheet.png":"zombie_spritesheet.png"),ImageFormat.Png);
            }
        using(var spirit=Canvas(128,128))
        {
            using(var g=Painter(spirit))
            using(var body=new GraphicsPath())
            {
                body.AddBezier(29,80,10,24,55,8,82,28);
                body.AddBezier(82,28,118,54,101,86,79,94);
                body.AddBezier(79,94,66,100,82,111,94,111);
                body.AddBezier(94,111,70,131,43,105,42,88);
                body.AddBezier(42,88,26,96,19,88,29,80);
                using(var fill=new LinearGradientBrush(new Point(45,20),new Point(78,116),Color.FromArgb(246,255,242),Color.FromArgb(78,188,183))) g.FillPath(fill,body);
                using(var edge=new Pen(Color.FromArgb(65,125,133),2)) g.DrawPath(edge,body);
                Oval(g,Color.FromArgb(39,70,79),41,52,10,16); Oval(g,Color.FromArgb(39,70,79),73,52,10,16);
                Oval(g,Color.White,42,54,3,5); Oval(g,Color.White,74,54,3,5);
                using(var smile=new Pen(Color.FromArgb(68,111,116),2)) g.DrawArc(smile,55,68,15,9,0,180);
                Oval(g,Color.FromArgb(245,207,120),58,87,9,9);
            }
            spirit.Save(Path.Combine(images,"Items","rescue_spirit.png"),ImageFormat.Png);
        }
        using(var boost=Canvas(128,128))
        {
            using(var g=Painter(boost))
            {
                using(var bottle=new GraphicsPath())
                {
                    bottle.AddBezier(49,31,17,48,21,99,44,111);
                    bottle.AddBezier(44,111,64,123,97,111,100,84);
                    bottle.AddBezier(100,84,108,51,82,39,80,31); bottle.CloseFigure();
                    using(var glass=new LinearGradientBrush(new Point(25,35),new Point(102,115),Color.FromArgb(212,125,35),Color.FromArgb(91,37,44))) g.FillPath(glass,bottle);
                    using(var rim=new Pen(Color.FromArgb(246,205,111),4)) g.DrawPath(rim,bottle);
                }
                Shape(g,Color.FromArgb(255,201,87),P(45,70),P(61,42),P(62,60),P(77,38),P(89,74),P(73,91),P(51,88));
                using(var infinity=new GraphicsPath())
                {
                    infinity.AddBezier(64,98,35,72,25,114,45,109);
                    infinity.AddBezier(45,109,66,107,81,80,91,92);
                    infinity.AddBezier(91,92,109,119,78,115,64,98);
                    using(var pen=new Pen(Color.FromArgb(255,240,184),4)) g.DrawPath(pen,infinity);
                }
                using(var top=new SolidBrush(Color.FromArgb(217,180,102))) g.FillRectangle(top,46,22,36,13);
            }
            boost.Save(Path.Combine(images,"Items","unlimited_fire.png"),ImageFormat.Png);
        }
        Fire(images);
    }
}
'@
[LostCreatureArtwork]::Render((Split-Path $PSScriptRoot))
