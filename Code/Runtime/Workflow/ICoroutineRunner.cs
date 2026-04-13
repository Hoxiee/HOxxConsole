using System.Collections;

namespace HOxxConsole.Workflow
{
    public interface ICoroutineRunner
    {
        void StartCoroutine(IEnumerator coroutine);
        void StopAllCoroutines();
    }
}