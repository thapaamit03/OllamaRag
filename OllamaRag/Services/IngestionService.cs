using System.Text;
using OpenAI.Embeddings;

namespace OllamaRag.Services;

public class IngestionService(EmbeddingClient embeddings,VectorStoreService storeService)
{

    public async Task<int> IngestAsync(string text, string source, CancellationToken cancellationToken)
    {
        await storeService.EnsureCollectionAsync(cancellationToken);
        var chunks = Chunk(text, size: 800, overlap: 100);

        foreach (var chunk in chunks)
        {
            var results= await embeddings.GenerateEmbeddingAsync(chunk, cancellationToken: cancellationToken);
            await storeService.UpsertAsync(chunk, source,results.Value.ToFloats().ToArray(),cancellationToken: cancellationToken);
        }
        return chunks.Count;
    }

    private static List<string> Chunk(string text, int size, int overlap)
    {
        var chunks=new List<string>();
        for (var i = 0; i < text.Length; i += size - overlap)
            chunks.Add(text.Substring(i,Math.Min(size,text.Length - i)));
        
        return chunks;
    }
}