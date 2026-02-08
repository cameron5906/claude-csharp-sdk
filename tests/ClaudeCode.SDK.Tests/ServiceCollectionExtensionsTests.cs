using ClaudeCode.SDK.Process;
using ClaudeCode.SDK.Sessions;
using ClaudeCode.SDK.Sessions.Persistence;
using ClaudeCode.SDK.StructuredOutput.Schema;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace ClaudeCode.SDK.Tests;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddClaudeCode_RegistersRequiredServices()
    {
        var services = new ServiceCollection();
        services.AddClaudeCode();
        var sp = services.BuildServiceProvider();

        sp.GetService<IClaudeCode>().Should().NotBeNull();
        sp.GetService<ICliExecutor>().Should().NotBeNull();
        sp.GetService<IJsonSchemaGenerator>().Should().NotBeNull();
        sp.GetService<SchemaCache>().Should().NotBeNull();
        sp.GetService<ISessionStore>().Should().NotBeNull();
    }

    [Fact]
    public void AddClaudeCode_WithConfiguration_AppliesOptions()
    {
        var services = new ServiceCollection();
        services.AddClaudeCode(options =>
        {
            options.Model = "opus";
            options.MaxTurns = 5;
        });
        var sp = services.BuildServiceProvider();

        var claude = sp.GetRequiredService<IClaudeCode>();
        claude.Should().NotBeNull();
    }

    [Fact]
    public void AddClaudeCode_CustomSessionStore_RegistersCorrectly()
    {
        var services = new ServiceCollection();
        services.AddClaudeCode<CustomSessionStore>();
        var sp = services.BuildServiceProvider();

        sp.GetService<ISessionStore>().Should().BeOfType<CustomSessionStore>();
    }

    private class CustomSessionStore : ISessionStore
    {
        public Task SaveAsync(string key, ClaudeSessionData data, CancellationToken ct) => Task.CompletedTask;
        public Task<ClaudeSessionData?> LoadAsync(string key, CancellationToken ct) => Task.FromResult<ClaudeSessionData?>(null);
        public Task DeleteAsync(string key, CancellationToken ct) => Task.CompletedTask;
    }
}
