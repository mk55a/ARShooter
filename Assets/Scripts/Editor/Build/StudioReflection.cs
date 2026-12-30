using UnityEditor;
using UnityEngine;

namespace ARShooter.EditorTools.Build
{
    /// <summary>
    /// Paints the small picture that metal reflects: a dark room with a wide soft light above and a thin strip at
    /// each side, like a photo studio. Costs one tiny texture, against live reflections of the real room.
    /// </summary>
    public static class StudioReflection
    {
        private const int Size = 64;

        public static void Build()
        {
            if (AssetDatabase.LoadAssetAtPath<Cubemap>(ProjectPaths.StudioReflection) != null) return;
            ProjectPaths.EnsureFolderFor(ProjectPaths.StudioReflection);
            var cube = new Cubemap(Size, TextureFormat.RGBAHalf, true);
            for (int f = 0; f < 6; f++)
            {
                var face = (CubemapFace)f;
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++) cube.SetPixel(face, x, y, Studio(Direction(face, x, y)));
                }
            }

            cube.Apply(true);
            AssetDatabase.CreateAsset(cube, ProjectPaths.StudioReflection);
        }

        private static Color Studio(Vector3 d)
        {
            Color room = Color.Lerp(new Color(0.10f, 0.11f, 0.13f), new Color(0.34f, 0.38f, 0.44f), Mathf.SmoothStep(0f, 1f, d.y * 0.5f + 0.5f));
            float top = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.72f, 0.92f, d.y));
            float side = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.86f, 0.96f, Mathf.Abs(d.x))) * Mathf.InverseLerp(-0.2f, 0.25f, d.y);
            return room + new Color(1.5f, 1.6f, 1.75f) * top + new Color(0.7f, 0.85f, 1f) * side;
        }

        private static Vector3 Direction(CubemapFace face, int x, int y)
        {
            float u = (x + 0.5f) / Size * 2f - 1f;
            float v = (y + 0.5f) / Size * 2f - 1f;
            Vector3 d = face switch
            {
                CubemapFace.PositiveX => new Vector3(1f, -v, -u),
                CubemapFace.NegativeX => new Vector3(-1f, -v, u),
                CubemapFace.PositiveY => new Vector3(u, 1f, v),
                CubemapFace.NegativeY => new Vector3(u, -1f, -v),
                CubemapFace.PositiveZ => new Vector3(u, -v, 1f),
                _ => new Vector3(-u, -v, -1f),
            };
            return d.normalized;
        }
    }
}
