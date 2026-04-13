using System.Collections;
using System.Text;
using HOxxConsole.Commands;
using HoxCore.PlayerPrefsFetcher;
using HoxCore.PlayerPrefsFetcher.Utility;
using UnityEngine;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class PlayerPrefsCmd
        {
            [ConsoleCommand("prefs.get", "Get PlayerPrefs value by key")]
            public static string Get(string key)
            {
                if (!PlayerPrefs.HasKey(key)) return $"Key not found: {ValueErrStr($"\"{key}\"")}";
                
                var keyType = PlayerPrefsUtility.ParseKeyType(key);
                
                switch (keyType)
                {
                    case PlayerPrefsType.String:
                        return $"String: {ValueKeyStr(key)} = {ValueStr(PlayerPrefs.GetString(key))}";
                    case PlayerPrefsType.Float:
                        return $"Float: {ValueKeyStr(key)} = {ValueStr(PlayerPrefs.GetFloat(key))}";
                    case PlayerPrefsType.Int:
                        return $"Int: {ValueKeyStr(key)} = {ValueStr(PlayerPrefs.GetInt(key))}";
                }
                
                return "Key type is invalid";
            }
            
            [ConsoleCommand("prefs.set", "Set string PlayerPrefs value")]
            public static string Set(string key, string value)
            {
                PlayerPrefs.SetString(key, value);
                PlayerPrefs.Save();

                return $"Set String: {ValueKeyStr(key)} = {ValueStr(value)}";
            }

            [ConsoleCommand("prefs.set", "Set int PlayerPrefs value")]
            public static string Set(string key, int value)
            {
                PlayerPrefs.SetInt(key, value);
                PlayerPrefs.Save();

                return $"Set Int: {ValueKeyStr(key)} = {ValueStr(value)}";
            }

            [ConsoleCommand("prefs.set", "Set float PlayerPrefs value")]
            public static string Set(string key, float value)
            {
                PlayerPrefs.SetFloat(key, value);
                PlayerPrefs.Save();

                return $"Set Float: {ValueKeyStr(key)} = {ValueStr(value)}";
            }
            
            [ConsoleCommand("prefs.del", "Delete PlayerPrefs key")]
            public static string Delete(string key)
            {
                if (!PlayerPrefs.HasKey(key)) return $"Key not found: {ValueErrStr(key)}";
                
                PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
                
                return $"Deleted key: {ValueKeyStr(key)}";
            }
            
            [ConsoleCommand("prefs.clear", "Delete all PlayerPrefs data")]
            public static IEnumerator Clear()
            {
                PlayerPrefs.DeleteAll();
                PlayerPrefs.Save();
                
                yield return "All PlayerPrefs cleared";
            }
            
            [ConsoleCommand("prefs.list", "List all PlayerPrefs keys and values")]
            public static string List()
            {
                var entries = PPFetcher.Retrieve();
                
                if (entries == null || entries.Length == 0) return "No PlayerPrefs data found";
                
                var sb = new StringBuilder();
                foreach (var entry in entries)
                {
                    sb.Append(entry.Type switch
                    {
                        PlayerPrefsType.String => $"{ValueKeyStr("String")}: ",
                        PlayerPrefsType.Float => $"{ValueKeyStr("Float")}: ",
                        PlayerPrefsType.Int => $"{ValueKeyStr("Int")}: ",
                        _ => $"{ValueKeyStr("Null")}: ",
                    });
                    sb.Append(ValueKeyStr(entry.Key));
                    sb.Append(" = ");
                    sb.Append(ValueStr(entry.Value));
                    sb.AppendLine();
                }
                
                return sb.ToString();
            }
        }
    }
}