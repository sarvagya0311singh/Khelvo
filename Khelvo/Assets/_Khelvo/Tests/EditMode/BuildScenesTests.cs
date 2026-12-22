using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace Khelvo.Tests
{
    public sealed class BuildScenesTests
    {
        [Test]
        public void EnabledScenes_StartWithBootThenHome()
        {
            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            Assert.That(scenes.Take(2), Is.EqualTo(new[]
            {
                "Assets/_Khelvo/Scenes/Boot.unity",
                "Assets/_Khelvo/Scenes/Home.unity"
            }));
        }
    }
}
