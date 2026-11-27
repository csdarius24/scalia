// Segédeszközök Karina raszteres logójához (PowerShell Add-Type-pal fut, nincs külön build).
// - ColorToAlpha: a világos papírháttér helyi becslése és átlátszóvá tétele (mint a GIMP „color to alpha”).
// - Resize / Pad: méretezés és ikonok háttérre helyezése.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class LogoTools
{
    static byte[] Read(Bitmap b, out int stride)
    {
        var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        stride = d.Stride;
        var buf = new byte[d.Stride * b.Height];
        Marshal.Copy(d.Scan0, buf, 0, buf.Length);
        b.UnlockBits(d);
        return buf;
    }

    static Bitmap Write(byte[] buf, int w, int h)
    {
        var b = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        var d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Marshal.Copy(buf, 0, d.Scan0, buf.Length);
        b.UnlockBits(d);
        return b;
    }

    public static Bitmap Crop(Bitmap src, int x, int y, int w, int h)
    {
        var dst = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(dst))
            g.DrawImage(src, new Rectangle(0, 0, w, h), new Rectangle(x, y, w, h), GraphicsUnit.Pixel);
        return dst;
    }

    // block: a háttérbecslés rácsmérete; floor: ennél kisebb átlátszatlanság nullára vágva (papírszemcse, vignetta)
    public static Bitmap ColorToAlpha(Bitmap src, int block, double floor)
    {
        int w = src.Width, h = src.Height, stride;
        var px = Read(src, out stride);
        int gw = (w + block - 1) / block, gh = (h + block - 1) / block;
        var bgR = new double[gw, gh]; var bgG = new double[gw, gh]; var bgB = new double[gw, gh];
        var has = new bool[gw, gh];

        // 1) blokkonként a háttér: az alacsony telítettségű, világos pixelek átlaga
        for (int by = 0; by < gh; by++)
        for (int bx = 0; bx < gw; bx++)
        {
            double r = 0, g = 0, bl = 0; int n = 0;
            for (int y = by * block; y < Math.Min(h, (by + 1) * block); y++)
            for (int x = bx * block; x < Math.Min(w, (bx + 1) * block); x++)
            {
                int i = y * stride + x * 4;
                int B = px[i], G = px[i + 1], R = px[i + 2];
                int mx = Math.Max(R, Math.Max(G, B)), mn = Math.Min(R, Math.Min(G, B));
                if (mx - mn < 16 && mx > 200) { r += R; g += G; bl += B; n++; }
            }
            if (n > block * block / 3) { bgR[bx, by] = r / n; bgG[bx, by] = g / n; bgB[bx, by] = bl / n; has[bx, by] = true; }
        }

        // 2) a rajzolat alatti blokkok kitöltése a szomszédokból
        for (int pass = 0; pass < gw + gh; pass++)
        {
            bool changed = false;
            var nh = (bool[,])has.Clone();
            for (int by = 0; by < gh; by++)
            for (int bx = 0; bx < gw; bx++)
            {
                if (has[bx, by]) continue;
                double r = 0, g = 0, bl = 0; int n = 0;
                for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = bx + dx, ny = by + dy;
                    if (nx < 0 || ny < 0 || nx >= gw || ny >= gh || !has[nx, ny]) continue;
                    r += bgR[nx, ny]; g += bgG[nx, ny]; bl += bgB[nx, ny]; n++;
                }
                if (n > 0) { bgR[bx, by] = r / n; bgG[bx, by] = g / n; bgB[bx, by] = bl / n; nh[bx, by] = true; changed = true; }
            }
            has = nh;
            if (!changed) break;
        }

        // 3) pixelenként: bilineárisan interpolált helyi háttér, majd color-to-alpha
        var outp = new byte[px.Length];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            double fx = Math.Max(0, Math.Min(gw - 1.0001, (x + 0.5) / block - 0.5));
            double fy = Math.Max(0, Math.Min(gh - 1.0001, (y + 0.5) / block - 0.5));
            int x0 = (int)fx, y0 = (int)fy; double tx = fx - x0, ty = fy - y0;
            int x1 = Math.Min(gw - 1, x0 + 1), y1 = Math.Min(gh - 1, y0 + 1);
            Func<double[,], double> lerp = a =>
                (a[x0, y0] * (1 - tx) + a[x1, y0] * tx) * (1 - ty) + (a[x0, y1] * (1 - tx) + a[x1, y1] * tx) * ty;
            double[] bg = { lerp(bgB), lerp(bgG), lerp(bgR) };

            int i = y * stride + x * 4;
            double alpha = 0;
            for (int c = 0; c < 3; c++)
            {
                double v = px[i + c], b = bg[c], a;
                if (v > b) a = (v - b) / (255 - b + 1e-6);
                else a = (b - v) / (b + 1e-6);
                if (a > alpha) alpha = a;
            }
            // papírzaj és vignetta levágása, a maradék tartomány visszaskálázva
            alpha = alpha <= floor ? 0 : Math.Min(1, (alpha - floor) / (1 - floor));
            if (alpha <= 0) { outp[i] = outp[i + 1] = outp[i + 2] = outp[i + 3] = 0; continue; }
            for (int c = 0; c < 3; c++)
            {
                double v = (px[i + c] - bg[c]) / alpha + bg[c];
                outp[i + c] = (byte)Math.Max(0, Math.Min(255, Math.Round(v)));
            }
            outp[i + 3] = (byte)Math.Round(alpha * 255);
        }
        return Write(outp, w, h);
    }

    public static Bitmap Resize(Bitmap src, int w, int h)
    {
        var dst = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(dst))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;
            using (var ia = new ImageAttributes())
            {
                ia.SetWrapMode(WrapMode.TileFlipXY);
                g.DrawImage(src, new Rectangle(0, 0, w, h), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel, ia);
            }
        }
        return dst;
    }

    // ikon: négyzetes vászon adott háttérszínnel, a kép középre, scale arányban
    public static Bitmap Pad(Bitmap src, int size, Color bg, double scale)
    {
        var dst = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(dst))
        {
            g.Clear(bg);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            double k = Math.Min(size * scale / src.Width, size * scale / src.Height);
            int w = (int)Math.Round(src.Width * k), h = (int)Math.Round(src.Height * k);
            g.DrawImage(src, new Rectangle((size - w) / 2, (size - h) / 2, w, h));
        }
        return dst;
    }

    public static void SaveJpeg(Bitmap b, string path, long quality)
    {
        var enc = Array.Find(ImageCodecInfo.GetImageEncoders(), e => e.MimeType == "image/jpeg");
        var p = new EncoderParameters(1);
        p.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
        b.Save(path, enc, p);
    }
}
