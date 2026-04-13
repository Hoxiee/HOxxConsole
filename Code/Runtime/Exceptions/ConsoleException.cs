using System;

namespace HOxxConsole.Exceptions
{
    public class ConsoleException : Exception
    {
        public ConsoleException()
        {
        }
        
        public ConsoleException(string message) : base(message)
        {
        }
    }
}