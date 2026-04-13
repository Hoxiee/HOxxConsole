using System;
using HOxxConsole.Logging.OnScreen.Conditions;

namespace HOxxConsole.Logging.OnScreen.Builder
{
    public static class IOnScreenMessageBuilderExtensions
    {
        public static IOnScreenMessageBuilder WithDuration(this IOnScreenMessageBuilder builder, float seconds)
        {
            return builder.WithCondition(new TimeBasedCondition(seconds));
        }

        public static IOnScreenMessageBuilder WithPredicate(this IOnScreenMessageBuilder builder, Func<bool> predicate)
        {
            return builder.WithCondition(new PredicateBasedCondition(predicate));
        }
    }
}