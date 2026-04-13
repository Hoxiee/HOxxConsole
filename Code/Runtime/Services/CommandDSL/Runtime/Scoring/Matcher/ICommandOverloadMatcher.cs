using System.Collections.Generic;
using HOxxConsole.CommandDSL.Command;
using HOxxConsole.CommandDSL.Core.AST.Nodes;

namespace HOxxConsole.CommandDSL.Scoring.Matcher
{
    public interface ICommandOverloadMatcher
    {
        OverloadMatchResult Evaluate(IEnumerable<CommandEntry> candidates, CommandCallNode call);
    }
}