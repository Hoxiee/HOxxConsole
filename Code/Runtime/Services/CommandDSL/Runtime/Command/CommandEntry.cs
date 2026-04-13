using System;
using System.Threading.Tasks;
using HOxxConsole.CommandDSL.Access;
using HOxxConsole.CommandDSL.Command.Handler;
using HOxxConsole.CommandDSL.Command.Signature;

namespace HOxxConsole.CommandDSL.Command
{
    public sealed class CommandEntry
    {
        public string Name { get; }
        public string Description { get; }
        public CommandAccessLevel Access { get; }
        public object Source { get; }
        public HideMode Hide { get; }
        
        public CommandSignature Signature { get; }
        
        private ICommandHandler Handler { get; }
        
        public string Key { get; }
        
        private CommandEntry(string name, string description, CommandAccessLevel access, HideMode hide = default)
        {
            Name = name;
            Description = description;
            Access = access;
            Hide = hide;
            
            Key = $"{Name}:{Signature.OverloadKey}";
        }
        
        public CommandEntry(string name, string description, CommandAccessLevel level, 
            ICommandHandler handler, CommandArgumentSignature[] arguments, object source = null, HideMode hide = default) 
            : this(name, description, level, hide)
        {
            Handler = handler;
            Signature = new CommandSignature(arguments);
            Source = source;
        }
        
        public CommandEntry(string name, string description, CommandAccessLevel level, 
            ICommandHandler handler, CommandSignature signature, object source = null, HideMode hide = default) 
            : this(name, description, level, hide)
        {
            Handler = handler;
            Signature = signature;
            Source = source;
        }
        
        public override string ToString() => Key;

        public async ValueTask<object> InvokeProtectedAsync(ICommandAccessService accessService, params object[] args)
        {
            if (accessService.HasAccess(Access))
                throw new UnauthorizedAccessException($"Access denied for {Name}");
            
            return await Handler.InvokeAsync(args);
        }
    }
}