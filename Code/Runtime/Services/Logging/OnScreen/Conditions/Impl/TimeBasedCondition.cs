using UnityEngine;

namespace HOxxConsole.Logging.OnScreen.Conditions
{
    public sealed class TimeBasedCondition : IMessageDisplayCondition
    {
        private readonly float _endTime;
        
        public TimeBasedCondition(float duration)
        {
            _endTime = Time.realtimeSinceStartup + duration;
        }
        
        public bool ShouldDisplay() => Time.realtimeSinceStartup <= _endTime;
    }
}