using System;
using System.Collections.Generic;
using System.Linq;

namespace HOxxConsole.Utility
{
    /// <summary>
    /// Provides utility functions for working with different number types.
    /// </summary>
    public static class NumberTypesUtility
    {
        /// <summary>
        /// A collection of integer types.
        /// </summary>
        public static readonly Type[] Integer =
        {
            typeof(sbyte), typeof(byte), typeof(short),
            typeof(ushort), typeof(int), typeof(uint),
            typeof(long), typeof(ulong),
        };
        
        /// <summary>
        /// A collection of decimal types.
        /// </summary>
        public static readonly Type[] Decimal =
        {
            typeof(float), typeof(double),
        };
        
        /// <summary>
        /// A dictionary of value ranges for each supported number type.
        /// </summary>
        public static readonly IReadOnlyDictionary<Type, ValueRange> ValueRanges = new Dictionary<Type, ValueRange>
        {
            { typeof(sbyte), new ValueRange(sbyte.MinValue, sbyte.MaxValue) },
            { typeof(byte), new ValueRange(byte.MinValue, byte.MaxValue) },
            { typeof(short), new ValueRange(short.MinValue, short.MaxValue) },
            { typeof(ushort), new ValueRange(ushort.MinValue, ushort.MaxValue) },
            { typeof(int), new ValueRange(int.MinValue, int.MaxValue) },
            { typeof(uint), new ValueRange(uint.MinValue, uint.MaxValue) },
            { typeof(long), new ValueRange(long.MinValue, long.MaxValue) },
            { typeof(ulong), new ValueRange(ulong.MinValue, ulong.MaxValue) },
            { typeof(float), new ValueRange(float.MinValue, float.MaxValue) },
            { typeof(double), new ValueRange(double.MinValue, double.MaxValue) },
        };
        
        /// <summary>
        /// Clamps the given value within the specified range.
        /// </summary>
        /// <returns>The clamped value within the specified range.</returns>
        public static double ClampInRange(double value, Type type)
        {
            if (!ValueRanges.ContainsKey(type)) return 0;
            
            var range = ValueRanges[type];

            if (value < range.MinValue)
            {
                value = range.MinValue;
            }
            else if (value > range.MaxValue)
            {
                value = range.MaxValue;
            }

            return value;
        }
        
        public static Type PromoteNumericType(Type l, Type r)
        {
            // decimal > double > float > long > int
            if (l == typeof(decimal) || r == typeof(decimal)) return typeof(decimal);
            if (l == typeof(double)  || r == typeof(double))  return typeof(double);
            if (l == typeof(float)   || r == typeof(float))   return typeof(float);
            if (l == typeof(long)    || r == typeof(long))    return typeof(long);
            
            return typeof(int);
        }

        public static bool IsNumberFast(Type type) => Type.GetTypeCode(type) switch
        {
            TypeCode.Byte or TypeCode.SByte or TypeCode.Int16 or TypeCode.UInt16 or 
                TypeCode.Int32 or TypeCode.UInt32 or TypeCode.Int64 or TypeCode.UInt64 or
                TypeCode.Single or TypeCode.Double or TypeCode.Decimal => true,
            _ => false
        };
        
        /// <summary>
        /// Determines if the specified type is a number type.
        /// </summary>
        /// <returns>True if the type is a number type; otherwise, false.</returns>
        public static bool IsNumber(Type type) => IsInteger(type) || IsDecimal(type);
        
        /// <summary>
        /// Determines if the specified type is a number type.
        /// </summary>
        /// <returns>True if the type is a number type; otherwise, false.</returns>
        public static bool IsNumber<T>() => IsInteger<T>() || IsDecimal<T>();
        
        /// <summary>
        /// Determines if the specified type is an integer type.
        /// </summary>
        /// <returns>True if the type is an integer type; otherwise, false.</returns>
        public static bool IsInteger(Type type) => Integer.Any(t => t == type);
        
        /// <summary>
        /// Determines if the specified type is an integer type.
        /// </summary>
        /// <returns>True if the type is an integer type; otherwise, false.</returns>
        public static bool IsInteger<T>() => Integer.Any(t => t is T);
        
        /// <summary>
        /// Determines if the specified type is a decimal type.
        /// </summary>
        /// <returns>True if the type is a decimal type; otherwise, false.</returns>
        public static bool IsDecimal(Type type) => Decimal.Any(t => t == type);
        
        /// <summary>
        /// Determines if the specified type is a decimal type.
        /// </summary>
        /// <returns>True if the type is a decimal type; otherwise, false.</returns>
        public static bool IsDecimal<T>() => Decimal.Any(t => t is T);
        
        /// <summary>
        /// A struct representing the minimum and maximum values for a number type.
        /// </summary>
        public readonly struct ValueRange
        {
            /// <summary>
            /// The minimum value for the number type.
            /// </summary>
            public readonly double MinValue;
            
            /// <summary>
            /// The maximum value for the number type.
            /// </summary>
            public readonly double MaxValue;
            
            /// <summary>
            /// Creates a new ValueRange instance with the specified minimum and maximum values.
            /// </summary>
            public ValueRange(double minValue, double maxValue)
            {
                MaxValue = maxValue;
                MinValue = minValue;
            }
        }
    }
}