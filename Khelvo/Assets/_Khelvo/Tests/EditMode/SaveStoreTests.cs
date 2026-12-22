using System;
using System.IO;
using System.Text.RegularExpressions;
using Khelvo.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Khelvo.Tests
{
    public sealed class SaveStoreTests
    {
        private string folder;
        private SaveStore store;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "KhelvoTests-" + Guid.NewGuid().ToString("N"));
            store = new SaveStore(folder);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, true);
            }
        }

        [Test]
        public void NoSave_LoadsNothing()
        {
            Assert.That(store.TryLoad("a", 1, out Sample data), Is.False);
            Assert.That(data, Is.Null);
            store.Delete("a");
        }

        [Test]
        public void Save_RoundTrips()
        {
            Assert.That(store.Write("a", 1, new Sample { number = 7 }), Is.True);
            Assert.That(store.TryLoad("a", 1, out Sample data), Is.True);
            Assert.That(data.number, Is.EqualTo(7));
        }

        [TestCase("")]
        [TestCase("not json")]
        [TestCase("{\"version\":1,\"data\":")]
        [TestCase("{}")]
        [TestCase("[]")]
        [TestCase("{\"version\":1,\"data\":\"broken\"}")]
        [TestCase("{\"version\":99,\"data\":\"{}\"}")]
        public void DamagedSave_IsSetAsideWithoutCrashing(string contents)
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(store.PathFor("a"), contents);
            LogAssert.Expect(LogType.Warning, new Regex("Ignored damaged save"));

            Assert.That(store.TryLoad("a", 1, out Sample _), Is.False);
            Assert.That(File.Exists(store.PathFor("a")), Is.False);
            Assert.That(File.Exists(store.PathFor("a") + ".damaged"), Is.True);

            Assert.That(store.Write("a", 1, new Sample { number = 3 }), Is.True);
            Assert.That(store.TryLoad("a", 1, out Sample data), Is.True);
            Assert.That(data.number, Is.EqualTo(3));
        }

        [Test]
        public void DamagedSave_FallsBackToThePreviousCopy()
        {
            store.Write("a", 1, new Sample { number = 1 });
            store.Write("a", 1, new Sample { number = 2 });
            File.WriteAllText(store.PathFor("a"), "{\"version\":1,");
            LogAssert.Expect(LogType.Warning, new Regex("Ignored damaged save"));

            Assert.That(store.TryLoad("a", 1, out Sample data), Is.True);
            Assert.That(data.number, Is.EqualTo(1));
        }

        [Test]
        public void MissingMainFile_LoadsTheBackup()
        {
            store.Write("a", 1, new Sample { number = 1 });
            store.Write("a", 1, new Sample { number = 2 });
            File.Delete(store.PathFor("a"));
            Assert.That(store.TryLoad("a", 1, out Sample data), Is.True);
            Assert.That(data.number, Is.EqualTo(1));
        }

        [Test]
        public void OldSave_IsUpgradedOneVersionAtATime()
        {
            store.Write("a", 1, new Sample { number = 5 });
            string Upgrade(int from, string json)
            {
                Sample sample = JsonUtility.FromJson<Sample>(json);
                sample.number = sample.number * 10 + from;
                return JsonUtility.ToJson(sample);
            }

            Assert.That(store.TryLoad("a", 3, out Sample data, null, Upgrade), Is.True);
            Assert.That(data.number, Is.EqualTo(512));
        }

        [Test]
        public void Delete_RemovesTheBackupToo()
        {
            store.Write("a", 1, new Sample());
            store.Write("a", 1, new Sample());
            store.Delete("a");
            Assert.That(store.TryLoad("a", 1, out Sample _), Is.False);
        }

        [Serializable]
        private sealed class Sample
        {
            public int number;
        }
    }
}
