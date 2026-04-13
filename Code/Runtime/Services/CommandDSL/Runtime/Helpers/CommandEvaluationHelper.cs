using System;
using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;
using HOxxConsole.CommandDSL.Core.AST;
using HOxxConsole.CommandDSL.Core.Pipeline.Lexer;
using HOxxConsole.CommandDSL.Utility;

namespace HOxxConsole.CommandDSL.Helpers
{
    public static class CommandEvaluationHelper
    {
        private static readonly NumberFormatInfo _numberFormat = CultureInfo.InvariantCulture.NumberFormat;
        
        public static object EvaluateBinaryOperation(object left, object right, BinaryOperator op)
        {
            if (left is null && right is null)
                throw new InvalidOperationException("Cannot evaluate expression with both operands null");

            var (l, r, commonType) = NormalizeType(left, right);

            if (commonType == typeof(string))
            {
                return op switch
                {
                    BinaryOperator.Add => (string)l + (string)r,
                    _ => ThrowOp($"Unsupported operator '{op.ToString()}' for string operands")
                };
            }

            if (TypeUtility.IsNumericType(commonType))
            {
                var lv = Convert.ToDouble(l, _numberFormat);
                var rv = Convert.ToDouble(r, _numberFormat);

                return op switch
                {
                    BinaryOperator.Add => lv + rv,
                    BinaryOperator.Subtract => lv - rv,
                    BinaryOperator.Modulo => lv % rv,
                    BinaryOperator.Multiply => lv * rv,
                    BinaryOperator.Power => Math.Pow(lv, rv),
                    BinaryOperator.Divide => rv == 0 
                        ? ThrowOp("Division by zero") 
                        : lv / rv,
                    _ => ThrowOp($"Unsupported operator '{op.ToString()}' for numeric operands")
                };
            }

            if (commonType == typeof(bool))
            {
                var lb = (bool)l;
                var rb = (bool)r;

                return op switch
                {
                    BinaryOperator.Add => lb || rb,
                    BinaryOperator.Multiply => lb && rb,
                    _ => ThrowOp($"Unsupported operator '{op.ToString()}' for boolean operands")
                };
            }
            
            if (commonType == typeof(object))
            {
                // TODO: Implement op_Addition for supported types
            }
            
            return ThrowOp($"Unsupported operand types: '{left?.GetType().Name}' and '{right?.GetType().Name}'");
        }

        public static object EvaluateUnaryOperation(object operand, UnaryOperator op)
        {
            if (operand is null)
                throw new InvalidOperationException("Operand cannot be null");
            
            return op switch
            {
                UnaryOperator.UnaryPlus => +Convert.ToDouble(operand, _numberFormat),
                UnaryOperator.UnaryMinus => -Convert.ToDouble(operand, _numberFormat),
                UnaryOperator.BitwiseNot => operand switch
                {
                    uint => ~Convert.ToUInt32(operand, _numberFormat),
                    long => ~Convert.ToInt64(operand, _numberFormat),
                    ulong => ~Convert.ToUInt64(operand, _numberFormat),
                    sbyte or byte or
                        short or ushort or
                        int or char => ~Convert.ToInt32(operand, _numberFormat),
                    _ => ThrowOp("")
                },
                UnaryOperator.LogicalNot when operand is bool b => !b,
                UnaryOperator.Increment => Convert.ToDouble(operand, _numberFormat) + 1,
                UnaryOperator.Decrement => Convert.ToDouble(operand, _numberFormat) - 1,
                _ => ThrowOp($"Unsupported operator '{op.ToString()}' for '{operand.GetType().Name}' operand")
            };
        }

        public static bool EvaluateIndexAccess(object primary, object index, out object result)
        {
            if (primary is IList list)
            {
                switch (index)
                {
                    case int i:
                        return (result = list[i]) != null;
                    case Index i:
                        return (result = list[i]) != null;
                }
            }

            if (primary is IDictionary dict)
                return (result = dict[index]) != null;
            
            result = null;
            return false;
        }

        #region Private

        private static (object l, object r, Type commonType) NormalizeType(object left, object right)
        {
            if (left == null)
                return (right, right, right?.GetType() ?? typeof(object));
            
            if (right == null)
                return (left, left, left.GetType());
            
            var lType = left.GetType();
            var rType = right.GetType();

            if (lType == typeof(string) || rType == typeof(string))
                return (left.ToString(), right.ToString(), typeof(string));
            
            if (TypeUtility.IsNumericType(lType) && TypeUtility.IsNumericType(rType))
            {
                var t = TypeUtility.PromoteNumericType(lType, rType);
                
                return (Convert.ChangeType(left, t, _numberFormat),
                        Convert.ChangeType(right, t, _numberFormat), 
                        t);
            }

            if (lType == rType)
                return (left, right, lType);
            
            return (left, right, typeof(object));
        }
        
        [MethodImpl(256)]
        private static object ThrowOp(string msg) => throw new InvalidOperationException(msg);

        #endregion
    }
}