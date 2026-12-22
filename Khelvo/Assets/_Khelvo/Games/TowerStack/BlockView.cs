using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>One plain rectangle in the scene.</summary>
    public sealed class BlockView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;

        public void Show(TowerBlock block, float y, float height, Color color)
        {
            transform.SetPositionAndRotation(new Vector3((float)block.Center, y, 0f), Quaternion.identity);
            transform.localScale = new Vector3((float)block.Width, height, 1f);
            spriteRenderer.color = color;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
