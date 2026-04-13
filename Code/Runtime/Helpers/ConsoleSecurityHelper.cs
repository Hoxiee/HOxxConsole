namespace HOxxConsole.Helpers
{
    internal static class ConsoleSecurityHelper
    {
        public static string GetTokenFromCredentials(string id, string password)
        {
            var hasId = !string.IsNullOrEmpty(id);
            var hasPassword = !string.IsNullOrEmpty(password);
            
            return hasId switch
            {
                true when hasPassword => $"{id}:{password}",
                true => id,
                false when hasPassword => password,
                _ => null
            };
        }

        public static bool HasSavedSessionToken()
        {
            return false;
        }
        
        public static string GetSavedSessionToken()
        {
            throw new System.NotImplementedException();
        }
    }
}