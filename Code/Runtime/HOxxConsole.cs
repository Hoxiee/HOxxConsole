// using HOxxConsole.Config;
// using HOxxConsole.Console;
// using HOxxConsole.Helpers;
// using HOxxConsole.Workflow;
// using HOxxConsole.Workflow.Loading;
// using JetBrains.Annotations;
// using UnityEngine;
// using UnityEngine.SceneManagement;
//
// namespace HOxxConsole
// {
//     public static partial class HOxxConsole
//     {
//         public static bool Initialized { get; private set; }
//         public static ConsoleTabContainer Tabs { get; private set; }
//         internal static ICoroutineRunner CoroutineRunner { get; private set; }
//         
//         public static HOxxConsoleConfig Config => ConsoleLoader.Instance.StartupConfig.Config;
//         
//         public static void Initialize()
//         {
//             if (Initialized) return;
//             
//             var loader = ConsoleLoader.Instance;
//             
//             var root = Object.Instantiate(loader.Root);
//             root.hideFlags = Config.Project.HideInHierarchy ? HideFlags.HideInHierarchy : HideFlags.NotEditable;
//             Object.DontDestroyOnLoad(root.gameObject);
//             
//             CoroutineRunner = root;
//             
//             if (Config.UI.AutoGenEventSystem)
//             {
//                 SceneManager.sceneLoaded += (_, _) => EventSystemHelper.EnsureEventSystem(Config.UI.GenEventSystemType);
//             }
//             
//             Services.RegisterAll();
//             
//             var window = root.Initialize(loader.StartupConfig.Config);
//             Tabs = new ConsoleTabContainer(window);
//             
//             Initialized = true;
//         }
//         
//         public static void Dispose()
//         {
//             if (!Initialized) return;
//
//             Services.DisposeAll();
//             
//             Initialized = false;
//         }
//     }
//     
//     [PublicAPI]
//     public sealed partial class ConsoleTabContainer
//     {
//         private readonly ConsoleWindow _console;
//         
//         internal ConsoleTabContainer(ConsoleWindow console)
//         {
//             _console = console;
//         }
//     }
// }