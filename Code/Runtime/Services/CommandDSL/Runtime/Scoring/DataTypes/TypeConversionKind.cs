using HOxxConsole.CommandDSL.Scoring;

namespace HOxxConsole.CommandDSL.Scoring
{
    public enum TypeConversionKind
    {
        Exact,
        ImplicitNumeric,
        LossyNumeric,
        EnumNumeric,
        Boxing,
        StringFromPrimitive,
        PrimitiveFromString,
        BooleanFromPrimitive,
        NullToRef,
        NullToNullable,
        NullToNonNullableValueType,
        BroadObject,
        Incompatible,
        Unknown,
    }
    
    public static class TypeConversionKindExtensions
    {
        public static int ToScore(this TypeConversionKind kind, ScoringConfig config)
        {
            return kind switch
            {
                TypeConversionKind.Exact => config.ScoreExactType,
                TypeConversionKind.ImplicitNumeric => config.ScoreImplicitNumeric,
                TypeConversionKind.LossyNumeric => config.ScoreLossyNumeric,
                TypeConversionKind.EnumNumeric => config.ScoreEnumNumeric,
                TypeConversionKind.Boxing => config.ScoreBoxing,
                TypeConversionKind.StringFromPrimitive => config.ScoreStringFromPrimitive,
                TypeConversionKind.PrimitiveFromString => config.ScorePrimitiveFromString,
                TypeConversionKind.BooleanFromPrimitive => config.ScoreBooleanFromPrimitive,
                TypeConversionKind.NullToRef => config.ScoreNullToRef,
                TypeConversionKind.NullToNullable => config.ScoreNullToNullable,
                TypeConversionKind.NullToNonNullableValueType => config.ScoreNullToNonNullableValueType,
                TypeConversionKind.BroadObject => config.ScoreBroadObject,
                _ => config.ScoreIncompatible,
            };
        }
    }
}