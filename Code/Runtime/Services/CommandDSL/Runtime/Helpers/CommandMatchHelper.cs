using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HOxxConsole.CommandDSL.Core.AST;
using HOxxConsole.CommandDSL.Core.AST.Nodes;
using HOxxConsole.CommandDSL.Utility;

namespace HOxxConsole.CommandDSL.Scoring.Helpers
{
    public static class CommandMatchHelper
    {
        [MethodImpl(256)]
        public static Type GetNodeStaticType(CommandNode node)
        {
            return node switch
            {
                null => typeof(object),
                BooleanLiteralNode => typeof(bool),
                CharLiteralNode => typeof(char),
                StringLiteralNode => typeof(string),
                NullLiteralNode => typeof(DBNull),
                ObjectInitNode => typeof(IDictionary),
                DictionaryNode => typeof(IDictionary),
                ListNode => typeof(IEnumerable),
                // PlaceholderNode => typeof(object),
                // DefaultValueNode => typeof(object),
                // IdentifierNode => typeof(object),
                // VariableNode => typeof(object),
                // CommandCallNode => typeof(object),
                _ => typeof(object),
            };
        }
        
        public static CommandSplitArgs SplitPositionAndNamedArgs(IEnumerable<CommandNode> arguments)
        {
            var positional = new List<CommandNode>();
            var named = new Dictionary<string, CommandNode>();
            
            if (arguments == null)
                return new CommandSplitArgs(positional, named);
            
            foreach (var argument in arguments)
            {
                if (argument is NamedArgumentNode namedNode)
                {
                    var n = namedNode.Name ?? string.Empty;
                    if (named.ContainsKey(n))
                    {
                        throw new ArgumentException($"Named argument '{n}' already exists");
                    }
                    named[n] = namedNode.Value;
                }
                else
                {
                    positional.Add(argument);
                }
            }
            
            return new CommandSplitArgs(positional, named);
        }
        
        public static TypeConversionKind ClassifyConversion(CommandNode node, Type targetType)
        {
            if (node is NullLiteralNode)
            {
                if (!targetType.IsValueType)
                    return TypeConversionKind.NullToRef;
                
                if (Nullable.GetUnderlyingType(targetType) != null)
                    return TypeConversionKind.NullToNullable;
                
                return TypeConversionKind.NullToNonNullableValueType;
            }
            
            var from = GetNodeStaticType(node);
            
            if (from == typeof(DBNull))
                return TypeConversionKind.NullToNonNullableValueType;
            
            if (from == targetType)
                return TypeConversionKind.Exact;
            
            var toUnderlying = Nullable.GetUnderlyingType(targetType) ?? targetType;
            
            switch (true)
            {
                case true when ClassifyString(out var kind) != TypeConversionKind.Unknown:
                case true when ClassifyNumeric(out kind) != TypeConversionKind.Unknown:
                case true when ClassifyBoolean(out kind) != TypeConversionKind.Unknown:
                case true when ClassifyChar(out kind) != TypeConversionKind.Unknown:
                    return kind;
            }

            if (typeof(IEnumerable).IsAssignableFrom(from) && toUnderlying == typeof(object))
                return TypeConversionKind.Boxing;
            
            if (toUnderlying == typeof(object))
                return TypeConversionKind.BroadObject;

            if (toUnderlying.IsAssignableFrom(from))
                return TypeConversionKind.Boxing;
            
            return TypeConversionKind.Incompatible;
            
            [MethodImpl(256)]
            TypeConversionKind ClassifyString(out TypeConversionKind kind)
            {
                if (from != typeof(string)) 
                    return kind = TypeConversionKind.Unknown;
                
                if (toUnderlying == typeof(string))
                    return kind = TypeConversionKind.Exact;
                
                if (TypeUtility.IsNumericType(toUnderlying) || toUnderlying == typeof(bool))
                    return kind = TypeConversionKind.PrimitiveFromString;
                
                if (toUnderlying == typeof(object))
                    return kind = TypeConversionKind.Boxing;
                
                return kind = TypeConversionKind.Incompatible;
            }

            [MethodImpl(256)]
            TypeConversionKind ClassifyNumeric(out TypeConversionKind kind)
            {
                if (!TypeUtility.IsNumericType(from))
                    throw new ArgumentNullException();

                if (TypeUtility.IsNumericType(toUnderlying))
                {
                    var lossless = TypeUtility.IsLosslessNumericConversion(from, toUnderlying);

                    return kind = lossless
                        ? TypeConversionKind.ImplicitNumeric
                        : TypeConversionKind.LossyNumeric;
                }

                if (toUnderlying.IsEnum)
                    return kind = TypeConversionKind.EnumNumeric;

                if (toUnderlying == typeof(string))
                    return kind = TypeConversionKind.StringFromPrimitive;

                if (toUnderlying == typeof(bool))
                    return kind = TypeConversionKind.BooleanFromPrimitive;

                if (toUnderlying == typeof(object))
                    return kind = TypeConversionKind.Boxing;

                return kind = TypeConversionKind.Incompatible;

            }
            
            [MethodImpl(256)]
            TypeConversionKind ClassifyBoolean(out TypeConversionKind kind)
            {
                if (from != typeof(bool))
                    return kind = TypeConversionKind.Unknown;
                
                if (toUnderlying == typeof(bool)) 
                    return kind = TypeConversionKind.Exact;
                
                if (toUnderlying == typeof(object)) 
                    return kind = TypeConversionKind.Boxing;
                
                if (toUnderlying == typeof(string)) 
                    return kind = TypeConversionKind.StringFromPrimitive;
                
                if (TypeUtility.IsNumericType(toUnderlying)) 
                    return kind = TypeConversionKind.BooleanFromPrimitive;
                
                return kind = TypeConversionKind.Incompatible;
            }
            
            [MethodImpl(256)]
            TypeConversionKind ClassifyChar(out TypeConversionKind kind)
            {
                if (from != typeof(char))
                    return kind = TypeConversionKind.Unknown;
                
                if (toUnderlying == typeof(char)) 
                    return kind = TypeConversionKind.Exact;
                
                if (toUnderlying == typeof(string)) 
                    return kind = TypeConversionKind.StringFromPrimitive;
                
                if (toUnderlying == typeof(object)) 
                    return kind = TypeConversionKind.Boxing;
                
                return kind = TypeConversionKind.Incompatible;
            }
        }
    }
}