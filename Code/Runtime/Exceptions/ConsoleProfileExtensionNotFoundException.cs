using System;

namespace HOxxConsole.Exceptions
{
    public class ConsoleProfileExtensionNotFoundException : ConsoleException
    {
        public readonly Type ExtensionType;
        
        public ConsoleProfileExtensionNotFoundException(Type extensionType)
        {
            ExtensionType = extensionType;
        }
    }
}