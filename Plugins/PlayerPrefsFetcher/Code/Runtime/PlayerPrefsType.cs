namespace HoxCore.PlayerPrefsFetcher
{
    public enum PlayerPrefsType
    {
        Invalid,
        String,
        Float,
        Int,
    }
    
    public static class PlayerPrefsTypeExtensions
    {
        public static string ToString(this PlayerPrefsType type)
        {
            return type switch
            {
                PlayerPrefsType.String => "String",
                PlayerPrefsType.Float => "Float",
                PlayerPrefsType.Int => "Int",
                _ => "Invalid",
            };
        }
    }
}