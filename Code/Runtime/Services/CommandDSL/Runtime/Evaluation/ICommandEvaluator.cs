using System.Threading.Tasks;
using HOxxConsole.CommandDSL.Core.AST.Nodes;

namespace HOxxConsole.CommandDSL.Evaluation
{
    public interface ICommandEvaluator
    {
        ValueTask<object> Execute(RootNode node, ExecutionContext context);
    }
}