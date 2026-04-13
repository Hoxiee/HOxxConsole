using System;
using System.Linq;
using System.Reflection;
using HOxxConsole.Workflow.Bootstrap;

namespace HOxxConsole.Helpers
{
    internal static class ConsoleHostHelper
    {
        public static IConsoleBootstrap CreateBootstrapFromUserCode()
        {
            var userAssembly = AppDomain.CurrentDomain
                .GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == Constants.Assembly.USER);
            
            if (userAssembly == null)
                throw new InvalidOperationException($"Could not find assembly '{Constants.Assembly.USER}'");
            
            var activeBootstraps = userAssembly.GetTypes()
                .Where(t => t.IsAssignableFrom(typeof(IConsoleBootstrap)))
                .Where(t => t.GetCustomAttribute(typeof(ConsoleBootstrapAttribute)) != null)
                .ToArray();
            
            if (activeBootstraps.Length == 0)
                throw new InvalidOperationException("Could not find active ConsoleBootstrap");
            
            if (activeBootstraps.Length > 1)
                throw new InvalidOperationException("Multiple active ConsoleBootstrap found");
            
            var bootstrap = Activator.CreateInstance(activeBootstraps[0]) as IConsoleBootstrap;
            
            return bootstrap;
        }
        
        // public static IConsoleModule FindAllModules()
        // {
        //     
        // }
    }
}