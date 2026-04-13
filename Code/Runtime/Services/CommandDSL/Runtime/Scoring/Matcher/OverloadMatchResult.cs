using System.Collections.Generic;
using HOxxConsole.CommandDSL.Command;

namespace HOxxConsole.CommandDSL.Scoring.Matcher
{
    public readonly struct OverloadMatchResult
    {
        public readonly ScoreResult BestScore;
        public readonly List<ScoreResult> All;
        
        public CommandEntry BestCandidate => BestScore.Candidate;
        
        public OverloadMatchResult(ScoreResult bestScore, List<ScoreResult> all)
        {
            BestScore = bestScore;
            All = all;
        }
        
        public bool IsValid() => BestScore != null;
    }
}