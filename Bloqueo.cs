using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using Windows.Foundation;
using Windows.Graphics.Imaging;
using Windows.Media.Editing;
using Windows.Storage;
using Windows.Storage.Streams;
using Windows.System.UserProfile;

static class Bloqueo
{
    // deja la captura en la carpeta bloqueo, junto al video, y solo la rehace si el video cambia
    public static string Captura(string video)
    {
        string dir = Path.Combine(Path.GetDirectoryName(video), "bloqueo");
        string jpg = Path.Combine(dir, Path.GetFileNameWithoutExtension(video) + ".jpg");
        if (File.Exists(jpg) && File.GetLastWriteTimeUtc(jpg) >= File.GetLastWriteTimeUtc(video)) return jpg;
        Directory.CreateDirectory(dir);

        StorageFile f = Esperar(StorageFile.GetFileFromPathAsync(video));
        MediaClip clip = Esperar(MediaClip.CreateFromFileAsync(f));
        MediaComposition c = new MediaComposition();
        c.Clips.Add(clip);
        var v = clip.GetVideoEncodingProperties();
        var real = Esperar(f.Properties.GetVideoPropertiesAsync());
        TimeSpan seg = TimeSpan.FromSeconds(Math.Min(3, clip.OriginalDuration.TotalSeconds / 2));
        using (ImageStream s = Esperar(c.GetThumbnailAsync(seg, (int)v.Width, (int)v.Height, VideoFramePrecision.NearestFrame)))
        using (Bitmap b = new Bitmap(Leer(s)))
        // algunos videos traen filas verdes de relleno por debajo de la altura real
        using (Bitmap r = b.Clone(new Rectangle(0, 0, Math.Min(b.Width, (int)real.Width), Math.Min(b.Height, (int)real.Height)), PixelFormat.Format24bppRgb))
            Jpg(r, jpg);
        return jpg;
    }

    // el csc de Windows no traga AsTask ni AsStreamForRead sin el SDK
    static T Esperar<T>(IAsyncOperation<T> o)
    {
        while (o.Status == AsyncStatus.Started) Thread.Sleep(10);
        return o.GetResults();
    }

    static Stream Leer(ImageStream s)
    {
        byte[] b = new byte[s.Size];
        using (DataReader r = new DataReader(s.GetInputStreamAt(0)))
        {
            Esperar(r.LoadAsync((uint)b.Length));
            r.ReadBytes(b);
        }
        return new MemoryStream(b);
    }

    public static void Jpg(Bitmap b, string ruta)
    {
        ImageCodecInfo cod = Array.Find(ImageCodecInfo.GetImageEncoders(), delegate(ImageCodecInfo i) { return i.MimeType == "image/jpeg"; });
        using (EncoderParameters p = new EncoderParameters(1))
        {
            p.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 95L);
            b.Save(ruta + ".tmp", cod, p);
        }
        File.Delete(ruta);
        File.Move(ruta + ".tmp", ruta);
    }

    public static void Poner(string jpg)
    {
        IAsyncAction a = LockScreen.SetImageFileAsync(Esperar(StorageFile.GetFileFromPathAsync(jpg)));
        while (a.Status == AsyncStatus.Started) Thread.Sleep(10);
        a.GetResults();
    }
}
