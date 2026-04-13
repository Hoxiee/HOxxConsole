using System.Collections.Generic;
using HOxxConsole.CommandDSL.Command;

namespace HOxxConsole.CommandDSL.Scoring
{
    public sealed class ScoreResult
    {
        public CommandEntry Candidate { get; }
        public int Score { get; private set; }
        
        public IReadOnlyList<string> Messages => _log;
        
        private readonly List<string> _log;
        
        public ScoreResult(CommandEntry candidate, bool writeLog = true)
        {
            Candidate = candidate;
            _log = writeLog ? new List<string>(16) : null;
        }
        
        public void AddScore(int value, string reason)
        {
            Score += value;
            
            if (_log != null)
            {
                var op = value > 0
                    ? "+"
                    : value < 0
                        ? "-"
                        : string.Empty;
                
                _log.Add($"{op}{value.ToString()}: {reason}");
            }
        }
        
        public void AddInfo(string info)
        {
            _log?.Add(info);
        }
    }
}