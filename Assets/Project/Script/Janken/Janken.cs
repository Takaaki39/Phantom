
namespace Janken
{
    public enum ShotType
    {
        Rock,
        Paper,
        Scissors
    }

    public enum JudgeType
    {
        Win,
        Lose,
        Draw
    }

    public class Janken
    {

        public JudgeType Judgment(ShotType player, ShotType Opponent)
        {
            JudgeType judge = JudgeType.Win;
            switch (player)
            {
                case ShotType.Rock:
                    judge = JudgeRock(Opponent);
                    break;
                case ShotType.Paper:
                    judge = JudgePaper(Opponent);
                    break;
                case ShotType.Scissors:
                    judge = JudgeScissors(Opponent);
                    break;
            }
            return judge;
        }

        private JudgeType JudgeRock(ShotType Opponent)
        {
            JudgeType judge = JudgeType.Win;
            switch (Opponent)
            {
                case ShotType.Rock:
                    judge = JudgeType.Draw;
                    break;
                case ShotType.Paper:
                    judge = JudgeType.Lose;
                    break;
                case ShotType.Scissors:
                    judge = JudgeType.Win;
                    break;
            }
            return judge;
        }

        private JudgeType JudgePaper(ShotType Opponent)
        {
            JudgeType judge = JudgeType.Win;
            switch (Opponent)
            {
                case ShotType.Rock:
                    judge = JudgeType.Win;
                    break;
                case ShotType.Paper:
                    judge = JudgeType.Draw;
                    break;
                case ShotType.Scissors:
                    judge = JudgeType.Lose;
                    break;
            }
            return judge;
        }

        private JudgeType JudgeScissors(ShotType Opponent)
        {
            JudgeType judge = JudgeType.Win;
            switch (Opponent)
            {
                case ShotType.Rock:
                    judge = JudgeType.Lose;
                    break;
                case ShotType.Paper:
                    judge = JudgeType.Win;
                    break;
                case ShotType.Scissors:
                    judge = JudgeType.Draw;
                    break;
            }
            return judge;
        }

    }
}