namespace TemplateMod
{
    /// <summary>
    ///     Mod entry point.
    /// </summary>
    public static class ModEntry
    {
        /// <summary>
        ///     Called when the mod is loaded.
        /// </summary>
        public static void Initialize()
        {
            ModLogger.Log("Mod initialized.");
        }

        /// <summary>
        ///     Called when the mod is unloaded.
        /// </summary>
        public static void Uninitialize()
        {
            ModLogger.Log("Mod uninitialized.");
        }
    }
}