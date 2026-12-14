// Synthetic method names and routing for the shipped reaction specification.
// No game assembly, code, assets or calls are used.
namespace BongoCat {
    public class SteamItemRuntime {
        public int IconToken;
        public SteamItemRuntime() {
#if CHANGE_ITEM_CONSTRUCTOR
            IconToken = 2;
#else
            IconToken = 1;
#endif
        }
        static bool IsKind(int kind) {
#if CHANGE_TAG_HELPER
            return kind == 2;
#else
            return kind == 1;
#endif
        }
        public bool IsEmote { get {
#if CHANGE_EMOTE_TYPE
            return IsKind(2);
#else
            return IsKind(1);
#endif
        } }
        public bool IsConsumable { get {
#if CHANGE_CONSUMABLE_TYPE
            return IsKind(1);
#else
            return IsKind(2);
#endif
        } }
    }
    namespace Multiplayer {
        public class SteamMultiplayer {
            public class LobbyMessage { public int Channel; public string Message; }
            public static int SendEmote(int item) {
#if CHANGE_EMOTE_SENDER
                return item + 1;
#else
                return item;
#endif
            }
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
