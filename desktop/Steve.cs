// The person's own Minecraft figure as a companion. Out of the PNG of a skin he makes four
// small pictures (standing, two of walking, arms up) and writes them to `skin.txt`, where
// the Clawd in the app finds them, too; he cannot read a PNG himself.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

static class Steve
{
    /// Each picture as its rows, each row as its colours from the left; null is nothing.
    public static string[][][] Frames = { };
    public static readonly Note Note = new Note("skin.txt", t => { Frames = Read(t); Companions.Changed(); });
    public static bool Has { get { return Frames.Length == 4; } }
    public static void Forget() { if (Companions.Is("skin")) Companions.Set("skin"); Note.Set(""); }

    /// The skin in this PNG comes along from now on; false where it is none.
    public static bool Take(byte[] png)
    {
        string text = png == null ? null : Draw(png);
        if (text == null) return false;
        Note.Set(text);
        if (!Companions.Is("skin")) Companions.Set("skin");
        return true;
    }

    static string[][][] Read(string text)
    {
        var all = text.Split('\n').Select(l => l.Trim()).Where(l => l != "").ToArray();
        if (all.Length != 4 || !all.All(l => Regex.IsMatch(l, @"^(?:[0-9A-F]{6}|\.{6}|/){1,400}$"))) return new string[0][][];
        return all.Select(l => l.Split('/').Select(r => Enumerable.Range(0, r.Length / 6).Select(i => r[i * 6] == '.' ? null : "#" + r.Substring(i * 6, 6)).ToArray()).ToArray()).ToArray();
    }

    /// What was dropped or copied, as the bytes of a picture; null where there is none in it.
    public static byte[] From(IDataObject data)
    {
        try
        {
            if (data == null) return null;
            var files = data.GetDataPresent(DataFormats.FileDrop) ? data.GetData(DataFormats.FileDrop) as string[] : null;
            if (files != null && files.Length > 0) return Load(files[0]);
            var png = data.GetDataPresent("PNG") ? data.GetData("PNG") as MemoryStream : null;
            if (png != null) return png.ToArray();
            var shot = data.GetDataPresent(DataFormats.Bitmap) ? data.GetData(DataFormats.Bitmap) as BitmapSource : null;
            if (shot == null) return null;
            var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(shot));
            using (var o = new MemoryStream()) { e.Save(o); return o.ToArray(); }
        }
        catch (Exception) { return null; }
    }

    public static byte[] Load(string file)
    {
        try { return new FileInfo(file).Length > 4000000 ? null : File.ReadAllBytes(file); }
        catch (Exception) { return null; }
    }

    // ---- from the sheet to the figure

    static string Draw(byte[] png)
    {
        int w, h; byte[] all;
        try
        {
            BitmapSource b = BitmapDecoder.Create(new MemoryStream(png), BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad).Frames[0];
            w = b.PixelWidth; h = b.PixelHeight;
            // 64 by 64, the old ones 64 by 32, and the same in finer.
            if (w % 64 != 0 || w > 1024 || h != w && h * 2 != w) return null;
            all = new byte[w * h * 4];
            new FormatConvertedBitmap(b, PixelFormats.Bgra32, null, 0).CopyPixels(all, w * 4, 0);
        }
        catch (Exception) { return null; }
        int fine = w / 64; bool old = h * 2 == w;

        // One pixel of the sheet as it is at 64 wide, or null.
        Func<int, int, byte[]> at = (x, y) => {
            int i = ((y * fine + fine / 2) * w + x * fine + fine / 2) * 4;
            return all[i + 3] < 128 ? null : new[] { all[i + 2], all[i + 1], all[i] };
        };
        int there = 0;
        for (int y = 8; y < 16; y++) for (int x = 8; x < 16; x++) if (at(x, y) != null) there++;
        if (there < 48) return null;
        // An old one without a hat may be painted over there: the game leaves that away.
        bool hat = !old || Enumerable.Range(32, 32).Any(x => Enumerable.Range(0, 16).Any(y => at(x, y) == null));

        // A part of `w` by `h` pixels at `x` and `y`, what is worn over it at `ox` and `oy`,
        // made into `cols` by `rows` by mixing what falls together.
        Func<int, int, int, int, int, int, int, int, string[][]> part = (x, y, pw, ph, ox, oy, cols, rows) => {
            var to = new string[rows][];
            for (int r = 0; r < rows; r++)
            {
                to[r] = new string[cols];
                for (int c = 0; c < cols; c++)
                {
                    int red = 0, green = 0, blue = 0, n = 0, most = 0;
                    int x1 = (c * pw + cols - 1) / cols, x2 = ((c + 1) * pw + cols - 1) / cols;
                    for (int j = r * ph / rows; j < (r + 1) * ph / rows; j++)
                        for (int i = x1; i < x2; i++)
                        {
                            most++;
                            var p = (ox < 0 ? null : at(ox + i, oy + j)) ?? at(x + i, y + j);
                            if (p == null) continue;
                            red += p[0]; green += p[1]; blue += p[2]; n++;
                        }
                    if (n * 2 >= most) to[r][c] = Hex(red / n) + Hex(green / n) + Hex(blue / n);
                }
            }
            return to;
        };
        // New ones have a second layer for everything, and a left arm and leg of their own.
        int arm = !old && at(54, 20) == null && at(55, 31) == null ? 3 : 4;
        var face = part(8, 8, 8, 8, hat ? 40 : -1, 8, 8, 8);
        var cheek = part(0, 8, 8, 8, hat ? 32 : -1, 8, 8, 8);
        var body = part(20, 20, 8, 12, old ? -1 : 20, 36, 4, 4);
        var flank = part(16, 20, 4, 12, old ? -1 : 16, 36, 4, 4);
        var right = part(44, 20, arm, 12, old ? -1 : 44, 36, 2, 4);
        var left = old ? Turn(right) : part(36, 52, arm, 12, 52, 52, 2, 4);
        var sleeve = part(40, 20, 4, 12, old ? -1 : 40, 36, 2, 4);
        var legR = part(4, 20, 4, 12, old ? -1 : 4, 36, 2, 3);
        var legL = old ? Turn(legR) : part(20, 52, 4, 12, 4, 52, 2, 3);
        var shin = part(0, 20, 4, 12, old ? -1 : 0, 36, 4, 3);
        var thin = part(0, 20, 4, 12, old ? -1 : 0, 36, 2, 3);

        var stand = Empty(8); Put(stand, face, 0, 0); Put(stand, right, 0, 8); Put(stand, body, 2, 8); Put(stand, left, 6, 8); Put(stand, legR, 2, 12); Put(stand, legL, 4, 12);
        var pass = Empty(8); Put(pass, flank, 2, 8); Put(pass, cheek, 0, 0); Put(pass, sleeve, 3, 8); Put(pass, shin, 2, 12);
        var stride = Empty(8); Put(stride, flank, 2, 8); Put(stride, cheek, 0, 0); Put(stride, shin.Take(1).ToArray(), 2, 12); Put(stride, thin.Skip(1).ToArray(), 1, 13); Put(stride, thin.Skip(1).ToArray(), 5, 13);
        for (int r = 0; r < 4; r++) Put(stride, new[] { sleeve[r] }, 3 + Math.Min(r, 3), 8 + r);
        // With his arms up, and so wider.
        var up = Empty(12); Put(up, face, 2, 0); Put(up, body, 4, 8); Put(up, legR, 4, 12); Put(up, legL, 6, 12);
        for (int r = 0; r < 4; r++) { Put(up, new[] { right[r] }, 0, 8 - r); Put(up, new[] { left[r] }, 10, 8 - r); }
        Put(up, new[] { right[0] }, 2, 8); Put(up, new[] { left[0] }, 8, 8);

        return string.Join("\n", new[] { stand, pass, stride, up }.Select(f => string.Join("/", f.Select(r => string.Concat(r.Select(c => c ?? "......"))))));
    }

    /// Rounded a little, so that what looks the same is drawn in one.
    static string Hex(int c) { return Math.Min(255, c / 8 * 8 + 4).ToString("X2"); }
    static string[][] Empty(int wide) { return Enumerable.Range(0, 15).Select(r => new string[wide]).ToArray(); }
    static string[][] Turn(string[][] part) { return part.Select(r => r.Reverse().ToArray()).ToArray(); }
    static void Put(string[][] on, string[][] part, int x, int y)
    {
        for (int r = 0; r < part.Length; r++) for (int c = 0; c < part[r].Length; c++) if (part[r][c] != null) on[y + r][x + c] = part[r][c];
    }
}
