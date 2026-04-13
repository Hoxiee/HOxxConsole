using System;
using System.Runtime.CompilerServices;
using HOxxConsole.CommandDSL;
using HOxxConsole.CommandDSL.Access;
using HOxxConsole.CommandDSL.Evaluation;
using HOxxConsole.CommandDSL.Scoring.Matcher;
using HOxxConsole.Events;
using HOxxConsole.Input.Provider;
using HOxxConsole.Input.Shortcuts.Listener;
using HOxxConsole.Input.Shortcuts.Registry;
using HOxxConsole.Security.Auth;
using JetBrains.Annotations;

namespace HOxxConsole.Workflow
{
    public readonly struct ConsoleCoreServices
    {
        internal IConsoleAuthService AuthService { get; }
        
        internal IEventBus EventBus { get; }
        
        internal IInputProvider InputProvider { get; }
        internal IShortcutRegistry ShortcutRegistry { get; }
        internal IShortcutListener ShortcutListener { get; }
        
        internal ICommandAccessService CommandAccess { get; }
        internal ICommandOverloadMatcher CommandOverloadMatcher { get; }
        internal ICommandRegistry CommandRegistry { get; }
        internal ICommandEvaluator CommandEvaluator { get; }
        internal ICommandHistory CommandHistory { get; }
        
        internal ConsoleCoreServices(
            [NotNull] IConsoleAuthService auth, 
            [NotNull] IEventBus events, 
            [NotNull] IInputProvider input, 
            [NotNull] IShortcutRegistry shortcutRegistry, 
            [NotNull] IShortcutListener shortcutListener, 
            [NotNull] ICommandAccessService commandAccess, 
            [NotNull] ICommandOverloadMatcher commandOverloadMatcher,
            [NotNull] ICommandRegistry commandRegistry, 
            [NotNull] ICommandEvaluator commandEvaluator, 
            [NotNull] ICommandHistory commandHistory)
        {
            AuthService             = GetOrThrow(auth);
            
            EventBus                = GetOrThrow(events);
            
            InputProvider           = GetOrThrow(input);
            ShortcutRegistry        = GetOrThrow(shortcutRegistry);
            ShortcutListener        = GetOrThrow(shortcutListener);
            
            CommandAccess           = GetOrThrow(commandAccess);
            CommandOverloadMatcher  = GetOrThrow(commandOverloadMatcher);
            CommandRegistry         = GetOrThrow(commandRegistry);
            CommandEvaluator        = GetOrThrow(commandEvaluator);
            CommandHistory          = GetOrThrow(commandHistory);
        }

        public void RegisterAll(IServiceRegistry registry)
        {
            registry.RegisterInstance(AuthService);
            
            registry.RegisterInstance(EventBus);
            
            registry.RegisterInstance(InputProvider);
            registry.RegisterInstance(ShortcutRegistry);
            registry.RegisterInstance(ShortcutListener);
            
            registry.RegisterInstance(CommandAccess);
            registry.RegisterInstance(CommandOverloadMatcher);
            registry.RegisterInstance(CommandRegistry);
            registry.RegisterInstance(CommandEvaluator);
            registry.RegisterInstance(CommandHistory);
        }

        [MethodImpl(256)]
        private static T GetOrThrow<T>(T v) => v ?? throw new ArgumentNullException(nameof(v));
    }
}