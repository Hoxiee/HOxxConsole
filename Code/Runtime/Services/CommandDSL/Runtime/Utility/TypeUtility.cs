using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HOxxConsole.CommandDSL.Utility
{
    public static class TypeUtility
    {
        #region Enums

        public enum Operator
        {
            /// <summary>The == operator.</summary>
            Equality,
            /// <summary>The != operator.</summary>
            Inequality,
            /// <summary>The + operator.</summary>
            Addition,
            /// <summary>The - operator.</summary>
            Subtraction,
            /// <summary>The * operator.</summary>
            Multiply,
            /// <summary>The / operator.</summary>
            Division,
            /// <summary>The &lt; operator.</summary>
            LessThan,
            /// <summary>The &gt; operator.</summary>
            GreaterThan,
            /// <summary>The &lt;= operator.</summary>
            LessThanOrEqual,
            /// <summary>The &gt;= operator.</summary>
            GreaterThanOrEqual,
            /// <summary>The % operator.</summary>
            Modulus,
            /// <summary>The &gt;&gt; operator.</summary>
            RightShift,
            /// <summary>The &lt;&lt; operator.</summary>
            LeftShift,
            /// <summary>The &amp; operator.</summary>
            BitwiseAnd,
            /// <summary>The | operator.</summary>
            BitwiseOr,
            /// <summary>The ^ operator.</summary>
            ExclusiveOr,
            /// <summary>The ~ operator.</summary>
            BitwiseComplement,
            /// <summary>The &amp;&amp; operator.</summary>
            LogicalAnd,
            /// <summary>The || operator.</summary>
            LogicalOr,
            /// <summary>The ! operator.</summary>
            LogicalNot,
        }

        #endregion
      
        [MethodImpl(256)]
        public static bool IsNullableOf(Type maybeNullable, Type elementType)
        {
            return Nullable.GetUnderlyingType(maybeNullable) == elementType;
        }
        
        [MethodImpl(256)]
        public static bool IsNumericType(Type type) => Type.GetTypeCode(type) switch
        {
            TypeCode.Byte or TypeCode.SByte or TypeCode.Int16 or TypeCode.UInt16 or TypeCode.Int32
                or TypeCode.UInt32 or TypeCode.Int64 or TypeCode.UInt64 or TypeCode.Single or TypeCode.Double
                or TypeCode.Decimal or TypeCode.DateTime => true,
            _ => false
        };
        
        [MethodImpl(256)]
        public static bool IsIntegerNumericType(Type type) => Type.GetTypeCode(type) switch
        {
            TypeCode.Byte or TypeCode.SByte or 
                TypeCode.UInt16 or TypeCode.UInt32 or 
                TypeCode.UInt64 => true,
            _ => false
        };

        [MethodImpl(256)]
        public static bool IsLosslessNumericConversion(Type from, Type to)
        {
            var intConversion =
                to == typeof(long) || to == typeof(float) || to == typeof(double) || to == typeof(decimal);
            var longConversion =
                to == typeof(float) || to == typeof(double) || to == typeof(decimal);
            var floatConversion =
                to == typeof(double) || to == typeof(decimal);
            var doubleConversion =
                to == typeof(decimal);
            var byteConversion =
                to == typeof(short) || to == typeof(ushort) || to == typeof(int) || to == typeof(uint) ||
                to == typeof(long) || to == typeof(ulong) || to == typeof(float) || to == typeof(double) ||
                to == typeof(decimal);
            
            return
                (from == typeof(int) && intConversion) ||
                (from == typeof(long) && longConversion) ||
                (from == typeof(float) && floatConversion) ||
                (from == typeof(double) && doubleConversion) ||
                (from == typeof(byte) && byteConversion);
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

        public static MethodInfo GetOperatorMethod(this Type type, Operator op)
        {
            var methodName = op switch
            {
                Operator.Equality            => "op_Equality",
                Operator.Inequality          => "op_Inequality",
                Operator.Addition            => "op_Addition",
                Operator.Subtraction         => "op_Subtraction",
                Operator.Multiply            => "op_Multiply",
                Operator.Division            => "op_Division",
                Operator.LessThan            => "op_LessThan",
                Operator.GreaterThan         => "op_GreaterThan",
                Operator.LessThanOrEqual     => "op_LessThanOrEqual",
                Operator.GreaterThanOrEqual  => "op_GreaterThanOrEqual",
                Operator.Modulus             => "op_Modulus",
                Operator.RightShift          => "op_RightShift",
                Operator.LeftShift           => "op_LeftShift",
                Operator.BitwiseAnd          => "op_BitwiseAnd",
                Operator.BitwiseOr           => "op_BitwiseOr",
                Operator.ExclusiveOr         => "op_ExclusiveOr",
                Operator.BitwiseComplement   => "op_OnesComplement",
                Operator.LogicalNot          => "op_LogicalNot",
                Operator.LogicalAnd          => null,
                Operator.LogicalOr           => null,
                _ => throw new ArgumentOutOfRangeException(nameof(op), op, null)
            };
            
            var method = type
                .GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)
                .FirstOrDefault(t => t.Name == methodName && t.ReturnType == typeof(bool));
            
            return method ?? throw new Exception($"Method {methodName} not found");
        }
    }
}