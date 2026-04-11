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

        await Task.Delay(1000);

        var execResult = await _container.ExecAsync(new[] { "test", "-f", "/app/facts.txt" });
        Assert.True(execResult.ExitCode == 0, "Plik facts.txt nie został utworzony w /app/facts.txt.");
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