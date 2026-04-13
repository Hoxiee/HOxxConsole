using System;
using System.Collections.Generic;
using HOxxConsole.CommandDSL.Command;
using HOxxConsole.CommandDSL.Core.AST.Nodes;

namespace HOxxConsole.CommandDSL
{
    public interface ICommandRegistry : IDisposable
    {
        new void Dispose();
        
        void RegisterCommand(ICommand command);
        void RegisterCommand(CommandEntry command);
        
        bool UnregisterCommand(string key);
        bool UnregisterCommandFromSource(object source);
        
        bool ContainsCommandByKey(string key);
        bool ContainsCommandByName(string name);
        
        bool TryGetCommand(string key, out CommandEntry command);
        bool TryGetCommandOverloadsByName(string name, out IReadOnlyList<CommandEntry> commands);
        bool TryResolveOverload(CommandCallNode call, out CommandEntry command);
        
        IReadOnlyList<string> GetAllAvailableCommandNames();
        IReadOnlyList<CommandEntry> GetAllAvailableCommands();
    }
}