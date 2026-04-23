using NativeWebSocket;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class WebSocket : MonoBehaviour
{
    NativeWebSocket.WebSocket websocket;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("UI")]
    public TMP_InputField inputField;
    public TMP_Text showResponse;
    public Button btn;
    async void Start()
    {
        showResponse.text = "";
        Application.runInBackground = true; // Recommended for WebGL

        websocket = new NativeWebSocket.WebSocket("ws://127.0.0.1:8000/ws/test");

        websocket.OnOpen += () => Debug.Log("Connection open!");
        websocket.OnError += (e) => Debug.Log("Error! " + e);
        websocket.OnClose += (code) => Debug.Log("Connection closed!");

        btn.onClick.AddListener(sendMessage);

        websocket.OnMessage += (bytes) =>
        {
            var message = System.Text.Encoding.UTF8.GetString(bytes);
            showResponse.text += $"\nServer : {message}";
        };

        await websocket.Connect();
    }

    // Update is called once per frame
    void Update()
    {
    #if !UNITY_WEBGL || UNITY_EDITOR
        websocket.DispatchMessageQueue();
    #endif
    }
    private async void sendMessage()
    {
        if (websocket.State == WebSocketState.Open && !string.IsNullOrEmpty(inputField.text))
        {
            showResponse.text += "\nMe: " + inputField.text;
            await websocket.SendText(inputField.text);
            inputField.text = ""; // Xóa text sau khi gửi
        }
    }
}
