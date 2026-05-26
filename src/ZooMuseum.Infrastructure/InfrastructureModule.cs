using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ZooMuseum.Application.Common;
using ZooMuseum.Infrastructure.AiGateway;
using ZooMuseum.Infrastructure.Documents;
using ZooMuseum.Infrastructure.Persistence;
using ZooMuseum.Infrastructure.Persistence.Ef;
using ZooMuseum.Infrastructure.TelegramPipeline;

namespace ZooMuseum.Infrastructure;

public static class InfrastructureModule
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── База данных ───────────────────────────────────────────────────────
        services.AddDbContext<MuseumDbContext>(opt =>
            opt.UseNpgsql(configuration.GetConnectionString("Museum")));

        services.AddScoped<ISpecimenStore, PostgresSpecimenStore>();
        services.AddSingleton<ISessionStore, InMemorySessionStore>();

        // ── Выбор AI провайдера через конфиг ─────────────────────────────────
        var aiProvider = configuration["AI:Provider"] ?? "gemini";

        if (aiProvider == "ollama")
        {
            var ollamaSettings = new OllamaSettings();
            configuration.GetSection("Ollama").Bind(ollamaSettings);
            services.AddSingleton(ollamaSettings);

            services.AddHttpClient("ollama", http =>
            {
                http.BaseAddress = new Uri(ollamaSettings.BaseUrl);
                http.Timeout = TimeSpan.FromSeconds(120);
            });

            services.AddScoped<IAiResponder>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                var http = factory.CreateClient("ollama");
                var settings = sp.GetRequiredService<OllamaSettings>();
                return new OllamaResponder(http, settings);
            });
        }
        else
        {
            // Gemini по умолчанию
            services.Configure<OpenAiSettings>(configuration.GetSection("Gemini"));

            services.AddHttpClient("gemini", http =>
            {
                http.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
                http.Timeout = TimeSpan.FromSeconds(30);
            });

            services.AddScoped<IAiResponder>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                var http = factory.CreateClient("gemini");
                var opts = sp.GetRequiredService<IOptions<OpenAiSettings>>();
                return new GeminiChatResponder(http, opts);
            });
        }

        // ── Supabase + DocumentRegistry (база знаний) ─────────────────────────
        var supabaseSettings = new SupabaseSettings();
        configuration.GetSection("Supabase").Bind(supabaseSettings);
        services.AddSingleton(supabaseSettings);

        services.AddHttpClient("supabase", http =>
        {
            http.BaseAddress = new Uri(
                supabaseSettings.Url.TrimEnd('/') + "/");
            http.Timeout = TimeSpan.FromSeconds(30);
        });

        // Загружаем документы один раз при старте → singleton
        services.AddSingleton<IKnowledgeBase>(sp =>
        {
            var factory = sp.GetRequiredService<IHttpClientFactory>();
            var http = factory.CreateClient("supabase");
            var logger = sp.GetRequiredService<ILogger<SupabaseDocumentLoader>>();
            var loader = new SupabaseDocumentLoader(http, supabaseSettings, logger);

            // Синхронная загрузка при старте приложения
            var chunks = loader.LoadAllAsync().GetAwaiter().GetResult();
            return new DocumentRegistry(chunks);
        });

        // ── Telegram pipeline ─────────────────────────────────────────────────
        services.AddScoped<UpdateDispatcher>();
        services.AddScoped<TelegramOutbox>();

        return services;
    }
}