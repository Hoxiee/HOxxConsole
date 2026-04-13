namespace HoxCore.PlayerPrefsFetcher
{
    public interface IPlayerPrefsFetcher
    {
        public PlayerPrefsEntry[] Retrieve();
    }
}