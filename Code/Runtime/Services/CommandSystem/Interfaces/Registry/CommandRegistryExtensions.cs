using System;
using System.Linq;
using System.Reflection;

namespace HOxxConsole.Commands.Registry
{
    public static class CommandRegistryExtensions
    {
        /// <summary>
        /// Registers all commands from an assembly that have ConsoleCommandAttribute
        /// </summary>
        /// <param name="registry">The command registry to register commands to</param>
        /// <param name="assembly">The assembly to scan for commands</param>
        public static void RegisterCommandsFromAssembly(this ICommandRegistry registry, Assembly assembly)
        {
            var types = assembly.GetTypes()
                .Where(t => t.GetCustomAttributes<ConsoleCommandAttribute>().Any() || 
                            t.GetMethods().Any(m => m.GetCustomAttributes<ConsoleCommandAttribute>().Any()));
            
            foreach (var type in types)
            {
                var typeAttributes = type.GetCustomAttributes<ConsoleCommandAttribute>();
                if (typeAttributes.Any())
                {
                    var instance = Activator.CreateInstance(type);
                    registry.RegisterCommandsFromType(type, instance);
                }
                else
                {
                    registry.RegisterCommandsFromType(type, null);
                }
            }
        }
        
        /// <summary>
        /// Registers all commands from all assemblies that have ConsoleCommandAttribute
        /// </summary>
        /// <param name="registry">The command registry to register commands to</param>
        public static void RegisterCommandsFromAllAssemblies(this ICommandRegistry registry)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                RegisterCommandsFromAssembly(registry, assembly);
            }
        }
    }
}