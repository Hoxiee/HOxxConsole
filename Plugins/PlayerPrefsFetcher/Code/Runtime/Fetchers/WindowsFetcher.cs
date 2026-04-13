using HoxCore.PlayerPrefsFetcher.Utility;
using JetBrains.Annotations;

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;
#endif

namespace HoxCore.PlayerPrefsFetcher.Fetchers
{
    [UsedImplicitly]
    internal readonly struct WindowsFetcher : IPlayerPrefsFetcher
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        private const string DLL = "advapi32.dll";
        
        private const uint HKEY_CURRENT_USER = 0x80000001;
        private const uint KEY_READ = 0x20019;

        private const uint REG_DWORD = 4;
        private const uint REG_BINARY = 3;
        
        [DllImport(DLL, CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int RegOpenKeyEx(uint hKey, string subKey, uint options, uint samDesired, 
            out IntPtr phkResult);
        
        [DllImport(DLL, SetLastError = true)]
        private static extern int RegCloseKey(IntPtr hKey);
        
        [DllImport(DLL, CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int RegEnumValue(IntPtr hKey, uint dwIndex, StringBuilder lpValueName,
            ref uint lpcValueName, IntPtr lpReserved, out uint lpType, byte[] lpData, ref uint lpcbData);
        
        private static string TryExtractKey(string rawKey)
        {
            var index = rawKey.LastIndexOf('_');
            
            return index == -1 ? rawKey : rawKey.Remove(index);
        }
        
        public PlayerPrefsEntry[] Retrieve()
        {
            var subKey = Application.isEditor
                ? $"Software\\Unity\\UnityEditor\\{Application.companyName}\\{Application.productName}"
                : $"Software\\{Application.companyName}\\{Application.productName}";

            if (RegOpenKeyEx(HKEY_CURRENT_USER, subKey, 0, KEY_READ, out var hKey) != 0 || hKey == IntPtr.Zero)
                return Array.Empty<PlayerPrefsEntry>();
            
            var result = new PlayerPrefsEntry[1024];
            var count = 0;

            uint index = 0;
            while (true)
            {
                var nameLen = 16384u;
                var nameBuffer = new StringBuilder((int)nameLen);
                var dataLen = 16384u;
                var data = new byte[dataLen];
                
                var ret = RegEnumValue(hKey, index, nameBuffer, ref nameLen, IntPtr.Zero, out var type, data, ref dataLen);
                if (ret != 0) break;
                
                var key = TryExtractKey(nameBuffer.ToString());
                
                switch (type)
                {
                    case 0:
                    case REG_DWORD:
                    {
                        if (PlayerPrefsUtility.TryAddFloat(ref result, count, key)) break;
                        if (PlayerPrefsUtility.TryAddInt(ref result, count, key)) break;
                        PlayerPrefsUtility.AddInvalid(ref result, count);
                        break;
                    }
                    case REG_BINARY:
                    {
                        if (!PlayerPrefsUtility.TryAddString(ref result, count, key))
                        {
                            PlayerPrefsUtility.AddInvalid(ref result, count);
                        }
                        break;
                    }
                    default:
                        PlayerPrefsUtility.AddInvalid(ref result, count);
                        break;
                }
                
                count++;
                index++;
            }

            RegCloseKey(hKey);

            if (count == 0) return null;

            Array.Resize(ref result, count);
            return result;
#else
            return null;
#endif
        }
    }
}