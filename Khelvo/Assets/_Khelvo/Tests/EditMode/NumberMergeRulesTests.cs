using System;
using System.Linq;
using Khelvo.Core;
using Khelvo.Games.NumberMerge;
using NUnit.Framework;

namespace Khelvo.Tests
{
    public sealed class NumberMergeRulesTests
    {
        // Every line of the board holds "line", written from the edge the tiles slide towards.
        private static int[] BoardOf(MoveDirection direction, params int[] line)
        {
            var cells = new int[16];
            for (int i = 0; i < 4; i++)
            {
                for (int step = 0; step < 4; step++)
                {
                    cells[Cell(direction, i, step)] = line[step];
                }
            }

            return cells;
        }

        private static int Cell(MoveDirection direction, int line, int step) => direction switch
        {
            MoveDirection.Up => step * 4 + line,
            MoveDirection.Down => (3 - step) * 4 + line,
            MoveDirection.Left => line * 4 + step,
            _ => line * 4 + 3 - step
        };

        private static NumberMergeRules Load(int[] cells, IRandomSource random = null, int score = 0) =>
            new NumberMergeRules(random ?? new FixedRandom(), new NumberMergeState { cells = cells, score = score });

        private static int[] Cells(NumberMergeRules rules) =>
            Enumerable.Range(0, 16).Select(rules.GetValue).ToArray();

        private static void AssertSlide(MoveDirection direction, int[] before, int[] after, int scorePerLine)
        {
            NumberMergeRules rules = Load(BoardOf(direction, before));
            MoveResult result = rules.Move(direction);
            int[] actual = Cells(rules);
            Assert.That(result.Moved, Is.True);
            Assert.That(result.NewTileCell, Is.GreaterThanOrEqualTo(0));
            actual[result.NewTileCell] = 0;
            Assert.That(actual, Is.EqualTo(BoardOf(direction, after)));
            Assert.That(rules.Score, Is.EqualTo(scorePerLine * 4));
        }

        [Test]
        public void NewGame_HasTwoTiles()
        {
            var rules = new NumberMergeRules(new FixedRandom());
            Assert.That(Cells(rules).Count(value => value == 2), Is.EqualTo(2));
            Assert.That(Cells(rules).Count(value => value == 0), Is.EqualTo(14));
            Assert.That(rules.Score, Is.Zero);
        }

        [Test]
        public void Slide_MovesTilesAllTheWay([Values] MoveDirection direction) =>
            AssertSlide(direction, new[] { 0, 2, 0, 4 }, new[] { 2, 4, 0, 0 }, 0);

        [Test]
        public void EqualTiles_MergeAcrossAGap([Values] MoveDirection direction) =>
            AssertSlide(direction, new[] { 0, 8, 0, 8 }, new[] { 16, 0, 0, 0 }, 16);

        [Test]
        public void ThreeEqualTiles_PairNearestEdgeMergesFirst([Values] MoveDirection direction) =>
            AssertSlide(direction, new[] { 2, 2, 2, 0 }, new[] { 4, 2, 0, 0 }, 4);

        [Test]
        public void FourEqualTiles_BecomeTwoPairs([Values] MoveDirection direction) =>
            AssertSlide(direction, new[] { 2, 2, 2, 2 }, new[] { 4, 4, 0, 0 }, 8);

        [Test]
        public void MergedTile_DoesNotMergeAgain([Values] MoveDirection direction) =>
            AssertSlide(direction, new[] { 4, 2, 2, 0 }, new[] { 4, 4, 0, 0 }, 4);

        [Test]
        public void MergedTile_DoesNotMergeWithNextTile([Values] MoveDirection direction) =>
            AssertSlide(direction, new[] { 2, 2, 4, 0 }, new[] { 4, 4, 0, 0 }, 4);

        [Test]
        public void DifferentTiles_BlockAMerge([Values] MoveDirection direction) =>
            AssertSlide(direction, new[] { 0, 2, 4, 2 }, new[] { 2, 4, 2, 0 }, 0);

        [Test]
        public void NothingMoved_AddsNoTileAndNoScore([Values] MoveDirection direction)
        {
            int[] cells = BoardOf(direction, 2, 4, 0, 0);
            var random = new FixedRandom();
            NumberMergeRules rules = Load(cells, random, 12);
            MoveResult result = rules.Move(direction);

            Assert.That(result.Moved, Is.False);
            Assert.That(Cells(rules), Is.EqualTo(cells));
            Assert.That(rules.Score, Is.EqualTo(12));
            Assert.That(random.Calls, Is.Zero);
        }

        [Test]
        public void Move_AddsExactlyOneTileInTheChosenEmptyCell()
        {
            var cells = new int[16];
            cells[3] = 2;
            cells[7] = 4;
            // After moving left, cells 0 and 4 are full. The empty cells are 1, 2, 3, 5..., so number 3 is cell 5.
            NumberMergeRules rules = Load(cells, new FixedRandom(3, 5));
            MoveResult result = rules.Move(MoveDirection.Left);

            Assert.That(result.NewTileCell, Is.EqualTo(5));
            Assert.That(rules.GetValue(5), Is.EqualTo(2));
            Assert.That(Cells(rules).Count(value => value > 0), Is.EqualTo(3));
        }

        [Test]
        public void NewTile_IsFourForOneRollInTen()
        {
            int fours = 0;
            for (int roll = 0; roll < 10; roll++)
            {
                NumberMergeRules rules = Load(BoardOf(MoveDirection.Left, 0, 2, 0, 0), new FixedRandom(0, roll));
                MoveResult result = rules.Move(MoveDirection.Left);
                int value = rules.GetValue(result.NewTileCell);
                Assert.That(value, Is.EqualTo(2).Or.EqualTo(4));
                fours += value == 4 ? 1 : 0;
            }

            Assert.That(fours, Is.EqualTo(1));
        }

        [Test]
        public void Score_AddsUpOverMoves()
        {
            NumberMergeRules rules = Load(BoardOf(MoveDirection.Left, 2, 2, 8, 8), score: 100);
            Assert.That(rules.Move(MoveDirection.Left).ScoreGained, Is.EqualTo(80));
            Assert.That(rules.Score, Is.EqualTo(180));
        }

        [Test]
        public void Reaching2048_ShowsWinOnce()
        {
            var cells = new int[16];
            cells[0] = cells[1] = 1024;
            NumberMergeRules rules = Load(cells);
            Assert.That(rules.ShouldShowWin, Is.False);

            rules.Move(MoveDirection.Left);
            Assert.That(rules.HasWon, Is.True);
            Assert.That(rules.ShouldShowWin, Is.True);

            rules.AnswerWin();
            rules.Move(MoveDirection.Right);
            Assert.That(rules.HasWon, Is.True);
            Assert.That(rules.ShouldShowWin, Is.False);

            var reloaded = new NumberMergeRules(new FixedRandom(), rules.ToState(0f));
            Assert.That(reloaded.ShouldShowWin, Is.False);
        }

        [Test]
        public void GameOver_WhenFullWithNoMerge()
        {
            NumberMergeRules rules = Load(new[] { 2, 4, 2, 4, 4, 2, 4, 2, 2, 4, 2, 4, 4, 2, 4, 2 });
            Assert.That(rules.IsGameOver, Is.True);
            foreach (MoveDirection direction in Enum.GetValues(typeof(MoveDirection)))
            {
                Assert.That(rules.Move(direction).Moved, Is.False);
            }
        }

        [TestCase(new[] { 2, 4, 2, 4, 4, 2, 4, 2, 2, 4, 2, 4, 4, 2, 4, 4 }, TestName = "NotOver_MergeBelowOrBeside")]
        [TestCase(new[] { 2, 4, 2, 4, 4, 2, 4, 2, 2, 4, 2, 4, 4, 2, 4, 0 }, TestName = "NotOver_EmptyCell")]
        [TestCase(new[] { 2, 4, 2, 4, 2, 8, 4, 2, 4, 2, 8, 4, 8, 4, 2, 8 }, TestName = "NotOver_MergeInAColumn")]
        public void NotGameOver(int[] cells) => Assert.That(Load(cells).IsGameOver, Is.False);

        [Test]
        public void RowEnd_DoesNotMatchNextRowStart()
        {
            // Cell 3 and cell 4 are both 16, but they are not neighbours.
            NumberMergeRules rules = Load(new[] { 2, 4, 2, 16, 16, 2, 4, 2, 2, 4, 2, 4, 4, 2, 4, 2 });
            Assert.That(rules.IsGameOver, Is.True);
        }

        [Test]
        public void RandomGames_KeepTheBoardCorrect()
        {
            for (int seed = 0; seed < 100; seed++)
            {
                var picker = new Random(seed);
                var rules = new NumberMergeRules(new SystemRandomSource());
                for (int turn = 0; turn < 5000 && !rules.IsGameOver; turn++)
                {
                    int sum = Cells(rules).Sum();
                    MoveResult result = rules.Move((MoveDirection)picker.Next(4));
                    int added = result.Moved ? rules.GetValue(result.NewTileCell) : 0;
                    Assert.That(Cells(rules).Sum(), Is.EqualTo(sum + added));
                    Assert.That(NumberMergeRules.IsValid(rules.ToState(0f)), Is.True);
                }

                Assert.That(rules.IsGameOver, Is.True);
            }
        }

        [Test]
        public void State_RoundTrips()
        {
            NumberMergeRules rules = Load(BoardOf(MoveDirection.Up, 2, 4, 8, 0), score: 40);
            NumberMergeState state = rules.ToState(12.5f);
            var reloaded = new NumberMergeRules(new FixedRandom(), state);
            Assert.That(Cells(reloaded), Is.EqualTo(Cells(rules)));
            Assert.That(reloaded.Score, Is.EqualTo(40));
            Assert.That(state.playSeconds, Is.EqualTo(12.5f));
        }

        [Test]
        public void InvalidStates_AreRejected()
        {
            NumberMergeState Bad(Action<NumberMergeState> change)
            {
                var state = new NumberMergeState { cells = BoardOf(MoveDirection.Left, 2, 4, 0, 0) };
                Assert.That(NumberMergeRules.IsValid(state), Is.True);
                change(state);
                return state;
            }

            Assert.That(NumberMergeRules.IsValid(null), Is.False);
            Assert.That(NumberMergeRules.IsValid(Bad(s => s.cells = null)), Is.False);
            Assert.That(NumberMergeRules.IsValid(Bad(s => s.cells = new int[3])), Is.False);
            Assert.That(NumberMergeRules.IsValid(Bad(s => s.cells = new int[16])), Is.False);
            Assert.That(NumberMergeRules.IsValid(Bad(s => s.cells[0] = 3)), Is.False);
            Assert.That(NumberMergeRules.IsValid(Bad(s => s.cells[0] = 1)), Is.False);
            Assert.That(NumberMergeRules.IsValid(Bad(s => s.cells[0] = -2)), Is.False);
            Assert.That(NumberMergeRules.IsValid(Bad(s => s.cells[0] = int.MinValue)), Is.False);
            Assert.That(NumberMergeRules.IsValid(Bad(s => s.score = -1)), Is.False);
            Assert.That(NumberMergeRules.IsValid(Bad(s => s.playSeconds = float.NaN)), Is.False);
        }
    }
}
