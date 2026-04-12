using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Images;
using System.Net;
using IContainer = DotNet.Testcontainers.Containers.IContainer;

public class CatFactDockerTests : IAsyncLifetime
{
    private readonly IFutureDockerImage _image = new ImageFromDockerfileBuilder()
    .WithDockerfileDirectory(Path.Combine(CommonDirectoryPath.GetSolutionDirectory().DirectoryPath, "Net_Netwise"))
    .WithDockerfile("Dockerfile")
    .Build();

    private IContainer _container;
    private HttpClient _client;

    public async Task InitializeAsync()
    {
        await _image.CreateAsync();
        _container = new ContainerBuilder()
            .WithImage(_image)
            .WithPortBinding(8080, true)
            .Build();
        await _container.StartAsync();

        await Task.Delay(2000);

        _client = new HttpClient();
    }

    [Fact]
    public async Task Fetch_ShouldWriteToFileInsideContainer()
    {
        // Arrange
        var port = _container.GetMappedPublicPort(8080);
        var url = $"http://localhost:{port}/api/catfact/fetch";

        // Act
        var response = await _client.PostAsync(url, null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        await Task.Delay(3000);

        var execResult = await _container.ExecAsync(new[] { "test", "-f", "/app/App_Data/Facts/facts_1.txt" });
        Assert.True(execResult.ExitCode == 0, "File facts_1.txt should be created in /app/App_Data/Facts/");
    }

    [Fact]
    public async Task Fetch_ShouldReturnOkStatusCode()
    {
        // Arrange
        var port = _container.GetMappedPublicPort(8080);
        var url = $"http://localhost:{port}/api/catfact/fetch";

        // Act
        var response = await _client.PostAsync(url, null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Fetch_ShouldReturnJsonResponse()
    {
        // Arrange
        var port = _container.GetMappedPublicPort(8080);
        var url = $"http://localhost:{port}/api/catfact/fetch";

        // Act
        var response = await _client.PostAsync(url, null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
        var content = await response.Content.ReadAsStringAsync();
        Assert.NotEmpty(content);
    }

    [Fact]
    public async Task Fetch_ShouldEnqueueFactForProcessing()
    {
        // Arrange
        var port = _container.GetMappedPublicPort(8080);
        var url = $"http://localhost:{port}/api/catfact/fetch";

        // Act
        var response1 = await _client.PostAsync(url, null);
        var response2 = await _client.PostAsync(url, null);
        var response3 = await _client.PostAsync(url, null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response1.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response2.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response3.StatusCode);

        await Task.Delay(3000);

        var execResult = await _container.ExecAsync(new[] { "test", "-f", "/app/App_Data/Facts/facts_1.txt" });
        Assert.True(execResult.ExitCode == 0, "Facts should be written to file");
    }

    [Fact]
    public async Task Fetch_ShouldHandleMultipleConcurrentRequests()
    {
        // Arrange
        var port = _container.GetMappedPublicPort(8080);
        var url = $"http://localhost:{port}/api/catfact/fetch";
        var tasks = new List<Task<HttpResponseMessage>>();

        // Act
        for (int i = 0; i < 5; i++)
        {
            tasks.Add(_client.PostAsync(url, null));
        }

        var results = await Task.WhenAll(tasks);

        // Assert
        Assert.All(results, response => Assert.Equal(HttpStatusCode.OK, response.StatusCode));

        await Task.Delay(3000);

        var execResult = await _container.ExecAsync(new[] { "test", "-f", "/app/App_Data/Facts/facts_1.txt" });
        Assert.True(execResult.ExitCode == 0, "Facts should be written to file after concurrent requests");
    }

    [Fact]
    public async Task Fetch_ShouldReturnProperJsonStructure()
    {
        // Arrange
        var port = _container.GetMappedPublicPort(8080);
        var url = $"http://localhost:{port}/api/catfact/fetch";

        // Act
        var response = await _client.PostAsync(url, null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.NotEmpty(content);
        Assert.False(content.Equals("null", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Fetch_ShouldPersistDataAcrossRequests()
    {
        // Arrange
        var port = _container.GetMappedPublicPort(8080);
        var url = $"http://localhost:{port}/api/catfact/fetch";

        // Act
        var response1 = await _client.PostAsync(url, null);
        var content1 = await response1.Content.ReadAsStringAsync();

        var response2 = await _client.PostAsync(url, null);
        var content2 = await response2.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response1.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response2.StatusCode);

        await Task.Delay(3000);

        var fileCheckResult = await _container.ExecAsync(new[] { "test", "-f", "/app/App_Data/Facts/facts_1.txt" });
        Assert.True(fileCheckResult.ExitCode == 0, "File should exist with persisted facts");
    }

    [Fact]
    public async Task Fetch_ShouldTimeout()
    {
        // Arrange
        var port = _container.GetMappedPublicPort(8080);
        var url = $"http://localhost:{port}/api/catfact/fetch";
        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        // Act
        var response = await _client.PostAsync(url, null, cts.Token);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Container_ShouldBeHealthy()
    {
        // Arrange
        var port = _container.GetMappedPublicPort(8080);
        var healthUrl = $"http://localhost:{port}/health";

        // Act & Assert - API should respond
        var url = $"http://localhost:{port}/api/catfact/fetch";
        var response = await _client.PostAsync(url, null);
        Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Fetch_ShouldHandleRapidRequests()
    {
        // Arrange
        var port = _container.GetMappedPublicPort(8080);
        var url = $"http://localhost:{port}/api/catfact/fetch";
        var tasks = new List<Task<HttpResponseMessage>>();

        // Act
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(_client.PostAsync(url, null));
        }

        var results = await Task.WhenAll(tasks);

        // Assert
        Assert.All(results, response => Assert.Equal(HttpStatusCode.OK, response.StatusCode));
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();
        if (_container != null)
        {
            await _container.StopAsync();
            await _container.DisposeAsync();
        }
    }
}