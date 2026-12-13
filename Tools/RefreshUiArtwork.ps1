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
    }
}
'@
[LostUiArtwork]::Render((Split-Path $PSScriptRoot))
& (Join-Path $PSScriptRoot 'RefreshGothicMenuArtwork.ps1')
