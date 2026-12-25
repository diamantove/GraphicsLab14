using OpenTK.Graphics.OpenGL4;

sealed partial class Lab14Window
{
    private const string VertexSource = @"
        #version 330 core
        layout(location = 0) in vec3 coord;
        layout(location = 1) in vec2 texCoord;
        layout(location = 2) in vec3 normal;
        uniform mat4 view;
        uniform mat4 projection;
        out vec2 uv;
        out vec3 position;
        out vec3 worldNormal;

        void main() {
            position = coord;
            worldNormal = normal;
            uv = texCoord;
            gl_Position = projection * view * vec4(coord, 1.0);
        }
    ";

    private const string FragmentSource = @"
        #version 330 core
        in vec2 uv;
        in vec3 position;
        in vec3 worldNormal;
        out vec4 result;

        uniform sampler2D objectTexture;
        uniform int shading;
        uniform vec3 cameraPosition;
        uniform vec3 pointPosition, sunDirection, spotPosition, spotDirection;
        uniform float pointIntensity, sunIntensity, spotIntensity, spotCosCutoff;

        // L: fragment to light, V: fragment to camera.
        float lighting(vec3 N, vec3 L, vec3 V) {
            float diffuse = max(dot(N, L), 0.0);
            if (shading == 0) { // Phong
                if (diffuse == 0.0) return 0.0;
                vec3 R = reflect(-L, N);
                float specular = pow(max(dot(R, V), 0.0), 32.0);
                return diffuse + 0.65 * specular;
            }
            if (shading == 1) { // Toon, slide 64
                float level = 0.2 + diffuse;
                if (level < 0.4) return 0.3;
                if (level < 0.7) return 1.0;
                return 1.3;
            }
            // Minnaert, slide 38
            const float k = 0.8;
            float d1 = pow(diffuse, 1.0 + k);
            float d2 = pow(1.0 - clamp(dot(N, V), 0.0, 1.0), 1.0 - k);
            return d1 * d2;
        }

        float attenuation(vec3 delta) {
            return 1.0 / (1.0 + 0.12 * dot(delta, delta));
        }

        void main() {
            vec3 N = normalize(worldNormal);
            vec3 V = normalize(cameraPosition - position);
            float light = 0.14; // ambient

            vec3 toPoint = pointPosition - position;
            light += pointIntensity * attenuation(toPoint) * lighting(N, normalize(toPoint), V);
            light += sunIntensity * lighting(N, -normalize(sunDirection), V);

            vec3 toSpot = spotPosition - position;
            vec3 L = normalize(toSpot);
            float cone = dot(normalize(spotDirection), -L);
            if (cone > spotCosCutoff)
                light += spotIntensity * pow(cone, 4.0) * attenuation(toSpot) * lighting(N, L, V);

            result = vec4(texture(objectTexture, uv).rgb * light, 1.0);
        }
    ";

    private int Uniform(string name) => GL.GetUniformLocation(program, name);

    private void InitShaders()
    {
        int vertex = Compile(ShaderType.VertexShader, VertexSource);
        int fragment = Compile(ShaderType.FragmentShader, FragmentSource);
        program = GL.CreateProgram();
        GL.AttachShader(program, vertex);
        GL.AttachShader(program, fragment);
        GL.LinkProgram(program);
        GL.DeleteShader(vertex);
        GL.DeleteShader(fragment);
        GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int linked);
        if (linked == 0) throw new Exception(GL.GetProgramInfoLog(program));
    }

    private static int Compile(ShaderType type, string source)
    {
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);
        GL.GetShader(shader, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0) throw new Exception(GL.GetShaderInfoLog(shader));
        return shader;
    }
}
