using System.IO;
using System.Threading;

namespace HOxxConsole.CommandDSL.Evaluation
{
    public sealed class ExecutionContext
    {
        public VariableScope Variables { get; } = new();
        
        public TextWriter Output { get; }
        public object LastValue { get; set; }
        public CancellationToken CancellationToken { get; set; }
        
        public void Write(object value) 
            => Output.Write(value);
        
        public void WriteLine(object value) 
            => Output.WriteLine(value);
    }
}