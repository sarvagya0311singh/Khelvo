using System.Collections.Generic;
using System.IO;
using System.Linq;
using Khelvo.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Khelvo.Tests
{
    /// <summary>Catches a new game that was not set up completely.</summary>
    public sealed class GameCatalogueTests
    {
        private static IReadOnlyList<GameDefinition> Games =>
            AssetDatabase.LoadAssetAtPath<GameCatalogue>("Assets/_Khelvo/Settings/GameCatalogue.asset").Games;

        [Test]
        public void EveryGame_IsFilledIn()
        {
            Assert.That(Games, Is.Not.Empty);
            foreach (GameDefinition game in Games)
            {
                Assert.That(game, Is.Not.Null, "The catalogue has an empty row.");
                Assert.That(game.Id, Does.Match("^[a-z0-9-]+$"), game.name);
                Assert.That(game.DisplayName, Is.Not.Empty, game.name);
                Assert.That(game.Logo, Is.Not.Null, game.name);
                Assert.That(game.CardReader, Is.Not.Null, game.name);
                Assert.That(game.AccentColor, Is.Not.EqualTo(Color.white), game.name);
            }

            Assert.That(Games.Select(game => game.Id), Is.Unique);
            Assert.That(Games.Select(game => game.SceneName), Is.Unique);
        }

        [Test]
        public void EveryGameScene_IsInTheBuildAndHasOneMiniGame()
        {
            foreach (GameDefinition game in Games)
            {
                string path = EditorBuildSettings.scenes
                    .Where(scene => scene.enabled)
                    .Select(scene => scene.path)
                    .SingleOrDefault(scenePath => Path.GetFileNameWithoutExtension(scenePath) == game.SceneName);
                Assert.That(path, Is.Not.Null, $"Add the scene '{game.SceneName}' to the build's scene list.");

                Scene opened = EditorSceneManager.OpenPreviewScene(path);
                try
                {
                    int count = opened.GetRootGameObjects()
                        .Sum(root => root.GetComponentsInChildren<MiniGame>(true).Length);
                    Assert.That(count, Is.EqualTo(1), path);
                }
                finally
                {
                    EditorSceneManager.ClosePreviewScene(opened);
                }
            }
        }
    }
}
