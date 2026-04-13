using System;
using System.Collections;
using System.Reflection;
using System.Threading.Tasks;
using HOxxConsole.CommandDSL.Command.Handler;

namespace HOxxConsole.CommandDSL.Unity.Command.Executor
{
    public class ReflectiveCommandUnity : ReflectiveCommandHandlerFast
    {
        public ReflectiveCommandUnity(object target, MethodInfo method) : base(target, method)
        {
        }
        
        public override ValueTask<object> WrapResult(object result, Type returnType)
        {
            if (result is IEnumerator enumerator)
            {
                var tcs = new TaskCompletionSource<object>();
                
                return AwaitCoroutine(tcs, enumerator, returnType);
            }
            
            return base.WrapResult(result, returnType);
        }
        
        private static async ValueTask<object> AwaitCoroutine(TaskCompletionSource<object> tcs, 
            IEnumerator enumerator, Type returnType)
        {
            await tcs.Task;
            
            return tcs.Task.Result;
        }
        
        private static IEnumerator Wrap(IEnumerator coroutine, TaskCompletionSource<object> tcs)
        {
            object last = null;
            
            while (coroutine.MoveNext())
            {
                last = coroutine.Current;
                yield return last;
            }
            
            tcs.SetResult(last);
        }
    }
}