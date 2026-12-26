using OpenAI.Chat;
using OpenAI.Embeddings;

namespace OllamaRag.Services;

public class RagService(ChatClient chatClient,EmbeddingClient client,VectorStoreService storeService )
{
    
     public async Task<string> AskQuestion(string usermessage,CancellationToken  token)
    {
        var q=await client.GenerateEmbeddingAsync(usermessage, cancellationToken:token);
        var chunks = await storeService.SearchAsync(q.Value.ToFloats().ToArray(), cancellationToken: token);
        var context=string.Join("\n---\n",chunks);
        var systemPrompt = $"""
                            You are a helpful assistant. Answer ONLY from the context below.
                            If the answer is not in the context, reply exactly: "I don't know based on the provided documents."

                            Format rules:
                            1. First, explain the answer in 3 to 4 short lines of plain text.
                            2. Then write the heading "Key points:" followed by 3 to 6 bullet points.
                            3. Each bullet is under 20 words.
                            4. No introductions, no repeating the question, no closing remarks.

                            Example format:
                            A circuit breaker stops calls to a failing service. It fails fast instead of waiting, which protects the rest of the system.

                            Key points:
                            - Opens after repeated failures
                            - Blocks calls for a set period
                            - Retests the service later
                            - Commonly implemented with Polly in .NET

                            Context:
                            {context}
                            """;
        List<ChatMessage> messages =
        [
            new SystemChatMessage(systemPrompt),
            new UserChatMessage(usermessage)
        ];
        var options = new ChatCompletionOptions
        {
            Temperature = 0.2f,
            MaxOutputTokenCount = 400
        };
        var response=await chatClient.CompleteChatAsync(messages,options,cancellationToken:token);
        return response.Value.Content[0].Text;
    }
}