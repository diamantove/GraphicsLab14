using OpenTK.Graphics.OpenGL4;

enum Shading { Phong, Toon, Minnaert }

sealed class SceneObject
{
    public readonly int Vao, Vbo, VertexCount, Texture;
    public readonly Shading Model;

    public SceneObject(string name, int texture, Shading model)
    {
        Model = model;
        Texture = texture;
        float[] vertices = ObjLoader.Load(Path.Combine(AppContext.BaseDirectory, "Assets", name + ".obj"));
        VertexCount = vertices.Length / 8;
        Vao = GL.GenVertexArray();
        GL.BindVertexArray(Vao);
        Vbo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, Vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

        // XYZ, UV, нормаль XYZ
        const int stride = 8 * sizeof(float);
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, 0);
        GL.EnableVertexAttribArray(1);
        GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, stride, 3 * sizeof(float));
        GL.EnableVertexAttribArray(2);
        GL.VertexAttribPointer(2, 3, VertexAttribPointerType.Float, false, stride, 5 * sizeof(float));
        GL.BindVertexArray(0);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
    }
}
