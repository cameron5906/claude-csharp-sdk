using ClaudeCode.SDK.Process;
using ClaudeCode.SDK.Sessions.Persistence;
using ClaudeCode.SDK.StructuredOutput.Schema;
using Microsoft.Extensions.DependencyInjection;

namespace ClaudeCode.SDK;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddClaudeCode(
        this IServiceCollection services,
        Action<ClaudeCodeOptions>? configure = null)
    {
        if (configure is not null)
            services.Configure(configure);

        services.AddSingleton<SchemaCache>();
        services.AddSingleton<IJsonSchemaGenerator, ReflectionSchemaGenerator>();
        services.AddSingleton<ICliExecutor>(sp =>
        {
            var options = sp.GetService<Microsoft.Extensions.Options.IOptions<ClaudeCodeOptions>>();
            var path = options?.Value.ClaudePath ?? "claude";
            return new CliExecutor(path);
        });
        services.AddSingleton<IClaudeCode, ClaudeCode>();
        services.AddTransient<ISessionStore, InMemorySessionStore>();

        return services;
    }

    public static IServiceCollection AddClaudeCode<TStore>(
        this IServiceCollection services,
        Action<ClaudeCodeOptions>? configure = null)
        where TStore : class, ISessionStore
    {
        if (configure is not null)
            services.Configure(configure);

        services.AddSingleton<SchemaCache>();
        services.AddSingleton<IJsonSchemaGenerator, ReflectionSchemaGenerator>();
        services.AddSingleton<ICliExecutor>(sp =>
        {
            var options = sp.GetService<Microsoft.Extensions.Options.IOptions<ClaudeCodeOptions>>();
            var path = options?.Value.ClaudePath ?? "claude";
            return new CliExecutor(path);
        });
        services.AddSingleton<IClaudeCode, ClaudeCode>();
        services.AddTransient<ISessionStore, TStore>();

        return services;
    }
}
