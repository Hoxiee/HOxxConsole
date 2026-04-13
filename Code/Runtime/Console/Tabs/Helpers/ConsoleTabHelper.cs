using System.Reflection;

namespace HOxxConsole.Console
{
    public static class ConsoleTabHelper
    {
        public static string GetTabKey<T>()
        {
            var attr = typeof(T).GetCustomAttribute<ConsoleTabDataAttribute>();
            
            return attr.Key;
        }
    }
}