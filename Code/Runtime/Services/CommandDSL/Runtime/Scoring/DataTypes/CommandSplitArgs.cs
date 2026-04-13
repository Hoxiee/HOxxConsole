using System.Collections.Generic;
using HOxxConsole.CommandDSL.Core.AST;

namespace HOxxConsole.CommandDSL.Scoring
{
    public readonly struct CommandSplitArgs
    {
        public readonly IReadOnlyList<CommandNode> Positional;
        public readonly IReadOnlyDictionary<string, CommandNode> Named;
        
        public CommandSplitArgs(IReadOnlyList<CommandNode> positional, IReadOnlyDictionary<string, CommandNode> named)
        {
            Positional = positional;
            Named = named;
        }
    }
}