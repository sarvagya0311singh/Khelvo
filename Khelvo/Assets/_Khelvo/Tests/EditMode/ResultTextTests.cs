using Khelvo.App;
using Khelvo.Core;
using NUnit.Framework;

namespace Khelvo.Tests
{
    public sealed class ResultTextTests
    {
        [TestCase(0f, "0:00")]
        [TestCase(65.9f, "1:05")]
        [TestCase(3725f, "1:02:05")]
        public void Time_IsWrittenClearly(float seconds, string expected) =>
            Assert.That(ResultText.Time(seconds), Is.EqualTo(expected));

        [TestCase(GameOutcome.Lose, GameType.Solo, "Game over")]
        [TestCase(GameOutcome.Lose, GameType.VsCpu, "You lost")]
        [TestCase(GameOutcome.Win, GameType.Solo, "You won!")]
        [TestCase(GameOutcome.Draw, GameType.VsCpu, "It's a draw")]
        public void Title_MatchesTheOutcome(GameOutcome outcome, GameType type, string expected) =>
            Assert.That(ResultText.Title(outcome, type), Is.EqualTo(expected));
    }
}
