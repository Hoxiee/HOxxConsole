using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HOxxConsole.CommandDSL.Access;
using HOxxConsole.CommandDSL.Core.AST;
using HOxxConsole.CommandDSL.Core.AST.Nodes;
using HOxxConsole.CommandDSL.Core.Exceptions;
using HOxxConsole.CommandDSL.Helpers;
using HOxxConsole.CommandDSL.Runtime.Exceptions;

namespace HOxxConsole.CommandDSL.Evaluation
{
    public class CommandInterpreter : ICommandEvaluator, ICommandNodeVisitor<ValueTask<object>>
    {
        private ExecutionContext _context;

        private readonly ICommandAccessService _accessService;
        private readonly ICommandRegistry _registry;
        
        public CommandInterpreter(ICommandAccessService accessService, ICommandRegistry registry)
        {
            _accessService = accessService;
            _registry = registry;
        }
        
        #region ICommandEvaluator Implementation
        
        public async ValueTask<object> Execute(RootNode node, ExecutionContext context)
        {
            _context = context;
            
            return await node.Accept(this);
        }
        
        #endregion
        
        #region ICommandNodeVisitor Implementation
        
        public async ValueTask<object> Visit(RootNode node)
        {
            object last = null;
            
            for (var i = 0; i < node.Statements.Count; i++)
            {
                last = await node.Statements[i].Accept(this);
            }
            
            return last;
        }
        
        #endregion
        
        #region ICommandNodeVisitor Implementation (Expressions)
        
        public async ValueTask<object> Visit(BinaryOperationNode node)
        {
            var left = await node.Left.Accept(this);
            var right = await node.Right.Accept(this);
            
            return CommandEvaluationHelper.EvaluateBinaryOperation(left, right, node.Operator);
        }
        
        public ValueTask<object> Visit(GroupNode node)
        {
            throw new NotImplementedException();
        }
        
        public ValueTask<object> Visit(IdentifierNode node)
        {
            return new ValueTask<object>(node.Value);
        }

        public async ValueTask<object> Visit(IndexAccessNode node)
        {
            var primary = await node.Primary.Accept(this);
            var index = await node.IndexExpression.Accept(this);

            if (CommandEvaluationHelper.EvaluateIndexAccess(primary, index, out var result))
                return result;
            
            throw new CommandRuntimeException("Invalid index access");
        }
        
        public async ValueTask<object> Visit(UnaryOperationNode node)
        {
            var operand = await node.Operand.Accept(this);
            
            return CommandEvaluationHelper.EvaluateUnaryOperation(operand, node.Operator);
        }

        public ValueTask<object> Visit(VariableNode node)
        {
            if (_context.Variables.TryGet(node.Name, out var value))
                return new ValueTask<object>(value);

            throw new InvalidOperationException($"Variable '{node.Name}' not found");
        }
        
        #endregion
        
        #region ICommandNodeVisitor Implementation (Literals)
        
        public ValueTask<object> Visit(BooleanLiteralNode node)
        {
            return new ValueTask<object>(node.Value);
        }
        
        public ValueTask<object> Visit(CharLiteralNode node)
        {
            return new ValueTask<object>(node.Value);
        }
        
        public ValueTask<object> Visit(NullLiteralNode node)
        {
            return new ValueTask<object>(null);
        }
        
        public ValueTask<object> Visit(StringLiteralNode node)
        {
            return new ValueTask<object>(node.Value);
        }
        
        public ValueTask<object> Visit<TNumber>(NumericLiteralNode<TNumber> node) 
            where TNumber : struct, IComparable, IComparable<TNumber>, IConvertible, IEquatable<TNumber>, IFormattable
        {
            return new ValueTask<object>(node.Value);
        }
        
        #endregion
        
        #region ICommandNodeVisitor Implementation (Structural)
        
        public async ValueTask<object> Visit(AssignmentNode node)
        {
            var value = await node.Value.Accept(this);
            
            _context.Variables.Set(node.Variable.Name, value);
            return value;
        }

        public async ValueTask<object> Visit(CommandCallNode node)
        {
            if (!_registry.ContainsCommandByName(node.Command))
                throw new CommandNotFoundException($"Command '{node.Command}' not found");
            
            if (!_registry.TryResolveOverload(node, out var overload))
                throw new CommandNotFoundException($"Command '{node.Command}' not found");

            var sig = overload.Signature;

            var args = new List<object>();
            for (var i = 0; i < node.Arguments.Count; i++)
            {
                var argNode = node.Arguments[i];


                // if (argNode is NamedArgumentNode named)
                // {
                //     var arg = await named.Accept(this);
                //     
                //     args.Add(ComplexConvert.ChangeType(arg, /*overload.Signature*/));
                // }
                // else
                // {
                //     
                // }
            }
            
            var result = await overload.InvokeProtectedAsync(_accessService, args);
            
            return _context.LastValue = result;
        }
        
        public ValueTask<object> Visit(DefaultValueNode node)
        {
            // Должно обрабатывать в особом порядке, вычисление типа происходит на этапе подбора сигнатуры
            return new ValueTask<object>(DefaultValueNode.DefaultValue);

            // throw new NotImplementedException("The default value feature is not available in this version");
        }
        
        public async ValueTask<object> Visit(DictionaryNode node)
        {
            var dict = new Dictionary<string, object>();

            foreach (var initNode in node.Elements)
            {
                var key = initNode.Key;
                var value = await initNode.Accept(this);

                if (!dict.TryAdd(key, value))
                    throw new CommandNotFoundException($"Duplicate key '{key}'");
            }
            
            return dict;
        }
        
        public async ValueTask<object> Visit(ListNode node)
        {
            var list = new List<object>();

            foreach (var element in node.Elements)
            {
                var value = await element.Accept(this);
                
                list.Add(value);
            }
            
            return list;
        }

        public ValueTask<object> Visit(NamedArgumentNode node)
        {
            throw new NotImplementedException();
        }

        public async ValueTask<object> Visit(ObjectInitNode node)
        {
            return await node.Value.Accept(this);
        }
        
        public async ValueTask<object> Visit(PipeNode node)
        {
            _context.LastValue = await node.Left.Accept(this);
            
            return await node.Right.Accept(this);
        }
        
        public ValueTask<object> Visit(PlaceholderNode node)
        {
            throw new NotImplementedException("The placeholder feature is not available in this version");
        }

        #endregion
    }
}