using System.Globalization;
using OpenTK.Mathematics;

static class ObjLoader
{
    // В наших OBJ каждая вершина грани задана как v/vt/vn.
    public static float[] Load(string filename)
    {
        var positions = new List<Vector3>();
        var texCoords = new List<Vector2>();
        var normals = new List<Vector3>();
        var result = new List<float>();

        foreach (string line in File.ReadLines(filename))
        {
            string[] p = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (p.Length == 0) continue;
            switch (p[0])
            {
                case "v": positions.Add(new(Number(p[1]), Number(p[2]), Number(p[3]))); break;
                case "vt": texCoords.Add(new(Number(p[1]), Number(p[2]))); break;
                case "vn": normals.Add(new(Number(p[1]), Number(p[2]), Number(p[3]))); break;
                case "f":
                    for (int i = 2; i < p.Length - 1; i++)
                    {
                        AddVertex(p[1]);
                        AddVertex(p[i]);
                        AddVertex(p[i + 1]);
                    }
                    break;
            }
        }
        return result.ToArray();

        void AddVertex(string vertex)
        {
            string[] indices = vertex.Split('/');
            Vector3 pos = positions[int.Parse(indices[0]) - 1];
            Vector2 uv = texCoords[int.Parse(indices[1]) - 1];
            Vector3 n = normals[int.Parse(indices[2]) - 1];
            result.AddRange([pos.X, pos.Y, pos.Z, uv.X, uv.Y, n.X, n.Y, n.Z]);
        }
    }

    private static float Number(string value) => float.Parse(value, CultureInfo.InvariantCulture);
}
