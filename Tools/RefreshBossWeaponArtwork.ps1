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

public static class LostBossWeapons
{
    static Rectangle Isolate(Bitmap image)
    {
        int width=image.Width, height=image.Height, best=0, bestCount=0, label=0;
        var labels=new int[width*height];
        var queue=new int[labels.Length];
        for(int y=0;y<height;y++) for(int x=0;x<width;x++)
        {
            int start=y*width+x;
            if(labels[start]!=0 || image.GetPixel(x,y).A<=8) continue;
            int head=0,tail=0;
            labels[start]=++label; queue[tail++]=start;
            while(head<tail)
            {
                int current=queue[head++],cx=current%width,cy=current/width;
                for(int dy=-1;dy<=1;dy++) for(int dx=-1;dx<=1;dx++)
                {
                    int nx=cx+dx,ny=cy+dy;
                    if(nx<0 || ny<0 || nx>=width || ny>=height) continue;
                    int next=ny*width+nx;
                    if(labels[next]!=0 || image.GetPixel(nx,ny).A<=8) continue;
                    labels[next]=label; queue[tail++]=next;
                }
            }
            if(tail>bestCount) { bestCount=tail; best=label; }
        }
        if(bestCount<100) throw new InvalidOperationException("Weapon sprite is empty.");
        int left=width,top=height,right=0,bottom=0;
        for(int y=0;y<height;y++) for(int x=0;x<width;x++)
        {
            if(labels[y*width+x]!=best) image.SetPixel(x,y,Color.Transparent);
            else { left=Math.Min(left,x);top=Math.Min(top,y);right=Math.Max(right,x);bottom=Math.Max(bottom,y); }
        }
        return Rectangle.FromLTRB(left,top,right+1,bottom+1);
    }

    public static void Render(string root)
    {
        using(var master=new Bitmap(Path.Combine(root,"Artwork","boss-weapons-master.png")))
        using(var atlas=new Bitmap(640,512,PixelFormat.Format32bppArgb))
        using(var g=Graphics.FromImage(atlas))
        {
            if(master.Width!=1402 || master.Height!=1122)
                throw new InvalidOperationException("Weapon master dimensions differ from its authored crop guides.");
            var rows=new[] { 0,280,565,810,1122 };
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            for(int icon=0;icon<20;icon++)
            {
                int row=icon/5,column=icon%5;
                int left=(int)Math.Round(column*master.Width/5.0);
                int right=(int)Math.Round((column+1)*master.Width/5.0);
                int top=Math.Max(0,rows[row]-30),bottom=Math.Min(master.Height,rows[row+1]+30);
                using(var cut=master.Clone(new Rectangle(left,top,right-left,bottom-top),PixelFormat.Format32bppArgb))
                {
                    var box=Isolate(cut);
                    float scale=104f/Math.Max(box.Width,box.Height);
                    var target=new RectangleF(column*128+64-box.Width*scale/2,row*128+64-box.Height*scale/2,
                        box.Width*scale,box.Height*scale);
                    g.DrawImage(cut,target,box,GraphicsUnit.Pixel);
                }
            }
            atlas.Save(Path.Combine(root,"Content","Assets","Images","boss_weapons.png"),ImageFormat.Png);
        }
    }
}
'@
[LostBossWeapons]::Render((Split-Path $PSScriptRoot))
