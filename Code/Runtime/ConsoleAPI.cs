using System.Threading.Tasks;
using HOxxConsole.CommandDSL.Core.Pipeline.Lexer;
using HOxxConsole.CommandDSL.Core.Pipeline.Parser;
using HOxxConsole.CommandDSL.Evaluation;
using HOxxConsole.Console;
using HOxxConsole.Exceptions;
using HOxxConsole.Workflow;
using JetBrains.Annotations;

namespace HOxxConsole
{
    public static partial class ConsoleAPI
    {
        public static bool Initialized => _host is { Initialized: true };
        
        internal static IConsoleHost Host => Initialized
            ? _host
            : throw new ConsoleNotInitializedException();
        
        public static ConsoleTabContainer Tabs { get; private set; }
        
        public static async ValueTask<object> Execute(string command)
        {
            var tokens = CommandLexer.Tokenize(command);
            var ast = CommandParser.Parse(tokens, command);
            var context = new ExecutionContext();
            
            return await Host.Services.Core.CommandEvaluator.Execute(ast, context);
        }
    }
    
    [PublicAPI]
    public sealed partial class ConsoleTabContainer
    {
        private readonly ConsoleWindow _console;
    
        internal ConsoleTabContainer(ConsoleWindow console)
        {
            _console = console;
        }
    }
}