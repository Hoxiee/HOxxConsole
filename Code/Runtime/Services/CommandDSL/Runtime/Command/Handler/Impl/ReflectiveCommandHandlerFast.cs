using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using HOxxConsole.CommandDSL.Helpers;

namespace HOxxConsole.CommandDSL.Command.Handler
{
    public class ReflectiveCommandHandlerFast : ICommandHandler
    {
        private delegate ValueTask<object> CommandExecutor(object target, object[] args);
        
        private readonly object _target;
        private readonly MethodInfo _method;
        private readonly CommandExecutor _executor;
        
        private readonly ParameterInfo[] _parameters;
        private readonly Func<object, object>[] _converters;

        public ReflectiveCommandHandlerFast(MethodInfo method) : this(null, method)
        {
        }

        public ReflectiveCommandHandlerFast(object target, MethodInfo method)
        {
            _target = target;
            _method = method ?? throw new ArgumentNullException(nameof(method));
            
            _parameters = method.GetParameters();
            _converters = BuildConverters(_parameters);
            
            _executor = BuildExpressionExecutor(this, method) ?? 
                        BuildReflectionExecutor(this, method);
        }

        public ValueTask<object> InvokeAsync(params object[] args)
        {
            if (args.Length != _parameters.Length)
                throw new ArgumentException($"Expected {_parameters.Length} args, got {args.Length}");
            
            var callArgs = new object[args.Length];
            for (var i = 0; i < args.Length; i++)
            {
                callArgs[i] = _converters[i].Invoke(args);
            }

            return _executor.Invoke(_method.IsStatic ? null : _target, callArgs);
        }
        
        public virtual ValueTask<object> WrapResult(object result, Type returnType)
        {
            if (result == null)
                return new ValueTask<object>(null);
            
            if (result is Task task)
                return CommandHandlerHelper.AwaitTask(task, returnType);
            
            if (result is ValueTask valueTask)
                return CommandHandlerHelper.AwaitValueTask(valueTask, returnType);
            
            return new ValueTask<object>(result);
        }

        #region Build Executors

        private static CommandExecutor BuildExpressionExecutor(ReflectiveCommandHandlerFast handler, MethodInfo method)
        {
#if ENABLE_IL2CPP || UNITY_WEBGL
            return null;
#else
            try
            {
                var targetParam = Expression.Parameter(typeof(object), "target");
                var argsParam = Expression.Parameter(typeof(object[]), "args");
                var parameters = method.GetParameters();
                var callArgs = new Expression[parameters.Length];
                
                for (var i = 0; i < parameters.Length; i++)
                {
                    var index = Expression.Constant(i);
                    var argAccess = Expression.ArrayIndex(argsParam, index);
                    
                    callArgs[i] = Expression.Convert(argAccess, parameters[i].ParameterType);
                }
                
                var instance = method.IsStatic
                    ? null
                    : Expression.Convert(targetParam, method.DeclaringType!);
                
                var call = Expression.Call(instance, method, callArgs);
                var body = BuildBodyForReturnType(handler, call, method.ReturnType);
                
                var lambda = Expression.Lambda<CommandExecutor>(body, targetParam, argsParam);
                
                return lambda.Compile();
            }
            catch
            {
                return null;
            }
#endif
        }

        private static CommandExecutor BuildReflectionExecutor(ReflectiveCommandHandlerFast handler, MethodInfo method)
        {
            return (target, args) =>
            {
                var result = method.Invoke(target, args);
                
                return handler.WrapResult(result, method.ReturnType);
            };
        }

        #endregion

        #region Build Helpers
        
        private static Expression BuildBodyForReturnType(ReflectiveCommandHandlerFast handler, Expression call, Type returnType)
        {
            if (typeof(Task).IsAssignableFrom(returnType) || typeof(ValueTask).IsAssignableFrom(returnType))
            {
                var instance = Expression.Constant(handler);
                var method = handler.GetType().GetMethod(nameof(WrapResult),
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                
                return Expression.Call(instance, method!,
                    Expression.Convert(call, typeof(object)),
                    Expression.Constant(returnType, typeof(Type)));
            }
            
            var ctor = typeof(ValueTask<object>).GetConstructor(new[] { typeof(object) });
            
            if (returnType == typeof(void))
            {
                var returnNull = Expression.Constant(null, typeof(object));
                
                return Expression.Block(call, Expression.New(ctor!, returnNull));
            }
            
            return Expression.New(ctor!, Expression.Convert(call, typeof(object)));
        }

        private static Func<object, object>[] BuildConverters(ParameterInfo[] parameters)
        {
            var converters = new Func<object, object>[parameters.Length];
            
            for (var i = 0; i < parameters.Length; i++)
            {
                converters[i] = BuildSingleConverter(parameters[i].ParameterType);
            }
            
            return converters;
        }
        
        private static Func<object, object> BuildSingleConverter(Type type)
        {
            if (type == typeof(object))
            {
                return x => x;
            }
            
            return x => x == null 
                ? null 
                : Convert.ChangeType(x, type);
        }

        #endregion
    }
}