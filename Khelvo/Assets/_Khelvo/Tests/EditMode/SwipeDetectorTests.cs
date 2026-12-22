using Khelvo.Games.NumberMerge;
using NUnit.Framework;

namespace Khelvo.Tests
{
    public sealed class SwipeDetectorTests
    {
        [TestCase(60, 10, MoveDirection.Right)]
        [TestCase(-60, 10, MoveDirection.Left)]
        [TestCase(10, 60, MoveDirection.Up)]
        [TestCase(10, -60, MoveDirection.Down)]
        public void LongMove_GivesOneSwipe(float x, float y, MoveDirection expected)
        {
            var detector = new SwipeDetector();
            detector.Press(0, 0, 0);
            Assert.That(detector.TryMove(0, x, y, 50, out MoveDirection direction), Is.True);
            Assert.That(direction, Is.EqualTo(expected));
            Assert.That(detector.TryMove(0, x * 3, y * 3, 50, out _), Is.False);
        }

        [Test]
        public void ShortMove_IsNotASwipe()
        {
            var detector = new SwipeDetector();
            detector.Press(0, 0, 0);
            Assert.That(detector.TryMove(0, 20, 5, 50, out _), Is.False);
        }

        [Test]
        public void TwoFingers_AreFollowedSeparately()
        {
            var detector = new SwipeDetector();
            detector.Press(0, 0, 0);
            detector.Press(1, 500, 0);
            Assert.That(detector.TryMove(1, 400, 0, 50, out MoveDirection second), Is.True);
            Assert.That(detector.TryMove(0, 0, 80, 50, out MoveDirection first), Is.True);
            Assert.That(second, Is.EqualTo(MoveDirection.Left));
            Assert.That(first, Is.EqualTo(MoveDirection.Up));
        }
    }
}
