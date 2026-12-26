using Google.Protobuf;
using Qdrant.Client;
using Qdrant.Client.Grpc;

public class VectorStoreService(QdrantClient client,IConfiguration configuration)
{
    private readonly string collection = configuration["Qdrant:Collection"]?? throw new InvalidOperationException();
    private readonly ulong size=ulong.Parse(configuration["Qdrant:VectorSize"]?? throw new InvalidOperationException());

    public async Task EnsureCollectionAsync(CancellationToken cancellationToken)
    {
        if (await client.CollectionExistsAsync(collection, cancellationToken)) return;
        
        await client.CreateCollectionAsync(collection,
            new VectorParams{ Size = size,Distance = Distance.Cosine},cancellationToken: cancellationToken);
    }

    public async Task UpsertAsync(string text, string source, float[] vector, CancellationToken cancellationToken)
    {
        var point = new PointStruct
        {
            Id = Guid.NewGuid(),
            Vectors = vector,
            Payload = { ["text"] = text, ["source"] = source }
        };
        await client.UpsertAsync(collection, [point],cancellationToken: cancellationToken);
    }

    public async Task<List<string>> SearchAsync(float[] vector,CancellationToken cancellationToken,int limit = 4)
    {
        var hits = await client.SearchAsync(collection, vector, limit: (ulong)limit,
            cancellationToken: cancellationToken);

        return hits.Select(h => h.Payload["text"].StringValue).ToList();
    }
}