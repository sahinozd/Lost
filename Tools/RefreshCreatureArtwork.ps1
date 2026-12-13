param([switch]$CreaturesOnly, [switch]$CharactersOnly)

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
    static void Shaded(Graphics g, GraphicsPath path, Color light, Color dark, PointF top, PointF bottom)
    {
        using (var fill = new LinearGradientBrush(top, bottom, light, dark)) g.FillPath(fill, path);
        using (var edge = new Pen(Color.FromArgb(255, 17, 21, 28), 3) { LineJoin = LineJoin.Round })
            g.DrawPath(edge, path);
    }

    static void Wizard(string root, string images)
    {
        using (var original = new Bitmap(Path.Combine(root,"Artwork","wizard-motion-master.png")))
        {
            if(original.Width!=1983 || original.Height!=793)
                throw new InvalidOperationException("Unexpected wizard keyframe sheet size.");
            var frames=new Bitmap[4];
            for(int f=0;f<4;f++)
            {
                int left=(int)Math.Round(f*original.Width/4.0);
                int right=(int)Math.Round((f+1)*original.Width/4.0);
                frames[f]=Canvas(256,256);
                using(var g=Painter(frames[f]))
                {
                    g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                    g.DrawImage(original,new Rectangle(8,8,240,240),
                        new Rectangle(left,125,right-left,right-left),GraphicsUnit.Pixel);
                }
            }
            SaveAnimatedSheet(frames,Path.Combine(images,"wizard_spritesheet.png"),4);
        }
    }
    static Bitmap EnemyFrame(Bitmap master, int row, int column, int tint)
    {
        int[] rows={0,340,640,945,1254};
        int left=(int)Math.Round(column*master.Width/4.0);
        int right=(int)Math.Round((column+1)*master.Width/4.0);
        int width=right-left, height=rows[row+1]-rows[row];
        using(var cut=Canvas(width,height))
        {
            for(int y=0;y<height;y++) for(int x=0;x<width;x++)
            {
                var c=master.GetPixel(left+x,rows[row]+y);
                if(c.A<=8) continue;
                if(tint>=0 && c.B>c.R*1.2 && c.B>c.G*1.1)
                {
                    double light=c.R*.2+c.G*.3+c.B*.5;
                    double r=tint==0 ? 1.3 : tint==1 ? 1.1 : 1.8;
                    double g=tint==0 ? 1.5 : tint==1 ? .65 : .85;
                    double b=tint==0 ? 1.65 : tint==1 ? 1.5 : .40;
                    c=Color.FromArgb(c.A,Math.Clamp((int)(light*r),0,255),
                        Math.Clamp((int)(light*g),0,255),Math.Clamp((int)(light*b),0,255));
                }
                cut.SetPixel(x,y,c);
            }
            KeepLargestComponent(cut);
            var result=Canvas(256,256);
            using(var g=Painter(result))
            {
                g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                float scale=228f/Math.Max(width,height);
                g.DrawImage(cut,(256-width*scale)/2,(256-height*scale)/2,width*scale,height*scale);
            }
            return result;
        }
    }
    static void KeepLargestComponent(Bitmap image)
    {
        int width=image.Width, height=image.Height;
        var labels=new int[width*height];
        var queue=new int[width*height];
        int largest=0, largestCount=0, label=0;
        for(int y=0;y<height;y++) for(int x=0;x<width;x++)
        {
            int start=y*width+x;
            if(labels[start]!=0 || image.GetPixel(x,y).A<=8) continue;
            int head=0, tail=0; label++; labels[start]=label; queue[tail++]=start;
            while(head<tail)
            {
                int current=queue[head++], cx=current%width, cy=current/width;
                for(int dy=-1;dy<=1;dy++) for(int dx=-1;dx<=1;dx++)
                {
                    int nx=cx+dx, ny=cy+dy;
                    if(nx<0 || nx>=width || ny<0 || ny>=height) continue;
                    int next=ny*width+nx;
                    if(labels[next]!=0 || image.GetPixel(nx,ny).A<=8) continue;
                    labels[next]=label; queue[tail++]=next;
                }
            }
            if(tail>largestCount) { largestCount=tail; largest=label; }
        }
        if(largestCount==0) throw new InvalidOperationException("Enemy artwork crop is empty.");
        for(int y=0;y<height;y++) for(int x=0;x<width;x++)
            if(labels[y*width+x]!=largest) image.SetPixel(x,y,Color.Transparent);
    }
    static void EnemySheet(Bitmap master, int row, string path, int tint)
    {
        var frames=new Bitmap[4];
        for(int i=0;i<4;i++) frames[i]=EnemyFrame(master,row,i,tint);
        SaveAnimatedSheet(frames,path,row);
    }
    static void SaveAnimatedSheet(Bitmap[] frames, string path, int kind)
    {
        using(var sheet=Canvas(2048,512))
        {
            for(int f=0;f<16;f++)
            {
                var pose=frames[f/4];
                double phase=f*Math.PI*2/16;
                for(int y=0;y<256;y++) for(int x=0;x<256;x++)
                {
                    double dx=0, dy=0;
                    if(kind==1)
                        dy=4*Math.Sin(phase)*Math.Clamp((Math.Abs(x-128)-24)/90.0,0,1);
                    else if(kind==2)
                        dx=4*Math.Sin(phase-y*.025)*Math.Clamp((y-130)/90.0,0,1);
                    else if(kind==4 && x>80)
                        dx=3*Math.Sin(phase-y*.02)*Math.Clamp((y-145)/85.0,0,1);
                    else if(kind==0)
                        dx=2*Math.Sin(phase)*Math.Clamp((y-130)/90.0,0,1);
                    else if(kind==3)
                        dy=3*Math.Sin(phase)*Math.Clamp((Math.Abs(x-128)-35)/70.0,0,1);
                    var c=Sample(pose,x-dx,y-dy);
                    if(c.A>0) sheet.SetPixel((f%8)*256+x,(f/8)*256+y,c);
                }
            }
            sheet.Save(path,ImageFormat.Png);
        }
        foreach(var frame in frames) frame.Dispose();
    }
    static Color Sample(Bitmap image, double x, double y)
    {
        int x0=(int)Math.Floor(x), y0=(int)Math.Floor(y);
        double fx=x-x0, fy=y-y0, alpha=0, red=0, green=0, blue=0;
        for(int iy=0;iy<=1;iy++) for(int ix=0;ix<=1;ix++)
        {
            int sx=x0+ix, sy=y0+iy;
            if(sx<0 || sx>=image.Width || sy<0 || sy>=image.Height) continue;
            var c=image.GetPixel(sx,sy);
            double weight=(ix==0?1-fx:fx)*(iy==0?1-fy:fy)*c.A;
            alpha+=weight; red+=weight*c.R; green+=weight*c.G; blue+=weight*c.B;
        }
        if(alpha<1) return Color.Transparent;
        return Color.FromArgb((int)Math.Round(alpha), (int)Math.Round(red/alpha),
            (int)Math.Round(green/alpha), (int)Math.Round(blue/alpha));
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
    public static void Render(string root, bool creaturesOnly, bool charactersOnly)
    {
        string images=Path.Combine(root,"Content","Assets","Images");
        using(var master=new Bitmap(Path.Combine(root,"Artwork","enemies-animation-master.png")))
        {
            if(master.Width!=1254 || master.Height!=1254)
                throw new InvalidOperationException("Unexpected creature keyframe sheet size.");
            EnemySheet(master,0,Path.Combine(images,"zombie_spritesheet.png"),-1);
            EnemySheet(master,1,Path.Combine(images,"bat_spritesheet.png"),-1);
            for(int kind=0;kind<3;kind++)
                EnemySheet(master,2,Path.Combine(images,"ghost"+(kind+1)+"_spritesheet.png"),kind);
            EnemySheet(master,3,Path.Combine(images,"boss_guardian.png"),-1);
        }
        if(!creaturesOnly) Wizard(root,images);
        if(creaturesOnly || charactersOnly) return;
        foreach(string floor in new[]{"path","path2","path3","path4","path5","path_finish"})
            RepairFloor(Path.Combine(images,"Scenery",floor+".png"));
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
[LostCreatureArtwork]::Render((Split-Path $PSScriptRoot), $CreaturesOnly.IsPresent, $CharactersOnly.IsPresent)
