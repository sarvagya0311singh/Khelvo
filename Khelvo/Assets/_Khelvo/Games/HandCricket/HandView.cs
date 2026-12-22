using TMPro;
using UnityEngine;

namespace Khelvo.Games.HandCricket
{
    /// <summary>A placeholder hand made of simple shapes. A closed fist means "not shown yet".</summary>
    public sealed class HandView : MonoBehaviour
    {
        [SerializeField] private GameObject[] fingers;
        [SerializeField] private GameObject thumb;
        [SerializeField] private TMP_Text numberText;

        /// <summary>1 to 4 are fingers, 5 is the whole hand, and 6 is only the thumb.</summary>
        public void Show(int number)
        {
            bool isSix = number == HandCricketMatch.HighestPick;
            for (int i = 0; i < fingers.Length; i++)
            {
                fingers[i].SetActive(!isSix && i < number);
            }

            thumb.SetActive(number > fingers.Length);
            numberText.text = number.ToString();
        }

        public void Hide()
        {
            foreach (GameObject finger in fingers)
            {
                finger.SetActive(false);
            }

            thumb.SetActive(false);
            numberText.text = "?";
        }
    }
}
