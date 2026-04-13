using System;
using System.Collections.Generic;
using HOxxConsole.Commands.Parsing.Tokenization;

namespace HOxxConsole.Commands.Registry
{
    public interface ICommandRegistry
    {
        void RegisterCommand(CommandData command);
        void RegisterCommandsFromType(Type type, object instance);
        
        bool ContainsCommand(string commandKey);
        
        bool TryGetCommand(string commandName, out CommandData command);
        bool TryGetCommandsWithOverload(string commandName, out IReadOnlyList<CommandData> overloads);
        bool TryGetBestCommand(TokenizedCommand command, out CommandData result);
        IReadOnlyList<CommandData> GetCommandsForLevel(CommandCallLevel level);
    }
}