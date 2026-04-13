namespace HOxxConsole.CommandDSL.Scoring.Rules
{
    public sealed class ArgumentCountRule : IScoreRule
    {
        public void Evaluate(ScoreContext context, ScoreResult result)
        {
            var expected = context.Candidate.Signature.ArgumentCount;
            var actual = context.CallNode.Arguments.Count;
            
            int value;
            string reason;
            
            if (expected == actual)
            {
                value = context.Config.ScoreExactArgCount;
                reason = "Exact match of the number of arguments";
            }
            else if (actual < expected)
            {
                value = context.Config.ScoreMissingArgs;
                reason = "Insufficient arguments";
            }
            else
            {
                value = context.Config.ScoreExtraArgs;
                reason = "Unnecessary arguments";
            }
            
            result.AddScore(value, reason);
        }
    }
}