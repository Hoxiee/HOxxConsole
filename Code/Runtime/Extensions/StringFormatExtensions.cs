using System;
using HOxxConsole.DataTypes.Formatters;
using JetBrains.Annotations;

namespace HOxxConsole
{
    public static class StringFormatExtensions
    {
        private static readonly IFormatProvider RichTextProvider = new RichTextFormatter();
        
        [StringFormatMethod("format")]
        public static string FmtRichText(this string format)
            => string.Format(RichTextProvider, format);
        
        [StringFormatMethod("format")]
        public static string FmtRichText<T1>(this string format,
            T1 arg1)
            => string.Format(RichTextProvider, format, arg1);

        [StringFormatMethod("format")]
        public static string FmtRichText<T1, T2>(this string format,
            T1 arg1, T2 arg2)
            => string.Format(RichTextProvider, format, arg1, arg2);

        [StringFormatMethod("format")]
        public static string FmtRichText<T1, T2, T3>(this string format,
            T1 arg1, T2 arg2, T3 arg3)
            => string.Format(RichTextProvider, format, arg1, arg2, arg3);

        [StringFormatMethod("format")]
        public static string FmtRichText<T1, T2, T3, T4>(this string format,
            T1 arg1, T2 arg2, T3 arg3, T4 arg4)
            => string.Format(RichTextProvider, format, arg1, arg2, arg3, arg4);

        [StringFormatMethod("format")]
        public static string FmtRichText<T1, T2, T3, T4, T5>(this string format,
            T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
            => string.Format(RichTextProvider, format, arg1, arg2, arg3, arg4, arg5);

        [StringFormatMethod("format")]
        public static string FmtRichText<T1, T2, T3, T4, T5, T6>(this string format,
            T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
            => string.Format(RichTextProvider, format, arg1, arg2, arg3, arg4, arg5, arg6);

        [StringFormatMethod("format")]
        public static string FmtRichText<T1, T2, T3, T4, T5, T6, T7>(this string format,
            T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
            => string.Format(RichTextProvider, format, arg1, arg2, arg3, arg4, arg5, arg6, arg7);

        [StringFormatMethod("format")]
        public static string FmtRichText<T1, T2, T3, T4, T5, T6, T7, T8>(this string format,
            T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
            => string.Format(RichTextProvider, format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);

        [StringFormatMethod("format")]
        public static string FmtRichText<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this string format,
            T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
            => string.Format(RichTextProvider, format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);

        [StringFormatMethod("format")]
        public static string FmtRichText<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this string format,
            T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10)
            => string.Format(RichTextProvider, format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }
}