using System;
using System.Net.Http;
using Microsoft.Extensions.Logging;

namespace Velvet_Enterprise
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

            // Register user service - use HTTP-backed Supabase service when SUPABASE env is configured, otherwise use in-memory
            var supabaseUrl = Environment.GetEnvironmentVariable("SUPABASE_URL");
            var supabaseKey = Environment.GetEnvironmentVariable("SUPABASE_KEY");
            if (!string.IsNullOrEmpty(supabaseUrl) && !string.IsNullOrEmpty(supabaseKey))
            {
                // Register a simple HttpClient configured for Supabase
                builder.Services.AddScoped<HttpClient>(sp =>
                {
                    var client = new HttpClient();
                    client.BaseAddress = new Uri(supabaseUrl);
                    client.DefaultRequestHeaders.Add("apiKey", supabaseKey);
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {supabaseKey}");
                    return client;
                });

                builder.Services.AddScoped<Velvet_Enterprise.Services.SupabaseUserService>();
                builder.Services.AddScoped<Velvet_Enterprise.Services.IUserService>(sp => sp.GetRequiredService<Velvet_Enterprise.Services.SupabaseUserService>());
            }
            else
            {
                builder.Services.AddSingleton<Velvet_Enterprise.Services.IUserService, Velvet_Enterprise.Services.InMemorySupabaseUserService>();
            }

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
