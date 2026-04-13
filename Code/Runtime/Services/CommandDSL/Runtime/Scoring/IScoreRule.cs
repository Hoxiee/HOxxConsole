namespace HOxxConsole.CommandDSL.Scoring
{
    public interface IScoreRule
    {
        void Evaluate(ScoreContext context, ScoreResult result);
    }
}