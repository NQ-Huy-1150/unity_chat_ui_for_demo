using TMPro;
using UnityEngine;
using UnityEngine.UI;
using NativeWebSocket;

public class ChatUi : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField inputField;
    public Button btn;
    public ScrollRect scrollRect;
    public Transform content;  

    [Header("Prefabs")]
    public GameObject userBubblePrefab; 
    public GameObject aiBubblePrefab;  

    private int userId = 1;
    private int chatId = 9;
    private NativeWebSocket.WebSocket websocket;

    async void Start()
    {
        Application.runInBackground = true;

        websocket = new NativeWebSocket.WebSocket($"ws://localhost:8000/ws/rag/{userId}/{chatId}");

        websocket.OnOpen += () => Debug.Log("Connected!");
        websocket.OnError += (e) => Debug.Log("Error: " + e);
        websocket.OnClose += (_) => Debug.Log("Closed");

        websocket.OnMessage += (bytes) =>
        {
            string response = System.Text.Encoding.UTF8.GetString(bytes);
            SpawnBubble(aiBubblePrefab, "AI: " + response);
            btn.interactable = true;
            inputField.interactable = true;
        };

        btn.onClick.AddListener(SendMessage);
        await websocket.Connect();
    }

    void Update()
    {
#if !UNITY_WEBGL || UNITY_EDITOR
        websocket.DispatchMessageQueue();
#endif
    }

    private async void SendMessage()
    {
        if (websocket.State != WebSocketState.Open) return;
        if (string.IsNullOrWhiteSpace(inputField.text)) return;

        string prompt = inputField.text.Trim();
        SpawnBubble(userBubblePrefab,"User: " + prompt);
        inputField.text = "";

        btn.interactable = false;
        inputField.interactable = false;

        await websocket.SendText(prompt);
    }

    private void SpawnBubble(GameObject prefab, string text)
    {
        GameObject bubble = Instantiate(prefab, content);
        // Tìm TMP_Text trong bubble và set text
        bubble.GetComponentInChildren<TMP_Text>().text = text;
        // Tính toán lại kích thước 
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(content.GetComponent<RectTransform>());
        // Scroll xuống cuối sau khi spawn
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    async void OnApplicationQuit()
    {
        if (websocket != null)
            await websocket.Close();
    }
}