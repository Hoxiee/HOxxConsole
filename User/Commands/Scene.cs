using System.Collections;
using System.Text;
using HOxxConsole.Commands;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class SceneCmd
        {
            [ConsoleCommand("scene.list", "Get active scene list")]
            public static string List()
            {
                var sb = new StringBuilder();
                if (SceneManager.loadedSceneCount == 1)
                {
                    var activeScene = SceneManager.GetActiveScene();
                    
                    sb.Append(ValueStr(activeScene.name))
                        .Append(" - ")
                        .Append(ValueKeyStr("Build Index")).Append(": ").Append(activeScene.buildIndex);
                }
                else
                {
                    for (var i = 0; i < SceneManager.loadedSceneCount; i++)
                    {
                        var scene = SceneManager.GetSceneAt(i);

                        if (!scene.isLoaded) continue;

                        sb.Append(ValueStr(scene.name))
                            .Append(" - ")
                            .Append(ValueKeyStr("Build Index")).Append(": ").Append(scene.buildIndex)
                            .Append(" / ")
                            .Append(ValueKeyStr("Is Sub Scene")).Append(": ").Append(scene.isSubScene)
                            .AppendLine();
                    }
                }

                return sb.ToString();
            }
            
            [ConsoleCommand("scene.all", "Get all available scene list")]
            public static string All()
            {
                var sb = new StringBuilder();
                for (var i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
                {
                    var scene = SceneManager.GetSceneByBuildIndex(i);
                    var path = SceneUtility.GetScenePathByBuildIndex(i);
                    var name = System.IO.Path.GetFileNameWithoutExtension(path);
                    
                    sb.Append(ValueStr(name))
                        .Append(scene.isLoaded ? "*" : string.Empty)
                        .Append(" - ")
                        .Append(ValueKeyStr("Build Index")).Append(": ").Append(i)
                        .AppendLine();

                    Debug.Log(sb.ToString());
                }
                
                return sb.ToString();
            }
            
            [ConsoleCommand("scene.load", "Load scene by name (single mode)")]
            public static IEnumerator Load(string sceneName)
            {
                yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                yield return $"Scene loaded: {ValueStr(sceneName)}";
            }

            [ConsoleCommand("scene.load", "Load scene by build index (single mode)")]
            public static IEnumerator Load(int buildIndex)
            {
                yield return SceneManager.LoadSceneAsync(buildIndex, LoadSceneMode.Single);
                yield return $"Scene loaded: {ValueStr(buildIndex)}";
            }

            [ConsoleCommand("scene.additive", "Load scene by name (additive mode)")]
            public static IEnumerator LoadAdditive(string sceneName)
            {
                yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
                yield return $"Scene additively loaded: {ValueStr(sceneName)}";
            }

            [ConsoleCommand("scene.additive", "Load scene by build index (additive mode)")]
            public static IEnumerator LoadAdditive(int buildIndex)
            {
                yield return SceneManager.LoadSceneAsync(buildIndex, LoadSceneMode.Additive);
                yield return $"Scene additively loaded: {ValueStr(buildIndex)}";
            }

            [ConsoleCommand("scene.reload", "Reload current scene")]
            public static IEnumerator Reload()
            {
                var scene = SceneManager.GetActiveScene();
                
                yield return SceneManager.LoadSceneAsync(scene.buildIndex);
                yield return $"Scene reloaded: {ValueStr(scene.name)}";
            }

            [ConsoleCommand("scene.unload", "Unload scene by name")]
            public static IEnumerator Unload(string sceneName)
            {
                yield return SceneManager.UnloadSceneAsync(sceneName);
                yield return $"Scene unloaded: {ValueStr(sceneName)}";
            }
            
            [ConsoleCommand("scene.unload", "Unload scene by build index")]
            public static IEnumerator Unload(int buildIndex)
            {
                var scene = SceneManager.GetSceneByBuildIndex(buildIndex);
                
                yield return SceneManager.UnloadSceneAsync(scene);
                yield return $"Scene unloaded: {ValueStr(scene.name)}";
            }
        }
    }
}