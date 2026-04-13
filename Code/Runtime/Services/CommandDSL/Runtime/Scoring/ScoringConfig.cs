namespace HOxxConsole.CommandDSL.Scoring
{
    public sealed class ScoringConfig
    {
        // === Argument count ===
        public int ScoreExactArgCount { get; set; } = 6;
        public int ScoreMissingArgs { get; set; } = -12;
        public int ScoreExtraArgs { get; set; } = -8;

        // === Named arguments ===
        public int ScoreNamedExactName { get; set; } = 3;
        public int ScoreNamedCaseInsensitive { get; set; } = 1;
        public int ScoreNamedAlias { get; set; } = 2;
        public int ScoreNamedUnknown { get; set; } = -15;
        public int ScoreNamedDuplicated { get; set; } = -20;

        // === Types / conversions ===
        public int ScoreExactType { get; set; } = 8;
        public int ScoreImplicitNumeric { get; set; } = 4;
        public int ScoreEnumNumeric { get; set; } = 3;
        public int ScoreBoxing { get; set; } = 2;
        public int ScoreStringFromPrimitive { get; set; } = 2;
        public int ScorePrimitiveFromString { get; set; } = -6;
        public int ScoreBooleanFromPrimitive { get; set; } = -8;
        public int ScoreLossyNumeric { get; set; } = -10;
        public int ScoreBroadObject { get; set; } = -12;
        public int ScoreIncompatible { get; set; } = -30;

        // === Nullability ===
        public int ScoreNullToRef { get; set; } = 2;
        public int ScoreNullToNullable { get; set; } = 2;
        public int ScoreNullToNonNullableValueType { get; set; } = -100; // фактически фатально

        // === Optional/params ===
        public int ScoreOptionalUsed { get; set; } = -3;
        public int ScoreParamsUsedEmpty { get; set; } = -4;
        public int ScoreParamsPerElementOverhead { get; set; } = -1; // поверх типизации элемента

        // === Tie-breaker: signature specificity ===
        public int ScoreSignatureSpecificityWeight { get; set; } = 1;
        
        public static readonly ScoringConfig Default = new();
    }
}