namespace HOxxConsole.CommandDSL
{
    public enum HideMode
    {
        /// <summary> Hides only if this command is not accessible </summary>
        HideWhenNoAccess,
        /// <summary> Always hides, even if there is a suitable access level </summary>
        HideCompletely,
        /// <summary> Never hides, even if it cannot be used with the current access level </summary>
        NeverHide,
    }
}