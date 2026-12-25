using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;

sealed partial class Lab14Window
{
    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.UseProgram(program);

        Vector3 camera = new(0, 4.2f, 8.5f);
        Matrix4 view = Matrix4.LookAt(camera, new Vector3(0, 0.25f, 0), Vector3.UnitY);
        float aspect = Math.Max(1, FramebufferSize.X) / (float)Math.Max(1, FramebufferSize.Y);
        Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(45), aspect, 0.1f, 100f);
        GL.UniformMatrix4(Uniform("view"), false, ref view);
        GL.UniformMatrix4(Uniform("projection"), false, ref projection);
        GL.Uniform3(Uniform("cameraPosition"), camera);
        SendLights();

        GL.ActiveTexture(TextureUnit.Texture0);
        GL.Uniform1(Uniform("objectTexture"), 0);
        foreach (SceneObject obj in scene)
        {
            GL.Uniform1(Uniform("shading"), (int)obj.Model);
            GL.BindTexture(TextureTarget.Texture2D, obj.Texture);
            GL.BindVertexArray(obj.Vao);
            GL.DrawArrays(PrimitiveType.Triangles, 0, obj.VertexCount);
        }
        GL.BindVertexArray(0);
        SwapBuffers();
    }
}
