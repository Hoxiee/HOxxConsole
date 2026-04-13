using System.Collections.Generic;
using HOxxConsole.CommandDSL.Core.AST;
using HOxxConsole.CommandDSL.Core.Exceptions;
using HOxxConsole.CommandDSL.Core.Pipeline.Lexer;

namespace HOxxConsole.CommandDSL.Core.Pipeline.Parser
{
    public sealed class CommandParserContext
    {
        private readonly IReadOnlyList<CommandToken> _tokens;
        private readonly string _source;
        private int _index;

        public CommandParserContext(IReadOnlyList<CommandToken> tokens, string source)
        {
            _tokens = tokens;
            _source = source;
        }

        public CommandToken Peek()
        {
            return _index >= _tokens.Count ? default : _tokens[_index];
        }

        public CommandToken Next()
        {
            return _index >= _tokens.Count ? default : _tokens[_index++];
        }

        public CommandToken LookAhead(int offset)
        {
            var index = _index + offset;

            return index >= _tokens.Count ? default : _tokens[index];
        }

        public bool Check(CommandTokenType type)
        {
            return Peek().Type == type;
        }

        public bool Match(CommandTokenType tokenType)
        {
            if (!Check(tokenType)) return false;

            _index++;

            return true;
        }

        public void Expect(CommandTokenType tokenType)
        {
            if (Match(tokenType)) return;

            var current = Peek();

            throw new CommandParseException(
                $"Expected '{tokenType}', got '{current.Type}' at position {current.Position}", current.Position);
        }

        public CommandToken Consume(CommandTokenType type)
        {
            var token = Peek();

            Expect(type);

            return token;
        }

        public bool IsAtEnd()
        {
            return Check(CommandTokenType.EndOfCommand) || _index >= _tokens.Count;
        }

        public string GetSpan(int start, int end)
        {
            if (start < 0 || end > _source.Length || start > end)
                return null;

            return _source.Substring(start, end - start);
        }

        public string GetSpan(CommandNode left, CommandNode right)
        {
            var start = left.Position;
            var end = right.Position + right.Span.Length;

            return GetSpan(start, end);
        }

        public string GetSpan(CommandToken left, CommandToken right)
        {
            var start = left.Position;
            var end = right.Position + right.Text.Length;

            return GetSpan(start, end);
        }

        public string GetSpan(IReadOnlyList<CommandNode> nodes)
        {
            var start = nodes[0].Position;
            var end = nodes[^1].Position + nodes[^1].Span.Length;

            return GetSpan(start, end);
        }
    }
}