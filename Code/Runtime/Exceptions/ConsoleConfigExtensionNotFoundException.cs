using System;

namespace HOxxConsole.Exceptions
{
    public class ConsoleConfigExtensionNotFoundException : ConsoleException
    {
        public readonly Type ExtensionType;
        
        public ConsoleConfigExtensionNotFoundException(Type extensionType)
        {
            ExtensionType = extensionType;
        }
    }
}