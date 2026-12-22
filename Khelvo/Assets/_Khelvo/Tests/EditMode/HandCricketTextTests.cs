using Khelvo.Games.HandCricket;
using NUnit.Framework;

namespace Khelvo.Tests
{
    public sealed class HandCricketTextTests
    {
        [TestCase(0, "0.0")]
        [TestCase(8, "1.2")]
        [TestCase(30, "5.0")]
        public void Overs_AreOversAndBalls(int balls, string expected) =>
            Assert.That(HandCricketText.Overs(balls), Is.EqualTo(expected));

        [Test]
        public void Situation_ShowsWhatAChaseNeeds()
        {
            var match = new HandCricketMatch(MatchFormat.Quick, Side.Cpu);
            Assert.That(HandCricketText.Situation(match), Is.EqualTo("First innings  |  12 balls left"));
            match.Play(1, 5);
            match.Play(2, 2);
            Assert.That(HandCricketText.Situation(match), Is.EqualTo("Target 6  |  Need 6 from 12 balls"));
            match.Play(5, 1);
            Assert.That(HandCricketText.Situation(match), Is.EqualTo("Target 6  |  Need 1 from 11 balls"));
        }

        [Test]
        public void Result_ShowsBothScoresAndTheMargin()
        {
            var match = new HandCricketMatch(MatchFormat.Quick, Side.Cpu);
            match.Play(1, 5);
            match.Play(2, 2);
            match.Play(6, 1);
            Assert.That(HandCricketText.Result(match),
                Is.EqualTo("You 6/0 (0.1 overs)\nCPU 5/1 (0.2 overs)\n\nYou won by 1 wicket"));
        }
    }
}
