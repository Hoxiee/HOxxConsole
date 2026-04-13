using HOxxConsole.CommandDSL.Core.AST.Nodes;
using HOxxConsole.CommandDSL.Core.Exceptions;
using HOxxConsole.CommandDSL.Core.Pipeline.Lexer;
using HOxxConsole.CommandDSL.Core.Pipeline.Parser;
using HOxxConsole.CommandDSL.Core.Utility;
using NUnit.Framework;
using UnityEngine;

namespace HOxxConsole.CommandDSL.Tests
{
    public class CommandParserTests
    {
        private static readonly CommandAstPrinter _printer;
        
        static CommandParserTests()
        {
            _printer = new CommandAstPrinter();
        }
        
        #region Helpers

        private static (RootNode Node, string Code) Ast(string code)
        {
            var tokens = CommandLexer.Tokenize(code);
            var root = CommandParser.Parse(tokens, code);
            
            return (root, _printer.Print(root).Trim());
        }

        private static void AssertAndLog(string code, string expected)
        {
            var ast = Ast(code);
            var actualColored = _printer.Print(ast.Node, CommandAstPrinter.Settings.Colored);
            
            Log(code, expected, actualColored);
            Assert.AreEqual(expected, ast.Code);
        }

        private static void Log(string code, string expected, string actual)
        {
            Debug.Log(
                $"code: <color=orange>{code}</color>\n\n" +
                $"EXPECTED: \n{expected}\n\n" +
                $"ACTUAL: \n{actual}"
            );
        }

        #endregion
        
        [Test]
        public void Test_ABOBA()
        {
            const string code = "$a = (1 + 2) * 3; $a | bebra";
            var expected = @"
└── Root".Trim();

            AssertAndLog(code, expected);
        }
        
        [Test]
        public void Test_AssignmentWithPipe()
        {
            const string code = "$x = (foo 1 2) | bar";
            var expected = @"
└── Root
    └── Assignment
        ├── Variable(x)
        └── Pipe
            ├── CommandCall(foo)
            │   ├── Literal<Numeric: Int32>(1)
            │   └── Literal<Numeric: Int32>(2)
            └── CommandCall(bar)".Trim();
            
            AssertAndLog(code, expected);
        }
        
        [Test]
        public void Test_ListParsing()
        {
            const string code = "[1, 2, 3]";
            var expected = @"
└── Root
    └── List[3]
        ├── Literal<Numeric: Int32>(1)
        ├── Literal<Numeric: Int32>(2)
        └── Literal<Numeric: Int32>(3)".Trim();
            
            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_DictionaryParsing()
        {
            const string code = "{ key1: 42, key2: true }";
            var expected = @"
└── Root
    └── Dictionary[2]
        ├── ObjectInit(key1)
        │   └── Literal<Numeric: Int32>(42)
        └── ObjectInit(key2)
            └── Literal<Boolean>(true)".Trim();

            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_ComplexExpression()
        {
            const string code = "$a = (1 + 2) * 3";
            var expected = @"
└── Root
    └── Assignment
        ├── Variable(a)
        └── Binary(Multiply)
            ├── Binary(Plus)
            │   ├── Literal<Numeric: Int32>(1)
            │   └── Literal<Numeric: Int32>(2)
            └── Literal<Numeric: Int32>(3)".Trim();
            
            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_NamedArgumentFunction()
        {
            const string code = "spawn position: [1,2] speed: 5b";
            var expected = @"
└── Root
    └── CommandCall(spawn)
        ├── NamedArg(position)
        │   └── List[2]
        │       ├── Literal<Numeric: Int32>(1)
        │       └── Literal<Numeric: Int32>(2)
        └── NamedArg(speed)
            └── Literal<Numeric: Byte>(5)".Trim();
            
            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_UnaryOperators()
        {
            const string code = "-1 + +2";
            var expected = @"
└── Root
    └── Binary(Plus)
        ├── Unary(Minus)
        │   └── Literal<Numeric: Int32>(1)
        └── Unary(Plus)
            └── Literal<Numeric: Int32>(2)".Trim();

            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_PipeChain()
        {
            const string code = "a | b | c";
            var expected = @"
└── Root
    └── Pipe
        ├── Pipe
        │   ├── CommandCall(a)
        │   └── CommandCall(b)
        └── CommandCall(c)".Trim();
            
            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_IndexAccess()
        {
            const string code = "print list[1 + 2]";
            var expected = @"
└── Root
    └── CommandCall(print)
        └── IndexAccess
            ├── Identifier(list)
            └── Binary(Plus)
                ├── Literal<Numeric: Int32>(1)
                └── Literal<Numeric: Int32>(2)".Trim();

            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_NestedPrecedence()
        {
            const string code = "1 + 2 * 3";
            var expected = @"
└── Root
    └── Binary(Plus)
        ├── Literal<Numeric: Int32>(1)
        └── Binary(Multiply)
            ├── Literal<Numeric: Int32>(2)
            └── Literal<Numeric: Int32>(3)".Trim();

            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_Literals()
        {
            const string code = "null true false 'x'";
            var expected = @"
└── Root
    ├── Literal<Null>(null)
    ├── Literal<Boolean>(true)
    ├── Literal<Boolean>(false)
    └── Literal('x')".Trim();

            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_NestedStructures()
        {
            const string code = "{ a: [1, { b: 2 }] }";
            var expected = @"
└── Root
    └── Dictionary[1]
        └── ObjectInit(a)
            └── List[2]
                ├── Literal<Numeric: Int32>(1)
                └── Dictionary[1]
                    └── ObjectInit(b)
                        └── Literal<Numeric: Int32>(2)".Trim();

            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_CommandCall_NoParentheses()
        {
            const string code = "doThing 123 true";
            var expected = @"
└── Root
    └── CommandCall(doThing)
        ├── Literal<Numeric: Int32>(123)
        └── Literal<Boolean>(true)".Trim();

            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_MultipleStatements()
        {
            const string code = "$a = 1; $b = 2; $c = a + b";
            var expected = @"
└── Root
    ├── Assignment
    │   ├── Variable(a)
    │   └── Literal<Numeric: Int32>(1)
    ├── Assignment
    │   ├── Variable(b)
    │   └── Literal<Numeric: Int32>(2)
    └── Assignment
        ├── Variable(c)
        └── Binary(Plus)
            ├── Identifier(a)
            └── Identifier(b)".Trim();

            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_NestedCommands()
        {
            const string code = "spawn (get_position (find_player \"Enemy\"))";
            var expected = @"
└── Root
    └── CommandCall(spawn)
        └── CommandCall(get_position)
            └── CommandCall(find_player)
                └── Literal<String>(""Enemy"")".Trim();
            
            AssertAndLog(code, expected);
        }
        
        [Test]
        public void Test_NestedCommandCall_With_Group()
        {
            const string code = "teleport (get_player_by_id 1) (1, 2, 3)";
            var expected = @"
└── Root
    └── CommandCall(teleport)
        ├── CommandCall(get_player_by_id)
        │   └── Literal<Numeric: Int32>(1)
        └── Group[3]
            ├── Literal<Numeric: Int32>(1)
            ├── Literal<Numeric: Int32>(2)
            └── Literal<Numeric: Int32>(3)".Trim();

            AssertAndLog(code, expected);
        }
        
        [Test]
        public void Test_Group_As_Argument()
        {
            const string code = "teleport (1, 2, 3)";
            var expected = @"
└── Root
    └── CommandCall(teleport)
        └── Group[3]
            ├── Literal<Numeric: Int32>(1)
            ├── Literal<Numeric: Int32>(2)
            └── Literal<Numeric: Int32>(3)".Trim();
            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_Deep_Nested_CommandCall()
        {
            const string code = "a (b (c (d 1)))";
            var expected = @"
└── Root
    └── CommandCall(a)
        └── CommandCall(b)
            └── CommandCall(c)
                └── CommandCall(d)
                    └── Literal<Numeric: Int32>(1)".Trim();
            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_Command_With_ExpressionArguments()
        {
            const string code = "spawn 1+2 3*4";
            var expected = @"
└── Root
    └── CommandCall(spawn)
        ├── Binary(Plus)
        │   ├── Literal<Numeric: Int32>(1)
        │   └── Literal<Numeric: Int32>(2)
        └── Binary(Multiply)
            ├── Literal<Numeric: Int32>(3)
            └── Literal<Numeric: Int32>(4)".Trim();
            AssertAndLog(code, expected);
        }
        
        [Test]
        public void Test_Pipe_With_Group()
        {
            const string code = "$v = (1, 2, 3) | to_vector | teleport";
            var expected = @"
└── Root
    └── Assignment
        ├── Variable(v)
        └── Pipe
            ├── Pipe
            │   ├── Group[3]
            │   │   ├── Literal<Numeric: Int32>(1)
            │   │   ├── Literal<Numeric: Int32>(2)
            │   │   └── Literal<Numeric: Int32>(3)
            │   └── CommandCall(to_vector)
            └── CommandCall(teleport)".Trim();
            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_Command_With_EmptyGroup()
        {
            const string code = "noop ()";
            var expected = @"
└── Root
    └── CommandCall(noop)
        └── Group[0]".Trim();
            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_Group_With_Expression()
        {
            const string code = "$a = 10";
            var expected = @"
└── Root
    └── Assignment
        ├── Variable(a)
        └── Literal<Numeric: Int32>(10)".Trim();
            AssertAndLog(code, expected);
        }
        
        [Test]
        public void Test_DeepComplexCommand()
        {
            const string code = @"
$result = (load_data ""player_stats.json"")
    | filter key: ""score"" threshold: 100
    | map func: (multiply x 2)
    | to_list
    | print (format ""Results:"")
    | save target: ""output.txt"" meta: { date: ""2025-06-28"", success: true }";

            var expected = @"
└── Root
    └── Assignment
        ├── Variable(result)
        └── Pipe
            ├── Pipe
            │   ├── Pipe
            │   │   ├── Pipe
            │   │   │   ├── Pipe
            │   │   │   │   ├── CommandCall(load_data)
            │   │   │   │   │   └── Literal<String>(""player_stats.json"")
            │   │   │   │   └── CommandCall(filter)
            │   │   │   │       ├── NamedArg(key)
            │   │   │   │       │   └── Literal<String>(""score"")
            │   │   │   │       └── NamedArg(threshold)
            │   │   │   │           └── Literal<Numeric: Int32>(100)
            │   │   │   └── CommandCall(map)
            │   │   │       └── NamedArg(func)
            │   │   │           └── CommandCall(multiply)
            │   │   │               ├── Identifier(x)
            │   │   │               └── Literal<Numeric: Int32>(2)
            │   │   └── CommandCall(to_list)
            │   └── CommandCall(print)
            │       └── CommandCall(format)
            │           └── Literal<String>(""Results:"")
            └── CommandCall(save)
                ├── NamedArg(target)
                │   └── Literal<String>(""output.txt"")
                └── NamedArg(meta)
                    └── Dictionary[2]
                        ├── ObjectInit(date)
                        │   └── Literal<String>(""2025-06-28"")
                        └── ObjectInit(success)
                            └── Literal<Boolean>(true)".Trim();

            AssertAndLog(code, expected);
        }

        [Test]
        public void Test_UnexpectedToken_Throws()
        {
            const string code = "1 +";

            var ex = Assert.Throws<CommandParseException>(() => Ast(code));
            Assert.IsTrue(ex.Message.Contains("Unexpected end"));
        }
    }
}