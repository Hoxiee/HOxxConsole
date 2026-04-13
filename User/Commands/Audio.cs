using System.Linq;
using System.Text;
using HOxxConsole.Commands;
using UnityEngine;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class AudioCmd
        {
            #region Volume

            [ConsoleCommand("audio.volume", "Get master audio volume")]
            public static string Volume()
            {
                return $"Master Volume: {ValueStr(AudioListener.volume)}";
            }

            [ConsoleCommand("audio.volume", "Set master audio volume")]
            public static string Volume(float value)
            {
                value = Mathf.Clamp01(value);
                
                var from = AudioListener.volume;
                AudioListener.volume = value;
                
                return $"Volume changed: {from} {CHANGE_ARROW} {AudioListener.volume}";
            }
            
            #endregion
            
            #region Mute / Unmute

            [ConsoleCommand("audio.mute", "Mute all audio (volume = 0)")]
            public static string Mute()
            {
                var from = AudioListener.volume;
                AudioListener.volume = 0f;
                
                return $"Audio muted: {from} {CHANGE_ARROW} {AudioListener.volume}";
            }

            [ConsoleCommand("audio.unmute", "Restore audio volume to 1.0")]
            public static string Unmute()
            {
                var from = AudioListener.volume;
                AudioListener.volume = 1f;
                
                return $"Audio unmuted: {from} {CHANGE_ARROW} {AudioListener.volume}";
            }

            #endregion
            
            #region Play AudioClip
            
            [ConsoleCommand("audio.play", "Play AudioClip by name (must be in Resources)")]
            public static string PlayClip(string clipName)
            {
                var clip = Resources.Load<AudioClip>(clipName);
                if (!clip) 
                    return $"Clip not found: {ValueErrStr(clipName)}";
                
                var source = new GameObject($"[AUDIO] {clip.name}").AddComponent<AudioSource>();
                source.clip = clip;
                source.Play();
                Object.Destroy(source.gameObject, clip.length + 0.5f);
                
                return $"Playing clip: {ValueStr(clip.name)}";
            }

            #endregion
            
            #region Stop All

            [ConsoleCommand("audio.stop", "Stop all AudioSources", CommandCallLevel.Dev)]
            public static string Stop()
            {
                var sources = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
                var count = 0;
                
                foreach (var s in sources)
                {
                    if (!s.isPlaying) continue;
                    
                    s.Stop();
                    count++;
                }
                
                return $"Stopped {ValueStr(count)} active AudioSource(s)";
            }
            
            #endregion
            
            #region List Sources
            
            [ConsoleCommand("audio.list", "List all active AudioSources in scene")]
            public static string List()
            {
                var sources = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
                if (sources.Length == 0) 
                    return "No AudioSources in scene";
                
                var active = sources.Where(s => s.isPlaying).ToList();
                if (active.Count == 0) 
                    return "No AudioSources are currently playing";
                
                var sb = new StringBuilder();
                foreach (var s in active)
                {
                    sb.AppendLine($"- {ValueStr(s.clip?.name ?? "null")} on {ValueStr(s.gameObject.name)}");
                }
                
                return sb.ToString();
            }

            #endregion
        }
    }
}