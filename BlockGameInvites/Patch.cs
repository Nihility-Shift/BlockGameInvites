using HarmonyLib;
using PlatformAbstractionLayer;

namespace BlockGameInvites
{
    [HarmonyPatch(typeof(PlatformService), "OnLobbyInvite")]
    internal class Patch
    {
        static bool Prefix(UserID userID, string platformLobbyID)
        {
            if (Configs.BlockInvites.Value)
            {
                BepinPlugin.Log.LogInfo($"Blocking invite from {userID.Value}");
                return false;
            }
            return true;
        }
    }
}
