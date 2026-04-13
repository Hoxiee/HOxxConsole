namespace HOxxConsole.Commands.Suggestions
{
    public struct CommandSuggestion
    {
        public string Suggestion;
        public int ArgumentIndex;
        public bool IsBestMatch;
        
        public CommandSuggestion(string suggestion, int argumentIndex, bool isBestMatch = false)
        {
            Suggestion = suggestion;
            ArgumentIndex = argumentIndex;
            IsBestMatch = isBestMatch;
        }
    }
}