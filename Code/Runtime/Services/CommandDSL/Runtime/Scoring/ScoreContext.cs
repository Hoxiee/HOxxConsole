using HOxxConsole.CommandDSL.Command;
using HOxxConsole.CommandDSL.Command.Signature;
using HOxxConsole.CommandDSL.Core.AST.Nodes;
using HOxxConsole.CommandDSL.Scoring;

namespace HOxxConsole.CommandDSL.Scoring
{
    public sealed class ScoreContext
    {
        public CommandCallNode CallNode { get; }
        public CommandEntry Candidate { get; }
        public CommandSignature Signature => Candidate.Signature;
        public ScoringConfig Config { get; }
        
        public ScoreContext(CommandCallNode callNode, CommandEntry candidate, ScoringConfig config = null)
        {
            CallNode = callNode;
            Candidate = candidate;
            Config = config ?? ScoringConfig.Default;
        }
    }
}