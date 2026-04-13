using System;

namespace HOxxConsole.Logging.OnScreen.Conditions
{
    public sealed class PredicateBasedCondition : IMessageDisplayCondition
    {
        private readonly Func<bool> _predicate;
        
        public PredicateBasedCondition(Func<bool> predicate)
        {
            _predicate = predicate;
        }
        
        public bool ShouldDisplay() => _predicate.Invoke();
    }
}