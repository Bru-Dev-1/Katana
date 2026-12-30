using System;
using System.Drawing;
using System.Runtime.InteropServices;

// Media Foundation: los metodos _n solo guardan el hueco en la vtable
[ComImport, Guid("2cd2d921-c447-44a7-a13c-4adabfc247e3"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMFAttributes
{
    void _1(); void _2(); void _3(); void _4(); void _5(); void _6(); void _7(); void _8(); void _9();
    void _10(); void _11(); void _12(); void _13(); void _14(); void _15(); void _16(); void _17(); void _18();
    void SetUINT32([In] ref Guid k, int v);
    void SetUINT64([In] ref Guid k, long v);
    void _21(); void _22(); void _23(); void _24();
    void SetUnknown([In] ref Guid k, [MarshalAs(UnmanagedType.IUnknown)] object v);
}

[ComImport, Guid("fee7c112-e776-42b5-9bbf-0048524e2bd5"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMFMediaEngineNotify
{
    void EventNotify(int ev, IntPtr p1, int p2);
}

[ComImport, Guid("4d645ace-26aa-4688-9be1-df3516990b93"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMFMediaEngineClassFactory
{
    void CreateInstance(int flags, IMFAttributes a, out IMFMediaEngineEx e);
}

[ComImport, Guid("83015ead-b1e6-40d0-a98a-37145ffe1ad1"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMFMediaEngineEx
{
    void _1(); void _2(); void _3();
    void SetSource([MarshalAs(UnmanagedType.BStr)] string url);
    void _5(); void _6(); void _7(); void _8(); void _9(); void _10(); void _11(); void _12(); void _13();
    void _14();
    void _15(); void _16(); void _17(); void _18(); void _19(); void _20(); void _21(); void _22(); void _23();
    void _24(); void _25(); void _26(); void _27(); void _28();
    void SetLoop(bool v);
    void Play();
    void Pause();
    void _32();
    void SetMuted(bool v);
    void _34(); void _35(); void _36(); void _37();
    [PreserveSig] int GetNativeVideoSize(out int w, out int h);
    void _39();
    void Shutdown();
    void _41(); void _42(); void _43(); void _44();
    void UpdateVideoStream([In] ref RectF origen, [In] ref Win.RECT destino, [In] ref int borde);
}

[StructLayout(LayoutKind.Sequential)]
struct RectF { public float L, T, R, B; }

[ComImport, Guid("eb533d5d-2db6-40f8-97a9-494692014f07"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMFDXGIDeviceManager
{
    void _1(); void _2(); void _3(); void _4();
    void ResetDevice([MarshalAs(UnmanagedType.IUnknown)] object d, int token);
}

[ComImport, Guid("9b7e4e00-342c-4106-a19f-4f2704f689f0"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ID3D10Multithread
{
    [PreserveSig] void Enter();
    [PreserveSig] void Leave();
    [PreserveSig] bool SetMultithreadProtected(bool v);
}

class Video : IMFMediaEngineNotify
{
    [DllImport("mfplat")] static extern int MFStartup(int v, int f);
    [DllImport("mfplat", PreserveSig = false)] static extern void MFCreateAttributes(out IMFAttributes a, int n);
    [DllImport("mfplat", PreserveSig = false)] static extern void MFCreateDXGIDeviceManager(out int token, out IMFDXGIDeviceManager m);
    [DllImport("d3d11", PreserveSig = false)]
    static extern void D3D11CreateDevice(IntPtr ad, int tipo, IntPtr sw, int flags, IntPtr niveles, int n, int sdk,
        [MarshalAs(UnmanagedType.IUnknown)] out object dev, IntPtr nivel, IntPtr ctx);

    static Guid CALLBACK = new Guid("c60381b8-83a4-41f8-a3d0-de05076849a9");
    static Guid DXGI_MANAGER = new Guid("065702da-1094-486d-8617-ee7cc4ee4648");
    static Guid PLAYBACK_HWND = new Guid("d988879b-67c9-4d92-baa7-6eadd446039d");
    static Guid OUTPUT_FORMAT = new Guid("5066893c-8cf9-42bc-8b8a-472212e52726");

    IMFMediaEngineEx motor;
    // uno para todas las pantallas, cada dispositivo se come bastante RAM
    static IMFDXGIDeviceManager gestor;
    static object dispositivo;
    Size zona;
    bool ajustado, andando;
    public volatile int Error;
    public readonly string Fichero;

    public Video(IntPtr hwnd, Size tam, string fichero)
    {
        zona = tam;
        Fichero = fichero;
        if (gestor == null) Iniciar();

        IMFAttributes a;
        MFCreateAttributes(out a, 4);
        a.SetUnknown(ref CALLBACK, this);
        a.SetUnknown(ref DXGI_MANAGER, gestor);
        a.SetUINT64(ref PLAYBACK_HWND, hwnd.ToInt64());
        a.SetUINT32(ref OUTPUT_FORMAT, 87);     // B8G8R8A8

        object f = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("b44392da-499b-446b-a4cb-005fead0e6d5")));
        ((IMFMediaEngineClassFactory)f).CreateInstance(0, a, out motor);
        Marshal.ReleaseComObject(f);
        Marshal.ReleaseComObject(a);
        motor.SetMuted(true);
        motor.SetLoop(true);
        motor.SetSource(fichero);
    }

    static void Iniciar()
    {
        Marshal.ThrowExceptionForHR(MFStartup(0x20070, 0));
        int token;
        IMFDXGIDeviceManager g;
        // BGRA | VIDEO, para que decodifique la grafica
        D3D11CreateDevice(IntPtr.Zero, 1, IntPtr.Zero, 0x20 | 0x800, IntPtr.Zero, 0, 7, out dispositivo, IntPtr.Zero, IntPtr.Zero);
        ((ID3D10Multithread)dispositivo).SetMultithreadProtected(true);
        MFCreateDXGIDeviceManager(out token, out g);
        g.ResetDevice(dispositivo, token);
        gestor = g;
    }

    public void Andar(bool si)
    {
        if (!ajustado) Ajustar();
        if (si == andando) return;
        if (si) motor.Play(); else motor.Pause();
        andando = si;
    }

    // llena la pantalla recortando lo que sobre, sin deformar
    void Ajustar()
    {
        int w, h;
        if (motor.GetNativeVideoSize(out w, out h) < 0 || w == 0 || h == 0) return;
        float k = (float)zona.Width / zona.Height / ((float)w / h);
        RectF o = new RectF();
        o.R = o.B = 1;
        if (k < 1) { o.L = (1 - k) / 2; o.R = 1 - o.L; }
        else { o.T = (1 - 1 / k) / 2; o.B = 1 - o.T; }
        Win.RECT d = new Win.RECT();
        d.R = zona.Width; d.B = zona.Height;
        int negro = 0;
        motor.UpdateVideoStream(ref o, ref d, ref negro);
        ajustado = true;
    }

    public void EventNotify(int ev, IntPtr p1, int p2)
    {
        if (ev == 5) Error = p2 != 0 ? p2 : -1;
    }

    public void Cerrar()
    {
        // con la grafica reiniciada puede fallar, y da igual
        try { motor.Shutdown(); }
        catch (COMException) { }
        Marshal.ReleaseComObject(motor);
    }

    delegate int FEstado(IntPtr d);

    // si se reinicia el driver el dispositivo ya no vale; el siguiente video crea otro
    public static void Reiniciar()
    {
        if (gestor == null || Perdido() == 0) return;
        Marshal.ReleaseComObject(gestor);
        Marshal.ReleaseComObject(dispositivo);
        gestor = null;
        dispositivo = null;
    }

    static int Perdido()
    {
        Guid id = new Guid("db6f6ddb-ac77-4e88-8253-819df9bbf140");
        IntPtr u = Marshal.GetIUnknownForObject(dispositivo), d;
        Marshal.QueryInterface(u, ref id, out d);
        Marshal.Release(u);
        if (d == IntPtr.Zero) return -1;
        // GetDeviceRemovedReason, hueco 39 de ID3D11Device
        IntPtr f = Marshal.ReadIntPtr(Marshal.ReadIntPtr(d), 39 * IntPtr.Size);
        int r = ((FEstado)Marshal.GetDelegateForFunctionPointer(f, typeof(FEstado)))(d);
        Marshal.Release(d);
        return r;
    }
}
