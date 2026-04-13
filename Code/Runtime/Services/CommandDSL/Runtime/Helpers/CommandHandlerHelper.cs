using System;
using System.Reflection;
using System.Threading.Tasks;

namespace HOxxConsole.CommandDSL.Helpers
{
    public static class CommandHandlerHelper
    {
        private static readonly MethodInfo _awaitValueTaskGeneric = typeof(CommandHandlerHelper)
            .GetMethod(nameof(AwaitValueTaskGeneric), BindingFlags.NonPublic | BindingFlags.Static);
        
        internal static async ValueTask<object> AwaitTask(Task task, Type returnType)
        {
            await task.ConfigureAwait(false);
            
            if (returnType.IsGenericType)
                return returnType.GetProperty("Result")?.GetValue(task);
            
            return null;
        }

        internal static ValueTask<object> AwaitValueTask(ValueTask valueTask, Type returnType)
        {
            if (!returnType.IsGenericType) 
                return AwaitValueTaskNonGeneric(valueTask);
            
            var tType = returnType.GetGenericArguments()[0];
                
            return (ValueTask<object>)_awaitValueTaskGeneric.MakeGenericMethod(tType)
                .Invoke(null, new object[] { valueTask });
        }

        private static async ValueTask<object> AwaitValueTaskNonGeneric(ValueTask valueTask)
        {
            await valueTask.ConfigureAwait(false);
            
            return null;
        }

        private static async ValueTask<object> AwaitValueTaskGeneric<T>(ValueTask<T> valueTask)
        {
            return await valueTask.ConfigureAwait(false);
        }
    }
}