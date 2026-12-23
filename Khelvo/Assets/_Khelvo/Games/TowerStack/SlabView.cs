using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>One slab that moves by itself. The placed tower is drawn by <see cref="TowerView"/>.</summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class SlabView : MonoBehaviour
    {
        private static readonly int ColorId = Shader.PropertyToID("_BaseColor");

        private static readonly int EdgeOpacityId = Shader.PropertyToID("_EdgeOpacity");

        private Material material;
        private float fullEdgeOpacity;

        public bool IsShown => gameObject.activeSelf;

        public void Prepare(Mesh unitCube)
        {
            GetComponent<MeshFilter>().sharedMesh = unitCube;
            material = GetComponent<MeshRenderer>().material;
            fullEdgeOpacity = material.GetFloat(EdgeOpacityId);
        }

        public void Show(Vector3 center, Vector3 size, Color color)
        {
            transform.SetPositionAndRotation(center, Quaternion.identity);
            transform.localScale = size;
            material.SetColor(ColorId, color);
            gameObject.SetActive(true);
        }

        /// <summary>1 is the normal look and 0 hides the bright edges.</summary>
        public void SetEdgeOpacity(float part) => material.SetFloat(EdgeOpacityId, fullEdgeOpacity * part);

        public void Hide() => gameObject.SetActive(false);

        private void OnDestroy() => Destroy(material);
    }
}
