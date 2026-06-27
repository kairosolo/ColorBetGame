using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class NpcChat : MonoBehaviour
{
    private const string ApiUrl = "https://api.groq.com/openai/v1/chat/completions";

    [SerializeField] private string apiKey;
    [SerializeField] private string model = "llama-3.3-70b-versatile";
    [SerializeField, TextArea(3, 10)] private string persona;

    private readonly List<string> chatLog = new List<string>();
    private string inputText = string.Empty;
    private Vector2 scrollPosition;

    public event Action<string> OnResponseReceived;
    public event Action<string> OnError;

    private void Start()
    {
        AddLogLine("NPC Chat ready. The shopkeeper will comment on every spin!");
    }

    private void OnGUI()
    {
        TavernUIStyles.EnsureInitialized();

        const float width = 320f;
        const float height = 300f;
        const float inputHeight = 26f;
        const float buttonWidth = 60f;

        TavernUIStyles.BeginPaddedPanel(new Rect(8f, 8f, width, height));

        GUILayout.Label("NPC Chat", TavernUIStyles.Header);
        GUILayout.Label("Color Wheel Host", TavernUIStyles.Muted);
        GUILayout.Space(8f);

        float logHeight = height - 100f;
        scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Height(logHeight));
        foreach (string line in chatLog)
            GUILayout.Label(line, TavernUIStyles.StyleForChatLine(line));
        GUILayout.EndScrollView();

        GUILayout.Space(6f);
        GUILayout.BeginHorizontal();
        inputText = GUILayout.TextField(inputText, TavernUIStyles.TextField, GUILayout.Height(inputHeight));
        if (GUILayout.Button("Send", TavernUIStyles.Button, GUILayout.Width(buttonWidth), GUILayout.Height(inputHeight)))
            SubmitInput();
        GUILayout.EndHorizontal();

        TavernUIStyles.EndPaddedPanel();
    }

    private void SubmitInput()
    {
        if (string.IsNullOrWhiteSpace(inputText))
            return;

        string playerMessage = inputText.Trim();
        inputText = string.Empty;
        AddLogLine("You: " + playerMessage);
        SendMessage(playerMessage);
    }

    public void CommentOnGameResult(string summary)
    {
        AddLogLine("Spin: " + summary);

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            AddLogLine("NPC: (Add your Groq API key to hear live commentary.)");
            return;
        }

        string prompt =
            "React to this color-wheel bet outcome in 1-2 short, lively sentences. " +
            "Be dramatic, funny, or encouraging — you're hosting the game. Outcome: " + summary;
        SendMessage(prompt);
    }

    public void SendMessage(string userMessage)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            AddLogLine("Error: API key is not set.");
            OnError?.Invoke("API key is not set.");
            return;
        }

        if (string.IsNullOrWhiteSpace(userMessage))
            return;

        StartCoroutine(SendChatRequest(userMessage));
    }

    private IEnumerator SendChatRequest(string userMessage)
    {
        var requestBody = new ChatRequest
        {
            model = model,
            messages = new ChatMessage[]
            {
                new ChatMessage { role = "system", content = persona },
                new ChatMessage { role = "user", content = userMessage }
            }
        };

        string jsonBody = JsonUtility.ToJson(requestBody);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

        using var webRequest = new UnityWebRequest(ApiUrl, "POST");
        webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
        webRequest.downloadHandler = new DownloadHandlerBuffer();
        webRequest.SetRequestHeader("Content-Type", "application/json");
        webRequest.SetRequestHeader("Authorization", "Bearer " + apiKey);

        yield return webRequest.SendWebRequest();

        if (webRequest.result != UnityWebRequest.Result.Success)
        {
            string error = webRequest.error + ": " + webRequest.downloadHandler.text;
            AddLogLine("Error: " + error);
            OnError?.Invoke(error);
            yield break;
        }

        var response = JsonUtility.FromJson<ChatResponse>(webRequest.downloadHandler.text);
        if (response?.choices == null || response.choices.Length == 0)
        {
            const string error = "No response choices received.";
            AddLogLine("Error: " + error);
            OnError?.Invoke(error);
            yield break;
        }

        string content = response.choices[0].message?.content;
        if (string.IsNullOrEmpty(content))
        {
            const string error = "Empty response content.";
            AddLogLine("Error: " + error);
            OnError?.Invoke(error);
            yield break;
        }

        AddLogLine("NPC: " + content);
        OnResponseReceived?.Invoke(content);
    }

    private void AddLogLine(string line)
    {
        chatLog.Add(line);
        scrollPosition.y = float.MaxValue;
    }

    [Serializable]
    private class ChatRequest
    {
        public string model;
        public ChatMessage[] messages;
    }

    [Serializable]
    private class ChatMessage
    {
        public string role;
        public string content;
    }

    [Serializable]
    private class ChatResponse
    {
        public ChatChoice[] choices;
    }

    [Serializable]
    private class ChatChoice
    {
        public ChatMessage message;
    }
}
