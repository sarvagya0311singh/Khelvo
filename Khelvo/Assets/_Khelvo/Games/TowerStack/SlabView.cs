using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>One slab that moves by itself. The placed tower is drawn by <see cref="TowerView"/>.</summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class SlabView : MonoBehaviour
    {
        private static readonly int ColorId = Shader.PropertyToID("_BaseColor");

        private Material material;

        public void Prepare(Mesh unitCube)
        {
            GetComponent<MeshFilter>().sharedMesh = unitCube;
            material = GetComponent<MeshRenderer>().material;
        }

        public void Show(Vector3 center, Vector3 size, Color color)
        {
            transform.SetPositionAndRotation(center, Quaternion.identity);
            transform.localScale = size;
            material.SetColor(ColorId, color);
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        private void OnDestroy() => Destroy(material);
    }
}
