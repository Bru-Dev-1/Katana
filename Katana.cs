using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

static class Win
{
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int L, T, R, B; }

    [StructLayout(LayoutKind.Sequential)]
    public struct MONITORINFO { public int Size; public RECT Monitor, Work; public int Flags; }

    [StructLayout(LayoutKind.Sequential)]
    public struct PFD
    {
        public short Size, Version;
        public int Flags;
        public byte PixelType, ColorBits, R, RS, G, GS, B, BS, A, AS, Acc, AcR, AcG, AcB, AcA, Depth, Stencil, Aux, Layer, Res;
        public int LayerMask, VisibleMask, DamageMask;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct ENERGIA { public byte Enchufe, Estado, Carga, Ahorro; public int Queda, Total; }

    public delegate bool EnumWin(IntPtr h, IntPtr l);
    public delegate bool EnumMon(IntPtr m, IntPtr dc, IntPtr r, IntPtr l);

    [DllImport("user32")] public static extern bool SetProcessDpiAwarenessContext(IntPtr v);
    [DllImport("user32", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindow(string c, string t);
    [DllImport("user32", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindowEx(IntPtr p, IntPtr a, string c, string t);
    [DllImport("user32")] public static extern IntPtr SendMessageTimeout(IntPtr h, int m, IntPtr w, IntPtr l, int f, int ms, out IntPtr r);
    [DllImport("user32", SetLastError = true)] public static extern IntPtr SetParent(IntPtr h, IntPtr p);
    [DllImport("user32")] public static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32")] public static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32")] public static extern bool SetLayeredWindowAttributes(IntPtr h, int k, byte a, int f);
    [DllImport("user32")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, int f);
    [DllImport("user32")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32")] public static extern bool EnumWindows(EnumWin f, IntPtr l);
    [DllImport("user32")] public static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr r, EnumMon f, IntPtr l);
    [DllImport("user32")] public static extern bool GetMonitorInfo(IntPtr m, ref MONITORINFO i);
    [DllImport("user32")] public static extern bool IsWindow(IntPtr h);
    [DllImport("user32")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32")] public static extern bool IsIconic(IntPtr h);
    [DllImport("user32", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32")] static extern bool GetLastInputInfo(ref long i);
    [DllImport("powrprof")] public static extern int CallNtPowerInformation(int nivel, IntPtr i, int ni, out int o, int no);
    [DllImport("kernel32")] public static extern bool GetSystemPowerStatus(out ENERGIA e);
    [DllImport("user32")] public static extern IntPtr RegisterPowerSettingNotification(IntPtr h, ref Guid g, int f);
    [DllImport("dwmapi")] public static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int s);
    [DllImport("dwmapi")] public static extern int DwmGetWindowAttribute(IntPtr h, int a, out RECT v, int s);
    [DllImport("user32")] public static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32")] public static extern int ReleaseDC(IntPtr h, IntPtr dc);
    [DllImport("gdi32")] public static extern int ChoosePixelFormat(IntPtr dc, ref PFD p);
    [DllImport("gdi32")] public static extern bool SetPixelFormat(IntPtr dc, int f, ref PFD p);
    [DllImport("gdi32")] public static extern bool SwapBuffers(IntPtr dc);

    // LASTINPUTINFO son dos enteros de 32 bits: tamaño y hora
    public static int UltimaEntrada()
    {
        long i = 8;
        GetLastInputInfo(ref i);
        return (int)(i >> 32);
    }
}

static class GL
{
    [DllImport("opengl32")] public static extern IntPtr wglCreateContext(IntPtr dc);
    [DllImport("opengl32")] public static extern bool wglDeleteContext(IntPtr c);
    [DllImport("opengl32")] public static extern bool wglMakeCurrent(IntPtr dc, IntPtr c);
    [DllImport("opengl32")] public static extern IntPtr wglGetCurrentContext();
    [DllImport("opengl32", CharSet = CharSet.Ansi)] static extern IntPtr wglGetProcAddress(string n);
    [DllImport("opengl32")] public static extern void glViewport(int x, int y, int w, int h);
    [DllImport("opengl32")] public static extern void glRects(short a, short b, short c, short d);
    [DllImport("opengl32")] public static extern void glGenTextures(int n, out int t);
    [DllImport("opengl32")] public static extern void glBindTexture(int k, int t);
    [DllImport("opengl32")] public static extern void glTexParameteri(int k, int p, int v);
    [DllImport("opengl32")] public static extern void glTexImage2D(int k, int l, int i, int w, int h, int b, int f, int t, byte[] d);
    [DllImport("opengl32")] public static extern void glReadPixels(int x, int y, int w, int h, int f, int t, IntPtr d);
    [DllImport("opengl32")] public static extern int glGetError();

    public delegate int FCrear(int tipo);
    public delegate int FCrear0();
    public delegate void FFuente(int s, int n, string[] src, int[] len);
    public delegate void FUno(int a);
    public delegate void FDos(int a, int b);
    public delegate void FEstado(int o, int p, out int v);
    public delegate void FLog(int o, int max, out int n, StringBuilder s);
    public delegate int FLugar(int p, string n);
    public delegate void F1(int l, float x);
    public delegate void F2(int l, float x, float y);
    public delegate void F3(int l, float x, float y, float z);
    public delegate int FSwap(int n);

    public static T Ext<T>(string nombre) where T : class
    {
        IntPtr p = wglGetProcAddress(nombre);
        if (p == IntPtr.Zero) throw new Exception("OpenGL sin " + nombre);
        return (T)(object)Marshal.GetDelegateForFunctionPointer(p, typeof(T));
    }
}

#pragma warning disable 1690
class Pantalla : NativeWindow
{
    public Rectangle Zona, Trabajo;
    public IntPtr Dc;
    public bool Tapada;

    public Pantalla(Rectangle zona, Rectangle trabajo)
    {
        Zona = zona;
        Trabajo = trabajo;
        CreateParams cp = new CreateParams();
        cp.ClassStyle = 0x20;                       // CS_OWNDC
        cp.Style = unchecked((int)0x80000000);      // WS_POPUP
        cp.ExStyle = 0x08000000 | 0x80;             // NOACTIVATE | TOOLWINDOW
        cp.X = zona.X; cp.Y = zona.Y; cp.Width = zona.Width; cp.Height = zona.Height;
        CreateHandle(cp);
    }

    public void PrepararGL()
    {
        Dc = Win.GetDC(Handle);
        Win.PFD p = new Win.PFD();
        p.Size = (short)Marshal.SizeOf(typeof(Win.PFD));
        p.Version = 1;
        p.Flags = 0x8000 | 0x20 | 4 | 1;
        p.ColorBits = 32;
        // opengl32 tiene que estar cargada antes de elegir formato
        GL.wglGetCurrentContext();
        if (!Win.SetPixelFormat(Dc, Win.ChoosePixelFormat(Dc, ref p), ref p))
            throw new Exception("SetPixelFormat ha fallado");
    }

    // 24H2: los iconos y el fondo cuelgan de Progman, hay que meterse entre los dos
    public void Enganchar()
    {
        IntPtr r;
        IntPtr progman = Win.FindWindow("Progman", null);
        Win.SendMessageTimeout(progman, 0x052C, (IntPtr)0xD, (IntPtr)1, 0, 1000, out r);
        IntPtr iconos = Win.FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
        IntPtr fondo = Win.FindWindowEx(progman, IntPtr.Zero, "WorkerW", null);
        if (iconos == IntPtr.Zero || fondo == IntPtr.Zero)
            throw new Exception("No encuentro el escritorio (SHELLDLL_DefView / WorkerW)");

        Win.SetWindowLong(Handle, -16, 0x40000000); // WS_CHILD
        if (Win.SetParent(Handle, progman) == IntPtr.Zero)
            throw new Exception("SetParent ha fallado: " + Marshal.GetLastWin32Error());

        // la capa va despues de SetParent y necesita app.manifest; si no, sale negro
        Win.SetWindowLong(Handle, -20, Win.GetWindowLong(Handle, -20) | 0x80000);
        Win.SetLayeredWindowAttributes(Handle, 0, 255, 2);

        Win.RECT o;
        Win.GetWindowRect(progman, out o);
        Win.SetWindowPos(Handle, iconos, Zona.X - o.L, Zona.Y - o.T, Zona.Width, Zona.Height, 0x10 | 0x40);
        Win.SetWindowPos(fondo, (IntPtr)1, 0, 0, 0, 0, 0x10 | 1 | 2);
    }

    public void Mostrar()
    {
        // sin TOOLWINDOW, para que el Katana del escritorio la vea y se pause
        Win.SetWindowLong(Handle, -20, 0);
        // un pixel de mas: a tamaño exacto OpenGL no pinta en el segundo monitor
        Win.SetWindowPos(Handle, (IntPtr)(-1), Zona.X, Zona.Y, Zona.Width, Zona.Height + 1, 0x40 | 0x20);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x14) { m.Result = (IntPtr)1; return; }
        base.WndProc(ref m);
    }

    public void Cerrar()
    {
        if (Dc != IntPtr.Zero) Win.ReleaseDC(Handle, Dc);
        DestroyHandle();
    }
}

// ventana oculta que se entera de si la pantalla se apaga y de la vuelta de la suspension
class Avisos : NativeWindow
{
    static Guid PANTALLA = new Guid("6fe69556-704a-47a0-8f24-c28d936fda47");
    public bool Apagada, Reanudado;

    public Avisos()
    {
        CreateHandle(new CreateParams());
        Win.RegisterPowerSettingNotification(Handle, ref PANTALLA, 0);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x218)     // WM_POWERBROADCAST
        {
            if ((int)m.WParam == 0x8013) Apagada = Marshal.ReadInt32(m.LParam, 20) == 0;
            if ((int)m.WParam == 0x12) Reanudado = true;
        }
        base.WndProc(ref m);
    }
}

class Matrix
{
    const string Glifos = "ｱｲｳｴｵｶｷｸｹｺｻｼｽｾｿﾀﾁﾂﾃﾄﾅﾆﾇﾈﾉﾊﾋﾌﾍﾎﾏﾐﾑﾒﾓﾔﾕﾖﾗﾘﾙﾚﾛﾜﾝ0123456789Z:.=*+-<>";

    IntPtr ctx;
    int uRes, uT, uColor, uDens;
    GL.F1 u1; GL.F2 u2; GL.F3 u3;

    public Matrix(IntPtr dc)
    {
        try { Preparar(dc); }
        catch { Cerrar(); throw; }
    }

    void Preparar(IntPtr dc)
    {
        ctx = GL.wglCreateContext(dc);
        if (ctx == IntPtr.Zero || !GL.wglMakeCurrent(dc, ctx)) throw new Exception("No se pudo crear el contexto OpenGL");

        string src;
        using (StreamReader sr = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("matrix.frag")))
            src = sr.ReadToEnd();

        int ok, n;
        StringBuilder log = new StringBuilder(4096);
        int sh = GL.Ext<GL.FCrear>("glCreateShader")(0x8B30);
        GL.Ext<GL.FFuente>("glShaderSource")(sh, 1, new string[] { src }, new int[] { src.Length });
        GL.Ext<GL.FUno>("glCompileShader")(sh);
        GL.Ext<GL.FEstado>("glGetShaderiv")(sh, 0x8B81, out ok);
        if (ok == 0)
        {
            GL.Ext<GL.FLog>("glGetShaderInfoLog")(sh, 4096, out n, log);
            throw new Exception("matrix.frag: " + log);
        }
        int prog = GL.Ext<GL.FCrear0>("glCreateProgram")();
        GL.Ext<GL.FDos>("glAttachShader")(prog, sh);
        GL.Ext<GL.FUno>("glLinkProgram")(prog);
        GL.Ext<GL.FEstado>("glGetProgramiv")(prog, 0x8B82, out ok);
        if (ok == 0) throw new Exception("matrix.frag no enlaza");
        GL.Ext<GL.FUno>("glUseProgram")(prog);

        GL.FLugar lugar = GL.Ext<GL.FLugar>("glGetUniformLocation");
        uRes = lugar(prog, "res"); uT = lugar(prog, "t");
        uColor = lugar(prog, "color"); uDens = lugar(prog, "densidad");
        u1 = GL.Ext<GL.F1>("glUniform1f"); u2 = GL.Ext<GL.F2>("glUniform2f"); u3 = GL.Ext<GL.F3>("glUniform3f");
        GL.Ext<GL.FSwap>("wglSwapIntervalEXT")(0);
        CrearAtlas();
    }

    static void CrearAtlas()
    {
        const int L = 512, C = 64;
        byte[] nitido = new byte[L * L];
        using (Bitmap bmp = new Bitmap(L, L, PixelFormat.Format32bppArgb))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            using (Font f = new Font("MS Gothic", 58, FontStyle.Bold, GraphicsUnit.Pixel))
            using (StringFormat sf = new StringFormat(StringFormat.GenericTypographic))
            {
                g.Clear(Color.Black);
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                sf.Alignment = sf.LineAlignment = StringAlignment.Center;
                for (int i = 0; i < 64; i++)
                {
                    // en espejo, como en la peli; se ensancha porque la fuente es de medio ancho
                    g.ResetTransform();
                    g.TranslateTransform(i % 8 * C + C / 2, i / 8 * C + C / 2);
                    g.ScaleTransform(-1.6f, 1);
                    g.DrawString(Glifos[i].ToString(), f, Brushes.White, 0, 0, sf);
                }
            }
            BitmapData d = bmp.LockBits(new Rectangle(0, 0, L, L), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte[] raw = new byte[L * L * 4];
            Marshal.Copy(d.Scan0, raw, 0, raw.Length);
            bmp.UnlockBits(d);
            for (int i = 0; i < nitido.Length; i++) nitido[i] = raw[i * 4];
        }

        // halo: tres pasadas de media, sin salirse de la celda del glifo
        byte[] halo = (byte[])nitido.Clone();
        for (int k = 0; k < 3; k++) halo = Difuminar(Difuminar(halo, L, C, 1), L, C, L);

        byte[] rgb = new byte[L * L * 3];
        for (int i = 0; i < nitido.Length; i++) { rgb[i * 3] = nitido[i]; rgb[i * 3 + 1] = halo[i]; }

        int t;
        GL.glGenTextures(1, out t);
        GL.glBindTexture(0x0DE1, t);
        GL.glTexImage2D(0x0DE1, 0, 0x8051, L, L, 0, 0x1907, 0x1401, rgb);
        GL.Ext<GL.FUno>("glGenerateMipmap")(0x0DE1);
        GL.glTexParameteri(0x0DE1, 0x2801, 0x2703);
        GL.glTexParameteri(0x0DE1, 0x2800, 0x2601);
    }

    static byte[] Difuminar(byte[] o, int lado, int celda, int paso)
    {
        const int R = 6;
        byte[] s = new byte[o.Length];
        for (int i = 0; i < o.Length; i++)
        {
            int c = (paso == 1 ? i % lado : i / lado) % celda, suma = 0;
            for (int k = -R; k <= R; k++)
                if (c + k >= 0 && c + k < celda) suma += o[i + k * paso];
            s[i] = (byte)(suma / (2 * R + 1));
        }
        return s;
    }

    public void Dibujar(Pantalla p, float t, Color color, float densidad)
    {
        if (!GL.wglMakeCurrent(p.Dc, ctx)) throw new Exception("se ha perdido el contexto OpenGL");
        GL.glViewport(0, 0, p.Zona.Width, p.Zona.Height);
        u2(uRes, p.Zona.Width, p.Zona.Height);
        u1(uT, t);
        u3(uColor, color.R / 255f, color.G / 255f, color.B / 255f);
        u1(uDens, densidad);
        GL.glRects(-1, -1, 1, 1);
    }

    public void Cerrar()
    {
        GL.wglMakeCurrent(IntPtr.Zero, IntPtr.Zero);
        GL.wglDeleteContext(ctx);
    }
}

class Programa : ApplicationContext
{
    static readonly string[] NomColor = { "Verde", "Rojo", "Azul", "Ámbar", "Arcoíris" };
    // el negro le dice al shader que use el arcoíris
    static readonly Color[] Colores = { Color.FromArgb(10, 235, 75), Color.FromArgb(255, 35, 35), Color.FromArgb(40, 140, 255), Color.FromArgb(255, 160, 20), Color.Black };
    static readonly string[] NomVel = { "Lenta", "Normal", "Rápida" };
    static readonly float[] Velocidades = { 0.5f, 1f, 1.8f };
    static readonly string[] NomDens = { "Baja", "Media", "Alta" };
    static readonly float[] Densidades = { 0.45f, 0.75f, 1f };
    static readonly string[] NomRot = { "5 minutos", "15 minutos", "30 minutos", "1 hora" };
    static readonly int[] Rotacion = { 5, 15, 30, 60 };
    static readonly string Carpeta = Path.Combine(Application.StartupPath, "Videos");
    static readonly string Config = Path.Combine(Application.StartupPath, "config.txt");

    const int Ritmo = 50;       // ms por fotograma

    List<Pantalla> pantallas = new List<Pantalla>();
    List<Video> videos = new List<Video>();
    Matrix matrix;
    NotifyIcon icono = new NotifyIcon();
    System.Windows.Forms.Timer reloj = new System.Windows.Forms.Timer();
    Stopwatch crono = Stopwatch.StartNew();
    double ultimo, ultimaRevision = -1;
    float t = 30;               // con la lluvia ya caida
    bool pausa, bloqueado;
    readonly bool salva;        // modo salvapantallas
    int entrada;
    string fondo = "";          // tema (carpeta) o vídeo suelto dentro de Videos; vacío = Matrix
    string actual = "";         // ruta del vídeo que toca ahora
    double cambiado;
    bool parado, anotado, siguiente, fallo, avisado;
    int fallos;                 // seguidos, para ir espaciando los reintentos
    string ultimoError;
    List<string> cola = new List<string>();     // lo que falta por salir de esta vuelta
    Random azar = new Random();
    Avisos avisos = new Avisos();
    string bloqueoPuesto;       // lo que hay en la pantalla de bloqueo
    double lanzado;
    Process hijo, conversor;
    List<string> pedidos = new List<string>();      // videos que ya se han mandado adaptar
    double ultimaBusqueda = -1;
    string montado;             // fondo y monitores que hay puestos ahora
    int[] op = { 0, 1, 1, 1, 1, 1 };    // color, velocidad, densidad, animar con batería, rotación, bloqueo

    Programa(bool salva)
    {
        this.salva = salva;
        if (salva) { Cursor.Hide(); Anotar("salvapantallas abierto"); }
        Leer();
        ContextMenuStrip menu = new ContextMenuStrip();
        ToolStripMenuItem mt = new ToolStripMenuItem();
        mt.Enabled = false;
        ToolStripMenuItem ms = new ToolStripMenuItem("Siguiente");
        ms.Click += delegate { siguiente = true; ultimaRevision = -1; };
        ToolStripMenuItem mf = new ToolStripMenuItem("Fondo");
        ToolStripMenuItem mr = Submenu("Rotar cada", NomRot, 4);
        ToolStripMenuItem[] lluvia = { Submenu("Color", NomColor, 0), Submenu("Velocidad", NomVel, 1), Submenu("Densidad", NomDens, 2) };
        ToolStripMenuItem mp = new ToolStripMenuItem("Pausar");
        mp.Click += delegate { pausa = mp.Checked = !pausa; ultimaRevision = -1; };

        menu.Items.AddRange(new ToolStripItem[] { mt, ms, mf, mr });
        menu.Items.AddRange(lluvia);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Casilla("Sincronizar pantalla de bloqueo", 5));
        menu.Items.Add(Casilla("Animar con batería", 3));
        menu.Items.Add(mp);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Abrir carpeta de vídeos", null, delegate { Directory.CreateDirectory(Carpeta); Process.Start(Carpeta); });
        menu.Items.Add("Salir", null, delegate { Soltar(); icono.Visible = false; ExitThread(); });

        // cada fondo enseña solo lo que se le puede cambiar
        menu.Opening += delegate
        {
            ListarFondos(mf);
            string tema = Path.Combine(Carpeta, fondo);
            mt.Visible = actual != "";
            mt.Text = ((fondo == Path.GetFileName(actual) ? "" : fondo + " - ") + Path.GetFileNameWithoutExtension(actual)).Replace("&", "&&");
            ms.Visible = mr.Visible = actual != "" && Directory.Exists(tema) && Videos(tema).Length > 1;
            foreach (ToolStripMenuItem m in lluvia) m.Visible = actual == "";
        };

        using (Bitmap b = new Bitmap(32, 32))
        using (Graphics g = Graphics.FromImage(b))
        using (Font f = new Font("MS Gothic", 28, FontStyle.Bold, GraphicsUnit.Pixel))
        {
            g.Clear(Color.Black);
            g.DrawString("ﾈ", f, Brushes.Lime, 4, 2);
            icono.Icon = Icon.FromHandle(b.GetHicon());
        }
        icono.ContextMenuStrip = menu;
        icono.Visible = !salva;

        SystemEvents.SessionSwitch += delegate(object s, SessionSwitchEventArgs e)
        {
            if (e.Reason == SessionSwitchReason.SessionLock) bloqueado = true;
            if (e.Reason == SessionSwitchReason.SessionUnlock) bloqueado = false;
        };

        reloj.Tick += delegate { Tick(); };
        reloj.Interval = Ritmo;
        reloj.Start();
    }

    ToolStripMenuItem Casilla(string titulo, int cual)
    {
        ToolStripMenuItem m = new ToolStripMenuItem(titulo);
        m.Checked = op[cual] == 1;
        m.Click += delegate { op[cual] = 1 - op[cual]; m.Checked = op[cual] == 1; Guardar(); ultimaRevision = -1; };
        return m;
    }

    ToolStripMenuItem Submenu(string titulo, string[] nombres, int cual)
    {
        ToolStripMenuItem m = new ToolStripMenuItem(titulo);
        for (int i = 0; i < nombres.Length; i++)
        {
            int v = i;
            ToolStripMenuItem it = new ToolStripMenuItem(nombres[i]);
            it.Checked = op[cual] == i;
            it.Click += delegate
            {
                op[cual] = v;
                foreach (ToolStripMenuItem x in m.DropDownItems) x.Checked = x == it;
                Guardar();
                Pintar();       // para que se vea aunque este en pausa
            };
            m.DropDownItems.Add(it);
        }
        return m;
    }

    void ListarFondos(ToolStripMenuItem m)
    {
        m.DropDownItems.Clear();
        AgregarFondo(m, "Matrix", "");
        if (!Directory.Exists(Carpeta)) return;
        foreach (string t in Directory.GetDirectories(Carpeta))
            if (Videos(t).Length > 0 && !EsVersion(t)) AgregarFondo(m, Path.GetFileName(t), Path.GetFileName(t));
        foreach (string f in Videos(Carpeta))
            AgregarFondo(m, Path.GetFileNameWithoutExtension(f), Path.GetFileName(f));
    }

    static string[] Videos(string dir)
    {
        return Array.FindAll(Directory.GetFiles(dir), delegate(string f)
        {
            return Array.IndexOf(new string[] { ".mp4", ".m4v", ".mov", ".wmv" }, Path.GetExtension(f).ToLower()) >= 0;
        });
    }

    // carpetas 1080p, 1200p...
    static bool EsVersion(string dir)
    {
        int n;
        return dir.EndsWith("p") && int.TryParse(Path.GetFileName(dir).TrimEnd('p'), out n);
    }

    string Elegir()
    {
        if (fondo == "") return "";
        string ruta = Path.Combine(Carpeta, fondo);
        double s = crono.Elapsed.TotalSeconds;
        bool vale = actual != "" && (actual == ruta || Path.GetDirectoryName(actual) == ruta) && File.Exists(actual);
        double espera = fallo ? Math.Min(5 * (fallos + 1), 60) : Rotacion[op[4]] * 60;
        if (vale && !siguiente && (parado || s - cambiado < espera)) return actual;

        siguiente = false;
        cambiado = s;
        fallos = fallo ? fallos + 1 : 0;
        // tras un fallo se vuelve a montar aunque toque el mismo
        if (fallo) montado = null;
        if (File.Exists(ruta)) return ruta;

        List<string> l = new List<string>(Directory.Exists(ruta) ? Videos(ruta) : new string[0]);
        if (l.Count == 0) return "";
        // al azar, pero sin repetir hasta que salgan todos
        cola.RemoveAll(delegate(string f) { return !l.Contains(f); });
        if (cola.Count == 0) cola.AddRange(l);
        string toca;
        do toca = cola[azar.Next(cola.Count)];
        while (toca == actual && cola.Count > 1);
        cola.Remove(toca);
        return toca;
    }

    static void Anotar(string s)
    {
        string log = Path.Combine(Application.StartupPath, "katana.log");
        try
        {
            if (File.Exists(log) && new FileInfo(log).Length > 100000) File.Delete(log);
            File.AppendAllText(log, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss ") + s + "\r\n");
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    void AgregarFondo(ToolStripMenuItem m, string titulo, string fichero)
    {
        ToolStripMenuItem it = new ToolStripMenuItem(titulo.Replace("&", "&&"));
        it.Checked = fichero == (actual == "" ? "" : fondo);
        it.Click += delegate { fondo = fichero; Guardar(); ultimaRevision = -1; };
        m.DropDownItems.Add(it);
    }

    void Guardar()
    {
        try
        {
            // con otro nombre primero, para no quedarse sin configuracion si se corta
            File.WriteAllText(Config + ".tmp", string.Join(" ", op) + "\r\n" + fondo);
            if (File.Exists(Config)) File.Replace(Config + ".tmp", Config, null);
            else File.Move(Config + ".tmp", Config);
        }
        catch (Exception e) { icono.ShowBalloonTip(3000, "Katana", "No se pudo guardar: " + e.Message, ToolTipIcon.Warning); }
    }

    void Leer()
    {
        string[] l;
        try { l = File.ReadAllLines(Config); }
        catch (IOException) { return; }
        catch (UnauthorizedAccessException) { return; }
        if (l.Length == 0) return;
        if (l.Length > 1 && l[1].IndexOfAny(Path.GetInvalidFileNameChars()) < 0) fondo = l[1].Trim();
        string[] s = l[0].Split(' ');
        int[] max = { Colores.Length, Velocidades.Length, Densidades.Length, 2, Rotacion.Length, 2 };
        int v;
        for (int i = 0; i < op.Length && i < s.Length; i++)
            if (int.TryParse(s[i], out v) && v >= 0 && v < max[i]) op[i] = v;
    }

    void Tick()
    {
        try { Paso(); }
        catch (Exception e)
        {
            // se suelta todo y se vuelve a intentar; pasa al reiniciar explorer o el driver
            Soltar();
            Video.Reiniciar();
            montado = null;
            if (e.Message != ultimoError) Anotar("error: " + e.Message);
            ultimoError = e.Message;
            if (salva) { ExitThread(); return; }
            reloj.Interval = 2000;
            Estado("error: " + e.Message);
        }
    }

    void Paso()
    {
        double ahora = crono.Elapsed.TotalSeconds;
        if (salva)
        {
            // el primer segundo no cuenta, puede venir del clic que lo lanza
            if (ahora < 1) entrada = Win.UltimaEntrada();
            else if (entrada != Win.UltimaEntrada())
            {
                Anotar("salvapantallas cerrado a los " + (int)ahora + " s");
                Soltar();
                ExitThread();
                return;
            }
        }
        if (ultimaRevision < 0 || ahora - ultimaRevision > 0.5) { ultimaRevision = ahora; Revisar(); }

        // tope para que no pegue un salto al volver de una pausa
        t += (float)Math.Min(ahora - ultimo, 0.1) * Velocidades[op[1]];
        ultimo = ahora;
        // shortcut: salto visible cada hora larga, hacer el estado por columna si molesta
        if (t > 4096) t = 0;

        if (reloj.Interval == Ritmo) Pintar();
    }

    void Pintar()
    {
        if (matrix == null) return;
        foreach (Pantalla p in pantallas)
            if (!p.Tapada) { matrix.Dibujar(p, t, Colores[op[0]], Densidades[op[2]]); Win.SwapBuffers(p.Dc); }
    }

    void Revisar()
    {
        // si explorer se reinicia se lleva las ventanas por delante
        foreach (Pantalla p in pantallas) if (!Win.IsWindow(p.Handle)) montado = null;

        // para saber si el salvapantallas salta o algo lo frena
        int quieto = Environment.TickCount - Win.UltimaEntrada(), energia;
        if (quieto < 330000) anotado = false;
        else if (!anotado && !salva)
        {
            anotado = true;
            Win.CallNtPowerInformation(16, IntPtr.Zero, 0, out energia, 4);
            Anotar("5:30 sin tocar el PC, pantalla retenida por algun programa: " + ((energia & 2) != 0 ? "si" : "no"));
        }
        if (avisos.Reanudado) { avisos.Reanudado = false; montado = null; }
        actual = Elegir();
        string ahora = actual + "|" + Disposicion();
        if (ahora != montado) { Montar(); montado = ahora; }
        if (!salva && op[5] == 1) Sincronizar();
        if (!salva) Adaptar();

        Win.ENERGIA e;
        Win.GetSystemPowerStatus(out e);
        string motivo = pausa ? "en pausa" : avisos.Apagada ? "pantalla apagada" : bloqueado && !salva ? "sesión bloqueada"
            : e.Ahorro == 1 ? "en pausa por ahorro de energía" : op[3] == 0 && e.Enchufe == 0 ? "en pausa por batería" : null;
        if (motivo == null && !salva)
        {
            MarcarTapadas();
            if (pantallas.TrueForAll(delegate(Pantalla p) { return p.Tapada; })) motivo = "tapado";
        }
        parado = motivo != null;
        fallo = false;
        for (int i = 0; i < videos.Count; i++)
        {
            videos[i].Andar(!parado && !pantallas[i].Tapada);
            if (videos[i].Error != 0) fallo = true;
        }
        if (fallo) motivo = "no puedo reproducir " + Path.GetFileName(actual);
        else ultimoError = null;
        int ms = motivo == null && matrix != null ? Ritmo : salva ? 100 : 500;
        if (reloj.Interval != ms) reloj.Interval = ms;
        Estado(motivo ?? (conversor != null ? "adaptando vídeos" : "en marcha"));
    }

    // los videos nuevos se pasan al tamaño de cada pantalla con convertir.ps1
    void Adaptar()
    {
        if (conversor != null)
        {
            if (!conversor.HasExited) return;
            conversor.Dispose();
            conversor = null;
            for (int i = 0; i < videos.Count; i++)
                if (videos[i].Fichero != Version(actual, Alto(pantallas[i].Zona.Size), int.MaxValue)) montado = null;
        }
        double s = crono.Elapsed.TotalSeconds;
        if (s - ultimaBusqueda < 20 && ultimaBusqueda >= 0 || SystemInformation.PowerStatus.PowerLineStatus == PowerLineStatus.Offline) return;
        bool primera = ultimaBusqueda < 0;
        ultimaBusqueda = s;
        try
        {
            List<string> nuevos = SinAdaptar();
            // la primera vez va siempre, para retirar lo que sobre
            if (nuevos.Count == 0 && !primera) return;
            conversor = Process.Start(new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -File \"" + Path.Combine(Application.StartupPath, "convertir.ps1") + "\"")
                { UseShellExecute = false, CreateNoWindow = true });
            pedidos.AddRange(nuevos);
            conversor.PriorityClass = ProcessPriorityClass.BelowNormal;
        }
        catch (IOException) { }                     // a medio copiar
        catch (InvalidOperationException) { }       // ya ha acabado
        catch (Exception e) { Anotar("convertir: " + e.Message); }
    }

    List<string> SinAdaptar()
    {
        List<string> l = new List<string>();
        if (!Directory.Exists(Carpeta)) return l;
        List<string> dirs = new List<string>(Directory.GetDirectories(Carpeta));
        dirs.Add(Carpeta);
        foreach (string dir in dirs)
        {
            if (EsVersion(dir)) continue;
            foreach (string f in Videos(dir))
                foreach (Pantalla p in pantallas)
                {
                    int alto = Alto(p.Zona.Size);
                    string clave = f + "|" + new FileInfo(f).Length + "|" + alto;
                    if (pedidos.Contains(clave) || l.Contains(clave)) continue;
                    // una algo mayor ya sirve, no compensa otra por cada monitor que se enchufe
                    if (Version(f, alto, alto * 8 / 5) != f) continue;
                    File.OpenRead(f).Close();
                    l.Add(clave);
                }
        }
        return l;
    }

    // en otro proceso, para no cargar WinRT en el que se queda abierto
    void Sincronizar()
    {
        if (hijo != null)
        {
            if (!hijo.HasExited)
            {
                if (crono.Elapsed.TotalSeconds - lanzado > 30) hijo.Kill();
                return;
            }
            if (hijo.ExitCode != 0 && !avisado) icono.ShowBalloonTip(3000, "Katana", "No se pudo cambiar la pantalla de bloqueo", ToolTipIcon.Warning);
            avisado = hijo.ExitCode != 0;
            hijo.Dispose();
            hijo = null;
        }
        string toca = actual != "" ? "\"" + actual + "\"" : op[0] + " " + op[2];
        if (toca == bloqueoPuesto) return;
        bloqueoPuesto = toca;
        lanzado = crono.Elapsed.TotalSeconds;
        hijo = Process.Start(new ProcessStartInfo(Application.ExecutablePath, "/bloqueo " + toca) { UseShellExecute = false });
    }

    static int PonerBloqueo(string[] a)
    {
        try
        {
            string jpg = Path.Combine(Application.StartupPath, "bloqueo.jpg");
            if (a.Length == 2) jpg = Bloqueo.Captura(a[1]);
            else
            {
                Rectangle z = Rectangle.Empty;
                foreach (Win.MONITORINFO m in Monitores())
                    if (Rect(m.Monitor).Width > z.Width) z = new Rectangle(Point.Empty, Rect(m.Monitor).Size);
                using (Bitmap b = Foto(z, Colores[int.Parse(a[1])], Densidades[int.Parse(a[2])])) Bloqueo.Jpg(b, jpg);
            }
            Bloqueo.Poner(jpg);
            return 0;
        }
        catch (Exception e) { Anotar("bloqueo: " + e.GetBaseException().Message); return 1; }
    }

    void Estado(string s)
    {
        s = "Katana: " + s;
        if (s.Length > 63) s = s.Substring(0, 63);
        if (icono.Text != s) icono.Text = s;
    }

    void Montar()
    {
        Soltar();
        if (fallo) Video.Reiniciar();
        foreach (Win.MONITORINFO m in Monitores())
            pantallas.Add(new Pantalla(Rect(m.Monitor), Rect(m.Work)));
        if (pantallas.Count == 0) throw new Exception("sin monitores");
        if (actual != "")
        {
            foreach (Pantalla p in pantallas)
            {
                if (salva) p.Mostrar(); else p.Enganchar();
                videos.Add(new Video(p.Handle, p.Zona.Size, Version(actual, Alto(p.Zona.Size), int.MaxValue)));
            }
            return;
        }
        foreach (Pantalla p in pantallas) p.PrepararGL();
        matrix = new Matrix(pantallas[0].Dc);
        foreach (Pantalla p in pantallas)
        {
            if (salva) p.Mostrar(); else p.Enganchar();
            // un primer fotograma aunque arranque en pausa
            matrix.Dibujar(p, t, Colores[op[0]], Densidades[op[2]]);
            Win.SwapBuffers(p.Dc);
        }
    }

    // shortcut: da por hecho video 16:9, leer su tamaño si se usan otros formatos
    static int Alto(Size z) { return Math.Max(z.Height, (int)Math.Round(z.Width * 9 / 16.0)); }

    // la version mas pequeña (carpetas 1080p, 1200p...) que cubre la pantalla; si no hay, el original
    static string Version(string original, int hace, int tope)
    {
        int mejor = int.MaxValue;
        string ruta = original;
        foreach (string dir in Directory.GetDirectories(Path.GetDirectoryName(original), "*p"))
        {
            int alto;
            string f = Path.Combine(dir, Path.GetFileNameWithoutExtension(original) + ".mp4");
            if (!int.TryParse(Path.GetFileName(dir).TrimEnd('p'), out alto) || alto < hace || alto > tope || alto >= mejor || !File.Exists(f)) continue;
            mejor = alto;
            ruta = f;
        }
        return ruta;
    }

    void Soltar()
    {
        if (matrix != null) matrix.Cerrar();
        matrix = null;
        foreach (Video v in videos) v.Cerrar();
        videos.Clear();
        foreach (Pantalla p in pantallas) p.Cerrar();
        pantallas.Clear();
    }

    static List<Win.MONITORINFO> Monitores()
    {
        List<Win.MONITORINFO> l = new List<Win.MONITORINFO>();
        Win.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, delegate(IntPtr m, IntPtr dc, IntPtr r, IntPtr x)
        {
            Win.MONITORINFO i = new Win.MONITORINFO();
            i.Size = Marshal.SizeOf(typeof(Win.MONITORINFO));
            if (Win.GetMonitorInfo(m, ref i)) l.Add(i);
            return true;
        }, IntPtr.Zero);
        return l;
    }

    // incluye Progman porque su origen se mueve al poner un monitor a la izquierda o encima
    static string Disposicion()
    {
        Win.RECT o;
        Win.GetWindowRect(Win.FindWindow("Progman", null), out o);
        string s = Rect(o).ToString();
        foreach (Win.MONITORINFO m in Monitores()) s += Rect(m.Monitor).ToString() + Rect(m.Work);
        return s;
    }

    static Rectangle Rect(Win.RECT r) { return Rectangle.FromLTRB(r.L, r.T, r.R, r.B); }

    // cuenta todas las ventanas juntas: dos a media pantalla tambien tapan
    void MarcarTapadas()
    {
        List<Region> libre = pantallas.ConvertAll<Region>(delegate(Pantalla p) { return new Region(p.Trabajo); });
        Win.EnumWindows(delegate(IntPtr h, IntPtr l)
        {
            int oculta;
            if (!Win.IsWindowVisible(h) || Win.IsIconic(h)) return true;
            // fuera overlays: TRANSPARENT y TOOLWINDOW
            if ((Win.GetWindowLong(h, -20) & (0x20 | 0x80)) != 0) return true;
            if (Win.DwmGetWindowAttribute(h, 14, out oculta, 4) == 0 && oculta != 0) return true;
            StringBuilder c = new StringBuilder(64);
            Win.GetClassName(h, c, 64);
            if (c.ToString() == "Progman" || c.ToString() == "WorkerW") return true;
            Win.RECT r;
            // sin el borde invisible de las ventanas
            if (Win.DwmGetWindowAttribute(h, 9, out r, 16) != 0) Win.GetWindowRect(h, out r);
            foreach (Region g in libre) g.Exclude(Rect(r));
            return true;
        }, IntPtr.Zero);

        using (System.Drawing.Drawing2D.Matrix nada = new System.Drawing.Drawing2D.Matrix())
            for (int i = 0; i < pantallas.Count; i++)
            {
                float area = 0;
                foreach (RectangleF q in libre[i].GetRegionScans(nada)) area += q.Width * q.Height;
                // las rendijas entre ventanas no cuentan
                pantallas[i].Tapada = area < pantallas[i].Trabajo.Width * pantallas[i].Trabajo.Height * 0.02f;
                libre[i].Dispose();
            }
    }

    static Bitmap Foto(Rectangle z, Color color, float densidad)
    {
        Pantalla p = new Pantalla(z, z);
        p.PrepararGL();
        Matrix m = new Matrix(p.Dc);
        m.Dibujar(p, 30, color, densidad);
        Bitmap b = new Bitmap(z.Width, z.Height, PixelFormat.Format32bppRgb);
        BitmapData d = b.LockBits(z, ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
        GL.glReadPixels(0, 0, z.Width, z.Height, 0x80E1, 0x1401, d.Scan0);
        b.UnlockBits(d);
        b.RotateFlip(RotateFlipType.RotateNoneFlipY);
        int err = GL.glGetError();
        m.Cerrar();
        p.Cerrar();
        if (err != 0) throw new Exception("OpenGL " + err);
        return b;
    }

    // saca un fotograma a PNG y falla si sale negro o el shader no compila
    static int Probar(string salida)
    {
        using (Bitmap b = Foto(new Rectangle(0, 0, 1920, 1080), Colores[0], Densidades[1]))
        {
            b.Save(salida);
            long verde = 0;
            for (int y = 0; y < b.Height; y += 8)
                for (int x = 0; x < b.Width; x += 8) verde += b.GetPixel(x, y).G;
            return verde / (b.Width * b.Height / 64) > 2 ? 0 : 1;
        }
    }

    [STAThread]
    static int Main(string[] args)
    {
        Win.SetProcessDpiAwarenessContext((IntPtr)(-4));
        Application.ThreadException += delegate(object o, ThreadExceptionEventArgs e) { Anotar("error: " + e.Exception.Message); };
        if (args.Length == 2 && args[0] == "/test") return Probar(args[1]);
        string modo = args.Length > 0 ? args[0].ToLower() : "";
        if (modo == "/bloqueo") return PonerBloqueo(args);
        if (modo.StartsWith("/s"))
        {
            Application.Run(new Programa(true));
            return 0;
        }
        if (modo.StartsWith("/p")) return 0;
        if (modo.StartsWith("/c") || Application.ExecutablePath.ToLower().EndsWith(".scr"))
        {
            MessageBox.Show("El salvapantallas usa el fondo elegido en el icono de Katana.", "Katana");
            return 0;
        }
        bool nuevo;
        using (Mutex mx = new Mutex(true, "Katana", out nuevo))
        {
            if (!nuevo) return 0;
            Application.EnableVisualStyles();
            Application.Run(new Programa(false));
        }
        return 0;
    }
}
