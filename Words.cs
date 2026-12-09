using System.Collections.Generic;

namespace RebootyMcRealmface
{
    /// <summary>
    /// The in-game words, 9L style: English is the source, plus the studio's nine (libs-Tools IMPLEMENTATIONS\9L-LOCALIZATION.md).
    /// A server-only mod cannot use the client's language: the message travels as text and the server cannot learn a player's
    /// language, so the admin picks one (owner, 2026-12-08: "Server language setting"). The nine are machine translations,
    /// labelled so in the README and CHANGELOG until a native speaker corrects them. The admin's own text (Settings, 4 - Messages)
    /// wins over all of them.
    /// </summary>
    internal static class Words
    {
        internal enum Language { English, German, French, Spanish, Portuguese_Brazilian, Russian, Polish, Chinese, Korean, Japanese }

        internal enum Key { WarnMinutes, WarnOneMinute, RestartingNow }

        private static readonly Dictionary<Language, string[]> Table = new Dictionary<Language, string[]>
        {
            [Language.English] = new[] { "Server restart in {0} minutes.", "Server restart in 1 minute. Find a safe spot!", "Server restarting now. The world is saved. Back in a moment!" },
            [Language.German] = new[] { "Server-Neustart in {0} Minuten.", "Server-Neustart in 1 Minute. Such dir einen sicheren Ort!", "Der Server startet jetzt neu. Die Welt ist gespeichert. Gleich geht es weiter!" },
            [Language.French] = new[] { "Redémarrage du serveur dans {0} minutes.", "Redémarrage du serveur dans 1 minute. Mettez-vous à l'abri !", "Le serveur redémarre maintenant. Le monde est sauvegardé. À tout de suite !" },
            [Language.Spanish] = new[] { "Reinicio del servidor en {0} minutos.", "Reinicio del servidor en 1 minuto. ¡Busca un lugar seguro!", "El servidor se reinicia ahora. El mundo está guardado. ¡Volvemos enseguida!" },
            [Language.Portuguese_Brazilian] = new[] { "Reinício do servidor em {0} minutos.", "Reinício do servidor em 1 minuto. Procure um lugar seguro!", "O servidor está reiniciando agora. O mundo foi salvo. Voltamos já!" },
            [Language.Russian] = new[] { "Перезапуск сервера через {0} мин.", "Перезапуск сервера через 1 минуту. Найдите безопасное место!", "Сервер перезапускается. Мир сохранён. Скоро вернёмся!" },
            [Language.Polish] = new[] { "Restart serwera za {0} min.", "Restart serwera za 1 minutę. Znajdź bezpieczne miejsce!", "Serwer uruchamia się ponownie. Świat jest zapisany. Zaraz wracamy!" },
            [Language.Chinese] = new[] { "服务器将在 {0} 分钟后重启。", "服务器将在 1 分钟后重启。请找个安全的地方！", "服务器正在重启。世界已保存。马上回来！" },
            [Language.Korean] = new[] { "{0}분 후 서버가 재시작됩니다.", "1분 후 서버가 재시작됩니다. 안전한 곳으로 이동하세요!", "서버를 지금 재시작합니다. 월드가 저장되었습니다. 곧 돌아옵니다!" },
            [Language.Japanese] = new[] { "{0}分後にサーバーを再起動します。", "1分後にサーバーを再起動します。安全な場所へ移動してください！", "サーバーを再起動します。ワールドは保存されました。すぐに戻ります！" },
        };

        internal static string Get(Key key, int minutes = 0)
        {
            string own = key switch
            {
                Key.WarnMinutes => Settings.TextWarnMinutes.Value,
                Key.WarnOneMinute => Settings.TextWarnOneMinute.Value,
                _ => Settings.TextRestartingNow.Value,
            };
            string text = !string.IsNullOrWhiteSpace(own) ? own
                : (Table.TryGetValue(Settings.WarningLanguage.Value, out string[] row) ? row : Table[Language.English])[(int)key];
            try { return string.Format(text, minutes); }
            catch (System.FormatException) { return text; } // an admin's text with a stray brace is shown as written
        }

        /// <summary>Center banner to every player: the routed "ShowMessage" RPC vanilla's MessageHud registers (decompile
        /// MessageHud.cs:111, MessageAll at :146-149), sent to Everybody (0L); the same call ExpandWorldData's persistent events use.</summary>
        internal static void Tell(string text)
        {
            if (ZRoutedRpc.instance == null || string.IsNullOrEmpty(text))
            {
                return;
            }
            ZRoutedRpc.instance.InvokeRoutedRPC(ZRoutedRpc.Everybody, "ShowMessage", (int)MessageHud.MessageType.Center, text);
            Plugin.Log.LogInfo($"[Told everyone] {text}");
        }
    }
}
