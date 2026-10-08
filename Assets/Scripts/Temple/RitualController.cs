using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace AITemple
{
    public sealed class RitualController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private TMP_Dropdown offeringDropdown;
        [SerializeField] private TMP_InputField prayerInput;
        [SerializeField] private Button startButton;
        [Header("Presentation")]
        [SerializeField] private Animator altarAnimator;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private TMP_Text resultText;
        [Header("Server")]
        [SerializeField] private string judgmentUrl = "http://localhost:8787/judge";

        private readonly RitualHistoryStore history = new RitualHistoryStore();
        private bool busy;

        private void OnEnable() => startButton.onClick.AddListener(StartRitual);
        private void OnDisable() => startButton.onClick.RemoveListener(StartRitual);

        public void StartRitual()
        {
            if (busy) return;
            if (offeringDropdown.options.Count == 0 || string.IsNullOrWhiteSpace(prayerInput.text))
            {
                statusText.text = "제물과 기도문을 바쳐 주세요.";
                return;
            }
            StartCoroutine(PerformRitual());
        }

        private IEnumerator PerformRitual()
        {
            busy = true;
            startButton.interactable = false;
            resultText.text = string.Empty;
            statusText.text = "AI 신이 제물을 스캔하는 중...";
            if (altarAnimator != null) altarAnimator.SetTrigger("Ritual");

            var offering = offeringDropdown.options[offeringDropdown.value].text;
            var prayer = prayerInput.text.Trim();
            var payload = new RitualRequest { offering = offering, prayer = prayer, history = history.Load() };
            var body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
            using (var request = new UnityWebRequest(judgmentUrl, "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(body);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                request.timeout = 30;
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    statusText.text = $"신탁 실패: {request.error}";
                }
                else
                {
                    RitualJudgment judgment = null;
                    try { judgment = JsonUtility.FromJson<RitualJudgment>(request.downloadHandler.text); }
                    catch (ArgumentException) { }
                    if (judgment == null || string.IsNullOrWhiteSpace(judgment.verdict))
                    {
                        statusText.text = "신탁 형식이 올바르지 않습니다.";
                    }
                    else
                    {
                        judgment.survivalChance = Mathf.Clamp(judgment.survivalChance, 0, 100);
                        resultText.text = $"{judgment.verdict}\n\n생존 확률(게임 수치): {judgment.survivalChance}%\n칭호: {judgment.title}\n축복: {judgment.blessing}";
                        statusText.text = "판결 완료";
                        try
                        {
                            history.Append(new RitualRecord
                            {
                                offering = offering, prayer = prayer, verdict = judgment.verdict,
                                survivalChance = judgment.survivalChance, title = judgment.title,
                                blessing = judgment.blessing, timestampUtc = DateTime.UtcNow.ToString("o")
                            });
                        }
                        catch (Exception error) { Debug.LogWarning($"Could not save ritual: {error.Message}"); }
                    }
                }
            }
            busy = false;
            startButton.interactable = true;
        }
    }
}
