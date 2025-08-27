using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using OpenAI_API;
using OpenAI_API.Chat;
using OpenAI_API.Models;
using System.Threading.Tasks;

public class ChatgptManager : MonoBehaviour
{
    [System.Serializable]
    public class OnResponseEvent : UnityEvent<string> { }
    public OnResponseEvent OnResponse;

    [SerializeField] bool activateScript = true;

    // Auto generated API key
    // sk-ki4LQXJyL8j7QKmfQneh7YBcLTwJpYxhmrVkZT7oyAi46sj0s
    private List<ChatMessage> messages = new();
    private readonly OpenAIAPI myAPI = new("sk-ki4LQXJyL8j7QKmfQneh7YBcLTwJpYxhmrVkZT7oyAi46sj0");

    private void StartConvo()
    {
        messages = new List<ChatMessage>
        {
            new(ChatMessageRole.System, "You are an assistant in a roguelike game about the wizard player cooperating with the Princess to survive from enemies. You might be asked to generate useful and concise hints or dialogues for the player. Keep the responses brief")
        };
    }

    public async Task<string> GetResponse(string prompt, string backupText = "")
    {
        if (!activateScript) return backupText;

        ChatMessage myPrompt = new()
        {
            Role = ChatMessageRole.User,
            Content = prompt
        };
        messages.Add(myPrompt);

        var response = await myAPI.Chat.CreateChatCompletionAsync(new ChatRequest()
        {
            Model = Model.ChatGPTTurbo,
            Temperature = 0.1,
            MaxTokens = 30,
            Messages = messages
        });

        ChatMessage responseMessage = new()
        {
            Role = response.Choices[0].Message.Role,
            Content = response.Choices[0].Message.Content
        };
        Debug.Log(responseMessage.Content);

        messages.Add(responseMessage);
        // OnResponse.Invoke(responseMessage.Content);
        if (responseMessage.Content != null)
        {
            return responseMessage.Content;
        }
        else
        {
            return backupText;
        }
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        myAPI.ApiUrlFormat = " https://api.chatanywhere.org/{0}/{1}";
        if (activateScript)
        {
            StartConvo();
        }
    }
}