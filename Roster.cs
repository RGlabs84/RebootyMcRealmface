using System.Collections.Generic;
using Splatform;

namespace RebootyMcRealmface
{
    internal readonly struct Person
    {
        internal readonly string Name, Platform;
        internal Person(string name, string platform) { Name = name; Platform = platform; }
    }

    /// <summary>
    /// Who is on the server. Every ready peer counts, the dead and the loading too: ZNet.UpdatePlayerList adds every IsReady()
    /// peer (decompile ZNet.cs:2464-2520), which is the right count for "is anyone here" (Wonderland's character-ZDO roster
    /// misses a player lying dead). The platform label is Wonderland's PeerPlatform (SERVER SIDE ONLY\Wonderland\Core\Data\
    /// PeerPlatform.cs), copied: the socket's host name is the PlatformUserID; over Steamworks it is a bare Steam64.
    /// </summary>
    internal static class Roster
    {
        internal static List<Person> Now()
        {
            var list = new List<Person>();
            if (ZNet.instance == null)
            {
                return list;
            }
            foreach (ZNetPeer peer in ZNet.instance.GetPeers())
            {
                if (peer == null || !peer.IsReady())
                {
                    continue;
                }
                string name = peer.m_playerName;
                if (string.IsNullOrEmpty(name) || name == "Stranger" || name == "...")
                {
                    name = "(joining)"; // the placeholder names of a peer still loading (PLAYER-IDENTITY-FACTS.md section 5)
                }
                list.Add(new Person(name, Label(peer)));
            }
            return list;
        }

        private static string Label(ZNetPeer peer)
        {
            if (peer.m_socket == null || ZNet.instance == null)
            {
                return "";
            }
            PlatformUserID id;
            switch (ZNet.m_onlineBackend)
            {
                case OnlineBackendType.Steamworks:
                    id = new PlatformUserID(ZNet.instance.m_steamPlatform, peer.m_socket.GetHostName());
                    break;
                case OnlineBackendType.PlayFab:
                    if (!PlatformUserID.TryParse(peer.m_socket.GetHostName(), out id)) return "";
                    break;
                default:
                    return "";
            }
            if (!id.m_platform.IsValid)
            {
                return "";
            }
            switch (id.m_platform.ToString())
            {
                case "Steam": return "PC";
                case "Xbox": return "Xbox";
                case "PlayStation": return "PlayStation";
                case "Nintendo": return "Switch 2";
                default: return id.m_platform.ToString();
            }
        }
    }
}
