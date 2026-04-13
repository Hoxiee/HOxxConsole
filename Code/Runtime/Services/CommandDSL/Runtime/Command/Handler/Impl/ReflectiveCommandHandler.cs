using System;
using System.Reflection;
using System.Threading.Tasks;

namespace HOxxConsole.CommandDSL.Command.Handler
{
    public sealed class ReflectiveCommandHandler : ICommandHandler
    {
        private readonly object _target;
        private readonly MethodInfo _method;
        private readonly ParameterInfo[] _parameters;
        
        public ReflectiveCommandHandler(object target, MethodInfo method)
        {
            _target = target;
            _method = method ?? throw new ArgumentNullException(nameof(method));
            _parameters = method.GetParameters();
        }
        
        public ValueTask<object> InvokeAsync(params object[] args)
        {
            throw new NotImplementedException();

            // args ??= Array.Empty<object>();
            //
            // if (args.Length != _parameters.Length)
            //     throw new ArgumentException($"Expected {_parameters.Length} args, got {args.Length}");
            //
            // var convertedArgs = new object[args.Length];
            //
        }
    }
}