using HOxxConsole.CommandDSL.Core.AST;

namespace HOxxConsole.CommandDSL.Core.Pipeline.Parser
{
    // TODO: Implement custom syntax handler
    public interface ICustomSyntaxHandler
    { 
        bool CanHandle(CommandParserContext context);
        CommandNode Parse(CommandParserContext context);
    }
}