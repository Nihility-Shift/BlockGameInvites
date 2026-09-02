using BepInEx.Configuration;

namespace BlockGameInvites
{
    internal class Config
    {
        public static ConfigEntry<bool> BlockInvites;
        internal static void Load(BepinPlugin plugin)
        {
            BlockInvites = plugin.Config.Bind("General", "BlockInvites", false, "");
        }
}
