using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

sealed partial class Lab14Window : GameWindow
{
    private int program;
    private SceneObject[] scene = [];

    public Lab14Window() : base(GameWindowSettings.Default, new NativeWindowSettings
    {
        ClientSize = new Vector2i(1000, 700),
        Title = "Lab 14 - Lighting",
        APIVersion = new Version(3, 3),
        Profile = ContextProfile.Core
    }) { VSync = VSyncMode.On; }

    protected override void OnLoad()
    {
        base.OnLoad();
        InitShaders();
        scene = [
            LoadObject("table", Shading.Phong),
            LoadObject("book", Shading.Toon),
            LoadObject("vase", Shading.Phong),
            LoadObject("apple", Shading.Toon),
            LoadObject("orange", Shading.Minnaert)
        ];
        GL.Enable(EnableCap.DepthTest);
        GL.ClearColor(0.09f, 0.12f, 0.17f, 1);
        GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
    }

    private static SceneObject LoadObject(string name, Shading model)
    {
        int texture = CreateTexture(Path.Combine(AppContext.BaseDirectory, "Assets", name + ".png"));
        return new SceneObject(name, texture, model);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        if (KeyboardState.IsKeyDown(Keys.Escape)) Close();
        UpdateLights(KeyboardState, (float)args.Time);
    }

    protected override void OnFramebufferResize(FramebufferResizeEventArgs args) => GL.Viewport(0, 0, args.Width, args.Height);

    protected override void OnUnload()
    {
        foreach (SceneObject obj in scene)
        {
            GL.DeleteVertexArray(obj.Vao);
            GL.DeleteBuffer(obj.Vbo);
            GL.DeleteTexture(obj.Texture);
        }
        GL.DeleteProgram(program);
        base.OnUnload();
    }
}
