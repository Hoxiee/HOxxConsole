using System;
using System.Runtime.CompilerServices;
using HOxxConsole.DataTypes.Formatters;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static IFormatProvider ValueFormatter = new RichTextFormatter();
        
        public const string CHANGE_ARROW = "<color=yellow>-></color>";
        
        #region Value
        
        [MethodImpl(256)]
        public static string ValueStr(string value)
        {
            return $"<color=orange>{value}</color>";
        }
        
        [MethodImpl(256)]
        public static string ValueStr(object value)
        {
            return ValueStr(value.ToString());
        }

        [MethodImpl(256)]
        public static string ValueStr<T>(T value) where T : struct
        {
            return ValueStr(value.ToString());
        }
        
        #endregion
        
        #region Value Key
        
        [MethodImpl(256)]
        public static string ValueKeyStr(string value)
        {
            return $"<color=yellow>{value}</color>";
        }
        
        [MethodImpl(256)]
        public static string ValueKeyStr(object value)
        {
            return ValueStr(value.ToString());
        }

        [MethodImpl(256)]
        public static string ValueKeyStr<T>(T value) where T : struct
        {
            return ValueStr(value.ToString());
        }
        
        #endregion
        
        #region Value Change
        
        // [MethodImpl(256)]
        // public static string ValueChangeStr(string from, string to)
        // {
        //     return $"{ValueStr(from)} {CHANGE_ARROW} {ValueStr(to)}";
        // }
        //
        // [MethodImpl(256)]
        // public static string ValueChangeStr<T>(T from, T to) where T : struct
        // {
        //     return ValueChangeStr(from.ToString(), to.ToString());
        // }
        //
        // [MethodImpl(256)]
        // public static string ValueChangeStr(object from, object to)
        // {
        //     return ValueChangeStr(from.ToString(), to.ToString());
        // }
        
        #endregion
        
        #region Value Err

        [MethodImpl(256)]
        public static string ValueErrStr(string value)
        {
            return $"<color=red>{value}</color>";
        }

        #endregion
    }
}