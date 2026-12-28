using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace LostExplorer
{
    /// <summary>Sends hint requests to our server. The API key is on the server, never here.</summary>
    public sealed class AIService : MonoBehaviour, IHintSender
    {
        [SerializeField] private string serverUrl = "https://the-lost-explorer-blue.vercel.app";

        [Tooltip("On: use a fixed test hint and no internet. Turn it off to use the real server.")]
        [SerializeField] private bool fakeMode = true;

        private Action<HintResult> pending;
        private UnityWebRequest hintRequest;

        private void Start()
        {
            if (fakeMode) Debug.Log("[AI] Fake mode is on. The server is not used.");
            else StartCoroutine(CheckHealth());
        }

        // Unity stops the coroutines here, so finish the open request to keep the guide working.
        private void OnDisable()
        {
            StopAllCoroutines();
            Finish(HintResult.NoReply);
        }

        public void Send(HintRequest request, Action<HintResult> done)
        {
            pending = done;
            if (!isActiveAndEnabled) Finish(HintResult.NoReply);
            else if (fakeMode) StartCoroutine(FakeHint());
            else StartCoroutine(PostHint(JsonUtility.ToJson(request)));
        }

        private IEnumerator CheckHealth()
        {
            using (UnityWebRequest web = UnityWebRequest.Get(Url("/health")))
            {
                web.timeout = GuideLogic.RequestTimeoutSeconds;
                yield return TryStart(web);
                if (web.result == UnityWebRequest.Result.Success)
                    Debug.Log("[AI] Server is ready: " + web.downloadHandler.text);
                else
                    Debug.LogWarning("[AI] Server did not answer (" + web.error + "). The game will use saved hints.");
            }
        }

        private IEnumerator FakeHint()
        {
            yield return new WaitForSecondsRealtime(1f);
            var reply = new HintReply { hint = "(Test hint) Look where the light touches the stone.", source = "ai" };
            Finish(new HintResult(200, JsonUtility.ToJson(reply)));
        }

        private IEnumerator PostHint(string json)
        {
            hintRequest = new UnityWebRequest(Url("/v1/hint"), UnityWebRequest.kHttpVerbPOST)
            {
                uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json)),
                downloadHandler = new DownloadHandlerBuffer(),
                timeout = GuideLogic.RequestTimeoutSeconds
            };
            hintRequest.SetRequestHeader("Content-Type", "application/json");
            yield return TryStart(hintRequest);

            if (hintRequest.result == UnityWebRequest.Result.Success)
            {
                Finish(new HintResult(hintRequest.responseCode, hintRequest.downloadHandler.text));
                yield break;
            }

            Debug.LogWarning("[AI] No hint from the server (" + hintRequest.error + "). Showing a saved hint.");
            bool serverAnswered = hintRequest.result == UnityWebRequest.Result.ProtocolError;
            Finish(serverAnswered ? new HintResult(hintRequest.responseCode, "") : HintResult.NoReply);
        }

        // Unity throws here for some bad addresses, for example http:// when it is not allowed.
        // Without this catch, the guide would wait forever.
        private static UnityWebRequestAsyncOperation TryStart(UnityWebRequest web)
        {
            try
            {
                return web.SendWebRequest();
            }
            catch (Exception error)
            {
                Debug.LogError("[AI] Check the Server Url. " + error.Message);
                return null;
            }
        }

        private void Finish(HintResult result)
        {
            hintRequest?.Dispose();
            hintRequest = null;
            Action<HintResult> done = pending;
            pending = null;
            done?.Invoke(result);
        }

        private string Url(string path) => serverUrl.Trim().TrimEnd('/') + path;
    }
}
