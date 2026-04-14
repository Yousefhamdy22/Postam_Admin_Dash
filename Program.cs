using Admin_Dash.Components;
using Admin_Dash.Services.Abstraction;
using Admin_Dash.Services.Implementtation;

namespace Admin_Dash
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            // Register local services
            builder.Services.AddSingleton<INotificationService, NotificationService>();
            builder.Services.AddScoped<IModalService, ModalService>();
            builder.Services.AddScoped<IPackageService, PackageService>();
            builder.Services.AddScoped<IPostamApiService, PostamApiService>();
           
            builder.Services.AddScoped<NavigationHelper>();

            // Register HttpClient for Postam API
            var apiBaseUrl = builder.Configuration["PostamApi:BaseUrl"] ?? "http://localhost:5174";
            
            builder.Services.AddHttpClient<IPostamApiService, PostamApiService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            })
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                var handler = new HttpClientHandler();
                // Only bypass SSL validation in Development
                if (builder.Environment.IsDevelopment())
                {
                    handler.ServerCertificateCustomValidationCallback = 
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
                }
                return handler;
            });


            builder.Services.AddHttpClient<IPackageService, PackageService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            })
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                var handler = new HttpClientHandler();
                // Only bypass SSL validation in Development
                if (builder.Environment.IsDevelopment())
                {
                    handler.ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
                }
                return handler;
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
