using UnityEngine;

namespace ResearchTrace.Foundation
{
    internal sealed partial class ReceptionEnvironment
    {
        private const string UmsMaterial = "Official UMS wordmark";

        private void InitializeUmsIdentity()
        {
            var logo = Resources.Load<Texture2D>("UMS/ums-logo");
            var shader = Resources.Load<Shader>("UMS/Logo");
            if (logo == null || shader == null) return;
            finishes[UmsMaterial] = new Material(shader) { mainTexture = logo };
            Finish("UMS signage white", Color.white, .12f);
        }

        private void UmsPlaque(float x, float y, float z, float width)
        {
            if (!finishes.ContainsKey(UmsMaterial)) return;
            float height = width * 500f / 1280f;
            Box("UMS identification plaque", x, y, z, width + .14f, height + .12f, .035f, "UMS signage white");
            Primitive("UMS official logo", PrimitiveType.Quad, new Vector3(x, y, z - .025f),
                new Vector3(width, height, 1), UmsMaterial, false);
        }
    }
}
