using System.Collections.Generic;
using UnityEngine;

namespace Khelvo.Core
{
    /// <summary>The list of games. Home shows one card for each, in this order.</summary>
    [CreateAssetMenu(fileName = "GameCatalogue", menuName = "Khelvo/Game Catalogue")]
    public sealed class GameCatalogue : ScriptableObject
    {
        [SerializeField] private List<GameDefinition> games = new List<GameDefinition>();

        public IReadOnlyList<GameDefinition> Games => games;
    }
}
