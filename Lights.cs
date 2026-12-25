using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

sealed partial class Lab14Window
{
    private enum LightType { Point, Directional, Spot }
    private LightType selected = LightType.Point;
    private Vector3 pointPosition = new(-2, 3, 2);
    private Vector3 spotPosition = new(1.5f, 4, 3);
    private float pointIntensity = 1.1f, sunIntensity = 0.5f, spotIntensity = 1.25f;
    private float sunYaw = -35, sunPitch = -45;
    private float spotYaw = 5, spotPitch = -53, spotAngle = 15;

    private void UpdateLights(KeyboardState keys, float dt)
    {
        if (keys.IsKeyDown(Keys.D1)) selected = LightType.Point;
        if (keys.IsKeyDown(Keys.D2)) selected = LightType.Directional;
        if (keys.IsKeyDown(Keys.D3)) selected = LightType.Spot;

        float Axis(Keys plus, Keys minus) => (keys.IsKeyDown(plus) ? 1 : 0) - (keys.IsKeyDown(minus) ? 1 : 0);
        Vector3 move = new(Axis(Keys.D, Keys.A), Axis(Keys.E, Keys.Q), Axis(Keys.S, Keys.W));
        float intensity = Axis(Keys.Equal, Keys.Minus) * dt;
        float yaw = Axis(Keys.Right, Keys.Left) * 45 * dt;
        float pitch = Axis(Keys.Up, Keys.Down) * 45 * dt;

        switch (selected)
        {
            case LightType.Point:
                pointPosition += move * (2 * dt);
                pointIntensity = Math.Max(0, pointIntensity + intensity);
                break;
            case LightType.Directional:
                sunYaw += yaw;
                sunPitch = Math.Clamp(sunPitch + pitch, -90, 90);
                sunIntensity = Math.Max(0, sunIntensity + intensity);
                break;
            case LightType.Spot:
                spotPosition += move * (2 * dt);
                spotYaw += yaw;
                spotPitch = Math.Clamp(spotPitch + pitch, -90, 90);
                spotIntensity = Math.Max(0, spotIntensity + intensity);
                spotAngle = Math.Clamp(spotAngle + Axis(Keys.RightBracket, Keys.LeftBracket) * 20 * dt, 1, 89);
                break;
        }
    }

    private static Vector3 Direction(float yaw, float pitch)
    {
        float a = MathHelper.DegreesToRadians(yaw);
        float b = MathHelper.DegreesToRadians(pitch);
        return new(MathF.Sin(a) * MathF.Cos(b), MathF.Sin(b), -MathF.Cos(a) * MathF.Cos(b));
    }

    private void SendLights()
    {
        GL.Uniform3(Uniform("pointPosition"), pointPosition);
        GL.Uniform1(Uniform("pointIntensity"), pointIntensity);
        GL.Uniform3(Uniform("sunDirection"), Direction(sunYaw, sunPitch));
        GL.Uniform1(Uniform("sunIntensity"), sunIntensity);
        GL.Uniform3(Uniform("spotPosition"), spotPosition);
        GL.Uniform3(Uniform("spotDirection"), Direction(spotYaw, spotPitch));
        GL.Uniform1(Uniform("spotIntensity"), spotIntensity);
        GL.Uniform1(Uniform("spotCosCutoff"), MathF.Cos(MathHelper.DegreesToRadians(spotAngle)));
    }
}
