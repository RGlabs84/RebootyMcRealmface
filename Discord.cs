using System;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace RebootyMcRealmface
{
    /// <summary>
    /// This realm's own Discord webhook (owner, 2026-12-09: "also add discord webhook soppurt per realm"). The sender's shape is
    /// Wonderland's DiscordWebhook.cs: one shared HttpClient, best effort, a failed post is logged and dropped, never retried.
    /// The address is a secret: it is never synced to a client, never logged and never in status.json (Adjust says only "set").
    /// allowed_mentions is always an empty list, so no name and no text can ping anybody.
    /// Posts go out one after another, in order; Flush gives the last one time to leave before the process ends.
    /// </summary>
    internal static class Discord
    {
        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        private static readonly object Gate = new object();
        private static Task _last = Task.CompletedTask;
        private static bool _warned;

        // a Discord webhook, or a relay on this same machine; nothing else is ever posted to
        private static readonly Regex Good = new Regex(
            @"^(https://((ptb|canary)\.)?discord(app)?\.com/api/(v\d{1,2}/)?webhooks/\d{5,25}/[A-Za-z0-9_\-]{10,200}(\?thread_id=\d{5,25})?|http://(127\.0\.0\.1|localhost):\d{1,5}/[A-Za-z0-9_\-/]*)$",
            RegexOptions.CultureInvariant);

        internal static bool UrlOk(string url) => Good.IsMatch(url);

        internal static bool Configured
        {
            get
            {
                string url = (Settings.DiscordWebhookUrl.Value ?? "").Trim();
                return url.Length > 0 && UrlOk(url);
            }
        }

        /// <summary>A time every reader sees in their own clock, with a live countdown: Discord's own time marks.</summary>
        internal static string When(DateTime utc)
        {
            long s = (long)(utc - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
            return string.Format(CultureInfo.InvariantCulture, "<t:{0}:t> (<t:{0}:R>)", s);
        }

        internal static void Say(Words.Post post, string time = "", string more = "")
        {
            if (!Configured)
            {
                if (!_warned && !string.IsNullOrWhiteSpace(Settings.DiscordWebhookUrl.Value))
                {
                    _warned = true;
                    Plugin.Log.LogWarning("[Discord] DiscordWebhookUrl is not a Discord webhook address: nothing is posted until it is put right");
                }
                return;
            }
            _warned = false;
            string text = Words.ForDiscord(post, Plain(Snapshot.RealmName()), time);
            if (more.Length > 0) text += "\n" + more;
            if (text.Length > 1900) text = text.Substring(0, 1900) + "…";
            string url = Settings.DiscordWebhookUrl.Value.Trim();
            string json = "{\"content\":" + StatusFile.Q(text) + ",\"allowed_mentions\":{\"parse\":[]}}";
            lock (Gate)
            {
                _last = _last.ContinueWith(_ => Send(url, json, post), TaskScheduler.Default).Unwrap();
            }
        }

        /// <summary>Waits for the posts already on their way, up to the given time. Only used just before the process ends.</summary>
        internal static void Flush(int milliseconds)
        {
            Task last;
            lock (Gate) last = _last;
            try { last.Wait(milliseconds); }
            catch (AggregateException) { }
        }

        private static async Task Send(string url, string json, Words.Post post)
        {
            try
            {
                using (var body = new StringContent(json, Encoding.UTF8, "application/json"))
                using (HttpResponseMessage r = await Client.PostAsync(url, body).ConfigureAwait(false))
                {
                    if (r.IsSuccessStatusCode) Plugin.Log.LogInfo($"[Discord] posted: {post}");
                    else Plugin.Log.LogWarning($"[Discord] {post} refused: {(int)r.StatusCode} {r.StatusCode}");
                }
            }
            catch (Exception e)
            {
                // the type only: some messages carry the address, and the address is a secret
                Plugin.Log.LogWarning($"[Discord] {post} could not be sent ({e.GetBaseException().GetType().Name})");
            }
        }

        // a realm's name is shown as it is, never as Discord formatting
        private static string Plain(string s) => Regex.Replace(s, @"([\\*_~`|>\[\]#@<])", @"\$1");
    }
}
