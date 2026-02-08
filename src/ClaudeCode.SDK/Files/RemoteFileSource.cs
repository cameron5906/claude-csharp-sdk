namespace ClaudeCode.SDK.Files;

public sealed class RemoteFileSource : IFileSource
{
    private readonly Uri _uri;
    private readonly HttpClient? _httpClient;

    public RemoteFileSource(Uri uri, HttpClient? httpClient = null)
    {
        _uri = uri ?? throw new ArgumentNullException(nameof(uri));
        _httpClient = httpClient;
    }

    public async Task MaterializeAsync(string destinationPath, CancellationToken ct)
    {
        var client = _httpClient ?? new HttpClient();
        var shouldDispose = _httpClient is null;

        try
        {
            using var response = await client.GetAsync(_uri, ct);
            response.EnsureSuccessStatusCode();

            await using var fileStream = File.Create(destinationPath);
            await response.Content.CopyToAsync(fileStream, ct);
        }
        finally
        {
            if (shouldDispose)
                client.Dispose();
        }
    }
}
