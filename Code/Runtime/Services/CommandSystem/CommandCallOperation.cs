using UnityEngine;

namespace HOxxConsole.Commands
{
    public class CommandCallOperation : YieldInstruction
    {
        public bool IsDone { get; internal set; }
        public bool IsSuccess { get; internal set; }
        public string Output { get; internal set; }
        
        public CommandCallOperation()
        {
        }
        
        public CommandCallOperation(string output)
        {
            Output = output;
        }
        
        public CommandCallOperation(bool isDone, bool isSuccess, string output)
        {
            IsDone = isDone;
            IsSuccess = isSuccess;
            Output = output;
        }

        public override string ToString() => IsDone ? "" : IsSuccess ? "Success" : "Failure";
        
        public static CommandCallOperation Ok(string output = null) => new(true, true, output);
        public static CommandCallOperation Fail(string output) => new(true, true, output);
    }
}