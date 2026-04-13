using System.Collections.Generic;

namespace HOxxConsole.CommandDSL.Evaluation
{
    public class VariableScope
    {
        private readonly Dictionary<string, object> _variables = new();
        
        public void Set(string name, object value)
        {
            _variables[name] = value;
        }
        
        public bool TryGet(string name, out object value)
        {
            return _variables.TryGetValue(name, out value);
        }
        
        public void Clear()
        {
            _variables.Clear();
        }
    }
}