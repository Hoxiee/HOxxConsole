using System.Threading.Tasks;

namespace HOxxConsole.CommandDSL.Command.Handler
{
    public interface ICommandHandler
    {
        ValueTask<object> InvokeAsync(params object[] args);
    }
}