using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HOxxConsole.CommandDSL.Command;
using HOxxConsole.CommandDSL.Command.Signature;
using HOxxConsole.CommandDSL.Core.AST.Nodes;
using HOxxConsole.CommandDSL.Scoring.Rules;

namespace HOxxConsole.CommandDSL.Scoring.Matcher
{
    public sealed class CommandOverloadMatcher : ICommandOverloadMatcher
    {
        private readonly IReadOnlyList<IScoreRule> _rules;
        private readonly ScoringConfig _config;
        private readonly bool _writeLog;
        
        public CommandOverloadMatcher(ScoringConfig config = null, 
            IReadOnlyList<IScoreRule> rules = null, 
            bool writeLog = true)
        {
            _config = config ?? ScoringConfig.Default;
            _rules = rules ?? CreateDefaultRules();
            _writeLog = writeLog;
        }
        
        public OverloadMatchResult Evaluate(IEnumerable<CommandEntry> candidates, CommandCallNode call)
        {
            var results = new List<ScoreResult>(16);
            ScoreResult best = null;
            
            foreach (var candidate in candidates)
            {
                var context = new ScoreContext(call, candidate, _config);
                var result = new ScoreResult(candidate, _writeLog);

                for (var i = 0; i < _rules.Count; i++)
                {
                    _rules[i].Evaluate(context, result);
                }

                var specificity = SignatureSpecificity(candidate.Signature);
                var bonus = specificity * _config.ScoreSignatureSpecificityWeight;
                
                if (bonus != 0)
                {
                    result.AddScore(bonus, $"Signature specificity bonus: {specificity.ToString()}*{_config.ScoreSignatureSpecificityWeight.ToString()}");
                }
                
                results.Add(result);
                
                if (best == null ||
                    result.Score > best.Score ||
                    (result.Score == best.Score && PreferNarrower(candidate, best.Candidate)))
                {
                    best = result;
                }
            }
            
            return new OverloadMatchResult(best, results);
        }

        #region Helpers

        internal static bool PreferNarrower(CommandEntry a, CommandEntry b)
        {
            if (a == null) return false;
            if (b == null) return true;
            
            var sa = a.Signature;
            var sb = b.Signature;
            
            if (sa.OptionalArgumentCount != sb.OptionalArgumentCount)
                return sa.OptionalArgumentCount < sb.OptionalArgumentCount;
            
            var aHasParams = sa.Arguments.Length > 0 && sa.Arguments[^1].IsParams;
            var bHasParams = sb.Arguments.Length > 0 && sb.Arguments[^1].IsParams;
            
            if (aHasParams != bHasParams)
                return !aHasParams;
            
            var saSpec = SignatureSpecificity(sa);
            var sbSpec = SignatureSpecificity(sb);
            
            if (saSpec != sbSpec) 
                return saSpec > sbSpec;
            
            if (sa.ArgumentCount != sb.ArgumentCount)
                return sa.ArgumentCount < sb.ArgumentCount;
            
            return false;
        }

        [MethodImpl(256)]
        internal static int SignatureSpecificity(CommandSignature signature)
        {
            return signature.Arguments
                .Aggregate(0, (current, a) => current + TypeSpecificityScore(a.Type));
        }

        [MethodImpl(256)]
        internal static int TypeSpecificityScore(Type t)
        {
            if (t == typeof(object)) return 0;
            if (t.IsInterface) return 1;
            if (t.IsPrimitive || t == typeof(string) || t.IsEnum) return 5;
            if (t.IsArray) return 3;
            if (t.IsGenericType && typeof(IEnumerable).IsAssignableFrom(t)) return 3;
            return 10;
        }

        [MethodImpl(256)]
        internal static IReadOnlyList<IScoreRule> CreateDefaultRules() => new IScoreRule[]
        {
            new ArgumentCountRule(),
            new NamedArgumentsRule(),
            new TypeMatchingRule(),
            new OptionalAndParamsRule(),
        };

        #endregion
    }
}