using System.Collections.Generic;

namespace RebootyMcRealmface
{
    /// <summary>
    /// The words players read, 9L style: English is the source, plus the studio's nine (libs-Tools IMPLEMENTATIONS\9L-LOCALIZATION.md).
    /// A server-only mod cannot use the client's language: the message travels as text and the server cannot learn a player's
    /// language, so the admin picks one (owner, 2026-12-08: "Server language setting"). The nine are machine translations,
    /// labelled so in the README and CHANGELOG until a native speaker corrects them. The admin's own text (Settings, 4 - Messages)
    /// wins over the built-in restart texts; it is never used for a shutdown, because it says "restart".
    /// Table: on the screen in the game. DiscordTable: the webhook's posts ({0} the realm's name, {1} a Discord time).
    /// tools/check_words.py reads both tables: keep one language per line.
    /// </summary>
    internal static class Words
    {
        internal enum Language { English, German, French, Spanish, Portuguese_Brazilian, Russian, Polish, Chinese, Korean, Japanese }

        internal enum Key { WarnMinutes, WarnOneMinute, RestartingNow, ShutdownMinutes, ShutdownOneMinute, ShuttingDownNow }

        internal enum Post { RestartPlanned, RestartNow, ShutdownPlanned, ShutdownNow, CalledOff, Online, SettingsChanged, Test }

        private static readonly Dictionary<Language, string[]> Table = new Dictionary<Language, string[]>
        {
            [Language.English] = new[] { "Server restart in {0} minutes.", "Server restart in 1 minute. Find a safe spot!", "Server restarting now. The world is saved. Back in a moment!", "Server shutting down in {0} minutes.", "Server shutting down in 1 minute. Find a safe spot!", "Server shutting down now. The world is saved. Until next time!" },
            [Language.German] = new[] { "Server-Neustart in {0} Minuten.", "Server-Neustart in 1 Minute. Such dir einen sicheren Ort!", "Der Server startet jetzt neu. Die Welt ist gespeichert. Gleich geht es weiter!", "Der Server wird in {0} Minuten heruntergefahren.", "Der Server wird in 1 Minute heruntergefahren. Such dir einen sicheren Ort!", "Der Server wird jetzt heruntergefahren. Die Welt ist gespeichert. Bis zum nächsten Mal!" },
            [Language.French] = new[] { "Redémarrage du serveur dans {0} minutes.", "Redémarrage du serveur dans 1 minute. Mettez-vous à l'abri !", "Le serveur redémarre maintenant. Le monde est sauvegardé. À tout de suite !", "Arrêt du serveur dans {0} minutes.", "Arrêt du serveur dans 1 minute. Mettez-vous à l'abri !", "Le serveur s'arrête maintenant. Le monde est sauvegardé. À la prochaine !" },
            [Language.Spanish] = new[] { "Reinicio del servidor en {0} minutos.", "Reinicio del servidor en 1 minuto. ¡Busca un lugar seguro!", "El servidor se reinicia ahora. El mundo está guardado. ¡Volvemos enseguida!", "El servidor se apagará en {0} minutos.", "El servidor se apagará en 1 minuto. ¡Busca un lugar seguro!", "El servidor se apaga ahora. El mundo está guardado. ¡Hasta la próxima!" },
            [Language.Portuguese_Brazilian] = new[] { "Reinício do servidor em {0} minutos.", "Reinício do servidor em 1 minuto. Procure um lugar seguro!", "O servidor está reiniciando agora. O mundo foi salvo. Voltamos já!", "O servidor será desligado em {0} minutos.", "O servidor será desligado em 1 minuto. Procure um lugar seguro!", "O servidor está sendo desligado agora. O mundo foi salvo. Até a próxima!" },
            [Language.Russian] = new[] { "Перезапуск сервера через {0} мин.", "Перезапуск сервера через 1 минуту. Найдите безопасное место!", "Сервер перезапускается. Мир сохранён. Скоро вернёмся!", "Сервер будет выключен через {0} мин.", "Сервер будет выключен через 1 минуту. Найдите безопасное место!", "Сервер выключается. Мир сохранён. До встречи!" },
            [Language.Polish] = new[] { "Restart serwera za {0} min.", "Restart serwera za 1 minutę. Znajdź bezpieczne miejsce!", "Serwer uruchamia się ponownie. Świat jest zapisany. Zaraz wracamy!", "Wyłączenie serwera za {0} min.", "Wyłączenie serwera za 1 minutę. Znajdź bezpieczne miejsce!", "Serwer jest wyłączany. Świat jest zapisany. Do następnego razu!" },
            [Language.Chinese] = new[] { "服务器将在 {0} 分钟后重启。", "服务器将在 1 分钟后重启。请找个安全的地方！", "服务器正在重启。世界已保存。马上回来！", "服务器将在 {0} 分钟后关闭。", "服务器将在 1 分钟后关闭。请找个安全的地方！", "服务器正在关闭。世界已保存。下次再见！" },
            [Language.Korean] = new[] { "{0}분 후 서버가 재시작됩니다.", "1분 후 서버가 재시작됩니다. 안전한 곳으로 이동하세요!", "서버를 지금 재시작합니다. 월드가 저장되었습니다. 곧 돌아옵니다!", "{0}분 후 서버가 종료됩니다.", "1분 후 서버가 종료됩니다. 안전한 곳으로 이동하세요!", "서버를 지금 종료합니다. 월드가 저장되었습니다. 다음에 만나요!" },
            [Language.Japanese] = new[] { "{0}分後にサーバーを再起動します。", "1分後にサーバーを再起動します。安全な場所へ移動してください！", "サーバーを再起動します。ワールドは保存されました。すぐに戻ります！", "{0}分後にサーバーを停止します。", "1分後にサーバーを停止します。安全な場所へ移動してください！", "サーバーを停止します。ワールドは保存されました。またお会いしましょう！" },
        };

        private static readonly Dictionary<Language, string[]> DiscordTable = new Dictionary<Language, string[]>
        {
            [Language.English] = new[] { "🔄 **{0}** restarts {1}.", "🔄 **{0}** is restarting now. Back in a moment!", "🌙 **{0}** shuts down {1}.", "🌙 **{0}** is shutting down now. It stays down until an admin starts it again.", "✋ The planned stop of **{0}** was called off.", "🟢 **{0}** is up.", "⚙️ Settings changed on **{0}**:", "👋 Test message from **{0}**. The webhook works." },
            [Language.German] = new[] { "🔄 **{0}** startet {1} neu.", "🔄 **{0}** startet jetzt neu. Gleich geht es weiter!", "🌙 **{0}** wird {1} heruntergefahren.", "🌙 **{0}** wird jetzt heruntergefahren und bleibt aus, bis ein Admin den Server wieder startet.", "✋ Der geplante Stopp von **{0}** wurde abgesagt.", "🟢 **{0}** ist online.", "⚙️ Geänderte Einstellungen auf **{0}**:", "👋 Testnachricht von **{0}**. Der Webhook funktioniert." },
            [Language.French] = new[] { "🔄 **{0}** redémarre {1}.", "🔄 **{0}** redémarre maintenant. À tout de suite !", "🌙 **{0}** s'arrête {1}.", "🌙 **{0}** s'arrête maintenant et reste éteint jusqu'à ce qu'un admin le relance.", "✋ L'arrêt prévu de **{0}** est annulé.", "🟢 **{0}** est en ligne.", "⚙️ Réglages modifiés sur **{0}** :", "👋 Message de test de **{0}**. Le webhook fonctionne." },
            [Language.Spanish] = new[] { "🔄 **{0}** se reinicia {1}.", "🔄 **{0}** se reinicia ahora. ¡Volvemos enseguida!", "🌙 **{0}** se apaga {1}.", "🌙 **{0}** se apaga ahora y seguirá apagado hasta que un admin lo inicie.", "✋ Se canceló la parada prevista de **{0}**.", "🟢 **{0}** está en línea.", "⚙️ Ajustes cambiados en **{0}**:", "👋 Mensaje de prueba de **{0}**. El webhook funciona." },
            [Language.Portuguese_Brazilian] = new[] { "🔄 **{0}** reinicia {1}.", "🔄 **{0}** está reiniciando agora. Voltamos já!", "🌙 **{0}** será desligado {1}.", "🌙 **{0}** está sendo desligado agora e fica desligado até um admin iniciá-lo.", "✋ A parada planejada de **{0}** foi cancelada.", "🟢 **{0}** está online.", "⚙️ Configurações alteradas em **{0}**:", "👋 Mensagem de teste de **{0}**. O webhook funciona." },
            [Language.Russian] = new[] { "🔄 **{0}** перезапустится {1}.", "🔄 **{0}** перезапускается. Скоро вернёмся!", "🌙 **{0}** выключится {1}.", "🌙 **{0}** выключается и останется выключенным, пока админ его не запустит.", "✋ Запланированная остановка **{0}** отменена.", "🟢 **{0}** в сети.", "⚙️ Изменены настройки **{0}**:", "👋 Тестовое сообщение от **{0}**. Вебхук работает." },
            [Language.Polish] = new[] { "🔄 **{0}** uruchomi się ponownie {1}.", "🔄 **{0}** uruchamia się ponownie. Zaraz wracamy!", "🌙 **{0}** zostanie wyłączony {1}.", "🌙 **{0}** jest wyłączany i pozostanie wyłączony, dopóki admin go nie uruchomi.", "✋ Planowane zatrzymanie **{0}** zostało odwołane.", "🟢 **{0}** działa.", "⚙️ Zmienione ustawienia na **{0}**:", "👋 Wiadomość testowa z **{0}**. Webhook działa." },
            [Language.Chinese] = new[] { "🔄 **{0}** 将于 {1} 重启。", "🔄 **{0}** 正在重启。马上回来！", "🌙 **{0}** 将于 {1} 关闭。", "🌙 **{0}** 正在关闭，直到管理员再次启动。", "✋ **{0}** 的计划停机已取消。", "🟢 **{0}** 已上线。", "⚙️ **{0}** 的设置已更改：", "👋 来自 **{0}** 的测试消息。Webhook 工作正常。" },
            [Language.Korean] = new[] { "🔄 **{0}** 서버가 {1} 재시작됩니다.", "🔄 **{0}** 서버를 지금 재시작합니다. 곧 돌아옵니다!", "🌙 **{0}** 서버가 {1} 종료됩니다.", "🌙 **{0}** 서버를 지금 종료합니다. 관리자가 다시 시작할 때까지 꺼져 있습니다.", "✋ **{0}** 서버의 예정된 중지가 취소되었습니다.", "🟢 **{0}** 서버가 켜졌습니다.", "⚙️ **{0}** 서버의 설정이 변경되었습니다:", "👋 **{0}** 서버의 테스트 메시지입니다. 웹훅이 작동합니다." },
            [Language.Japanese] = new[] { "🔄 **{0}** は {1} に再起動します。", "🔄 **{0}** を再起動しています。すぐに戻ります！", "🌙 **{0}** は {1} に停止します。", "🌙 **{0}** を停止しています。管理者が再び起動するまで停止したままです。", "✋ **{0}** の停止予定は取り消されました。", "🟢 **{0}** が起動しました。", "⚙️ **{0}** の設定が変更されました：", "👋 **{0}** からのテストメッセージです。Webhook は動作しています。" },
        };

        internal static string Get(Key key, int minutes = 0)
        {
            string own = key switch
            {
                Key.WarnMinutes => Settings.TextWarnMinutes.Value,
                Key.WarnOneMinute => Settings.TextWarnOneMinute.Value,
                Key.RestartingNow => Settings.TextRestartingNow.Value,
                _ => "",
            };
            return Fill(!string.IsNullOrWhiteSpace(own) ? own : Row(Table)[(int)key], minutes);
        }

        internal static string ForDiscord(Post post, string realm, string time = "") => Fill(Row(DiscordTable)[(int)post], realm, time);

        private static string[] Row(Dictionary<Language, string[]> table) =>
            table.TryGetValue(Settings.WarningLanguage.Value, out string[] row) ? row : table[Language.English];

        private static string Fill(string text, params object[] with)
        {
            try { return string.Format(text, with); }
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
