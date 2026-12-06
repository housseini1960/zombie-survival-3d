using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace ZombieSurvival
{
    public class SupabaseLeaderboard : MonoBehaviour
    {
        private const string BaseUrl = "https://egukqjfrtvsjglimilql.supabase.co";
        private const string ApiKey = "sb_publishable_-vP98S6c6VVc2gmFJeFkpg_5EoahdUl";
        private HUDController hud;

        [Serializable] private class ScorePayload
        {
            public string player_name;
            public int score;
            public int wave_reached;
            public int kills;
        }

        [Serializable] public class ScoreRow
        {
            public string player_name;
            public int score;
            public int wave_reached;
            public int kills;
        }

        [Serializable] private class ScoreList { public ScoreRow[] items; }

        public void Initialize(HUDController hudRef) => hud = hudRef;

        public void Submit(string playerName, int score, int wave, int kills)
        {
            playerName = string.IsNullOrWhiteSpace(playerName) ? "Survivant" : playerName.Trim();
            if (playerName.Length > 20) playerName = playerName.Substring(0, 20);
            StartCoroutine(SubmitRoutine(playerName, score, wave, kills));
        }

        private IEnumerator SubmitRoutine(string playerName, int score, int wave, int kills)
        {
            ScorePayload payload = new ScorePayload { player_name = playerName, score = score, wave_reached = wave, kills = kills };
            byte[] body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
            using (UnityWebRequest request = new UnityWebRequest(BaseUrl + "/rest/v1/zombie_leaderboard", "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(body);
                request.downloadHandler = new DownloadHandlerBuffer();
                AddHeaders(request);
                request.SetRequestHeader("Content-Type", "application/json");
                request.SetRequestHeader("Prefer", "return=minimal");
                yield return request.SendWebRequest();
                if (request.result == UnityWebRequest.Result.Success)
                {
                    hud.SetOnlineStatus("Score envoyé. Chargement du classement...");
                    StartCoroutine(LoadTopScores());
                }
                else hud.SetOnlineStatus("Erreur réseau : score non envoyé");
            }
        }

        public IEnumerator LoadTopScores()
        {
            string url = BaseUrl + "/rest/v1/zombie_leaderboard?select=player_name,score,wave_reached,kills&order=score.desc&limit=10";
            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                AddHeaders(request);
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    hud.SetOnlineStatus("Classement indisponible");
                    yield break;
                }
                string wrapped = "{\"items\":" + request.downloadHandler.text + "}";
                ScoreList list = JsonUtility.FromJson<ScoreList>(wrapped);
                hud.ShowLeaderboard(list != null ? list.items : Array.Empty<ScoreRow>());
            }
        }

        private static void AddHeaders(UnityWebRequest request)
        {
            request.SetRequestHeader("apikey", ApiKey);
            request.SetRequestHeader("Authorization", "Bearer " + ApiKey);
        }
    }
}
