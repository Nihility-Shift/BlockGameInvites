using BepInEx.Configuration;

namespace BlockGameInvites
{
    public class Configs
    {
        public static ConfigEntry<bool> BlockInvites;
        public static void Load(BepinPlugin plugin)
        {
            BlockInvites = plugin.Config.Bind("General", "BlockInvites", true, "");
        }
    }
}
