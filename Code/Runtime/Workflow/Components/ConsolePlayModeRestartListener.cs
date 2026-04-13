using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace HOxxConsole.Workflow.Components
{
#if !HOXXCONSOLE_DEV
    [AddComponentMenu("")]
#endif
    [DisallowMultipleComponent]
    internal sealed class ConsolePlayModeRestartListener : MonoBehaviour
    {
#if UNITY_EDITOR
        private void OnApplicationQuit()
        {
            if (EditorPrefs.HasKey(Constants.RESTART_KEY))
            {
                EditorPrefs.DeleteKey(Constants.RESTART_KEY);
                EditorApplication.EnterPlaymode();
            }
        }
#endif
    }
}