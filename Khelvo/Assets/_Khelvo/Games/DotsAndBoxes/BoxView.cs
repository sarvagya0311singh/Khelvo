using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>A claimed box: a coloured square with the owner's symbol.</summary>
    public sealed class BoxView : MonoBehaviour
    {
        private const float BackgroundStrength = 0.35f;

        [SerializeField] private Image background;
        [SerializeField] private Image symbol;

        public void Show(SideStyle style, Side? owner)
        {
            gameObject.SetActive(owner.HasValue);
            if (!owner.HasValue)
            {
                return;
            }

            Color color = style.ColorOf(owner.Value);
            symbol.sprite = style.SymbolOf(owner.Value);
            symbol.color = color;
            color.a = BackgroundStrength;
            background.color = color;
        }
    }
}
