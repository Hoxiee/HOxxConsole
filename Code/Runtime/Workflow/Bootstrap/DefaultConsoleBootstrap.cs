using HOxxConsole.CommandDSL;
using HOxxConsole.CommandDSL.Access;
using HOxxConsole.CommandDSL.Evaluation;
using HOxxConsole.CommandDSL.History;
using HOxxConsole.CommandDSL.Registry;
using HOxxConsole.CommandDSL.Scoring.Matcher;
using HOxxConsole.Configuration;
using HOxxConsole.Events;
using HOxxConsole.Input.Provider;
using HOxxConsole.Input.Shortcuts.Listener;
using HOxxConsole.Input.Shortcuts.Registry;
using HOxxConsole.Security.Auth;

namespace HOxxConsole.Workflow.Bootstrap
{
    internal sealed class DefaultConsoleBootstrap : IConsoleBootstrap
    {
        public IServiceRegistry ConfigureCoreServices(IConsoleConfig config, IConsoleProfile profile)
        {
            // Security
            ICommandAccessService     commandAccessService     = new LocalAccessService(config.Profiles);
            IConsoleAuthService       authService              = new ConsoleAuthService(commandAccessService);
            
            // Events
            IEventBus                 eventBus                 = new EventBus();
            
            // Input & Shortcuts
            IInputProvider            inputProvider            = new InputProvider();
            IShortcutRegistry         shortcutRegistry         = new ShortcutRegistry(profile.GetAllShortcuts());
            IShortcutListener         shortcutListener         = new ShortcutListener(inputProvider, eventBus, shortcutRegistry);
            
            // Commands
            ICommandOverloadMatcher   commandOverloadMatcher   = new CommandOverloadMatcher();
            ICommandRegistry          commandRegistry          = new CommandRegistry(commandAccessService, commandOverloadMatcher);
            ICommandHistory           commandHistory           = new CommandHistory(maxHistorySize: 50);
            ICommandEvaluator         commandEvaluator         = new CommandInterpreter(commandAccessService, commandRegistry);
            
            var core = new ConsoleCoreServices(
                authService, eventBus,
                inputProvider, shortcutRegistry, shortcutListener,
                commandAccessService, commandOverloadMatcher, commandRegistry, commandEvaluator, commandHistory);
            
            return new ServiceRegistry(core);
        }
        
        public void Configure(IConsoleHost host)
        {
        }
    }
}