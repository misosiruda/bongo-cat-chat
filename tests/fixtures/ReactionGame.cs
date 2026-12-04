// Synthetic method names and routing for the shipped reaction specification.
// No game assembly, code, assets or calls are used.
namespace BongoCat {
    public class SteamItemRuntime {
        public bool IsEmote { get { return true; } }
        public bool IsConsumable { get { return false; } }
    }
    namespace Multiplayer {
        public class SteamMultiplayer {
            public class LobbyMessage { public int Channel; public string Message; }
            public static int SendEmote(int item) { return item; }
#if TARGET
            public static string SendSnowball(int item, ulong target) {
#if CHANGE_TARGET
                return item + "/" + target;
#else
                return item + ":" + target;
#endif
            }
#endif
#if COORDINATES
            public static string SendSnowball(int item, float x, float y) {
#if CHANGE_COORDINATES
                return item + ":" + y + ":" + x;
#else
                return item + ":" + x + ":" + y;
#endif
            }
#endif
            public static int OnLobbyChatMsg(int channel) {
                switch (channel) {
                    case 2: return 20;
                    case 3: return 30;
                    case 4: return 40;
                    case 5: return 50;
#if CURRENT_RECEIVER
                    case 6: return 61;
#else
                    case 6: return 60;
#endif
                    default: return 0;
                }
            }
        }
    }
}
