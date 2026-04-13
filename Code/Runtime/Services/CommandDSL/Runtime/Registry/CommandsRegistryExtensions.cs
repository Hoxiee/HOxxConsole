using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using HOxxConsole.CommandDSL.Command;
using HOxxConsole.CommandDSL.Command.Handler;
using HOxxConsole.CommandDSL.Command.Signature;

namespace HOxxConsole.CommandDSL
{
    public static class CommandsRegistryExtensions
    {
        private const BindingFlags BINDING_FLAGS = BindingFlags.Public | BindingFlags.NonPublic |
                                                   BindingFlags.Instance | BindingFlags.Static;
        
        public static void RegisterCommandsFromType(this ICommandRegistry registry, 
            [NotNull] Type type, 
            object instance = null)
        {
            var methods = type.GetMethods(BINDING_FLAGS);
            
            foreach (var method in methods)
            {
                var meta = type.GetCustomAttribute<CommandMetaAttribute>();
                
                if (meta == null)
                    continue;
                
                var handler = new ReflectiveCommandHandler(instance, method);
                var signature = new CommandSignature(method);
                
                var entry = new CommandEntry(
                    name: meta.Name ?? method.Name,
                    description: meta.Desc,
                    level: meta.Access,
                    handler: handler,
                    signature: signature,
                    source: method.IsStatic ? null : instance,
                    hide: meta.Hide);
                
                registry.RegisterCommand(entry);
                
                // var aliases = type.GetCustomAttributes<CommandAliasAttribute>();
                //
                // foreach (var alias in aliases)
                // {
                //    // TODO: Add alias support
                // }
            }
        }

        public static void RegisterCommandsFromInstance(this ICommandRegistry registry, [NotNull] object instance)
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));
            
            registry.RegisterCommandsFromType(instance.GetType(), instance);
        }
        
        public static void RegisterCommandsFromAssembly(this ICommandRegistry registry, [NotNull] Assembly assembly)
        {
            if (assembly == null)
                throw new ArgumentNullException(nameof(assembly));
            
            var types = assembly
                .GetTypes()
                .Where(t => 
                    t.GetCustomAttribute<CommandMetaAttribute>() != null ||
                    t.GetMethods(BINDING_FLAGS).Any(m => m.GetCustomAttribute<CommandMetaAttribute>() != null))
                .ToArray();
            
            foreach (var type in types)
            {
                if (type.IsClass && !type.IsAbstract && type.IsAssignableFrom(typeof(ICommand)))
                {
                    // TODO: Add DI arguments ctor resolving
                    
                    var command = Activator.CreateInstance(type) as ICommand;
                    registry.RegisterCommand(command);
                }
                else
                {
                    registry.RegisterCommandsFromType(type);
                }
            }
        }
        
        public static void RegisterCommandsFromAppDomain(this ICommandRegistry registry, [NotNull] AppDomain domain)
        {
            var assemblies = domain.GetAssemblies();
            
            foreach (var assembly in assemblies)
            {
                RegisterCommandsFromAssembly(registry, assembly);
            }
        }
        
        public static bool UnregisterCommand(this ICommandRegistry registry, CommandEntry command)
        {
            return registry.UnregisterCommand(command.Key);
        }
    }
}