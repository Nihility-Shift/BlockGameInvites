using VoidManager.CustomGUI;
using static UnityEngine.GUILayout;

namespace BlockGameInvites
{
    internal class GUI : ModSettingsMenu
    {
        public override string Name()
        {
            return MyPluginInfo.USERS_PLUGIN_NAME;
        }

        public override void Draw()
        {
            string text = Configs.BlockInvites.Value ? "User Invites Blocked" : "User Invites Allowed";
            if (Button(text))
            {
                Configs.BlockInvites.Value = !Configs.BlockInvites.Value;
            }
        }
    }
}
