
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
    
namespace Bookstore
{
    // Add WebOptimizer extension for bundling
    public static class WebOptimizerExtensions
    {
        public static IServiceCollection AddWebOptimizer(this IServiceCollection services, Action<WebOptimizerOptions> pipeline)
        {
            // This is a placeholder for the WebOptimizer functionality
            // In a real application, you would use the AspNetCore.WebOptimizer package
            return services;
        }
    }

    public class WebOptimizerOptions
    {
        // Placeholder for WebOptimizer options
    }

    // NLog extension method
    public static class NLogExtensions
    {
        public static ILoggingBuilder AddNLog(this ILoggingBuilder builder)
        {
            // This is a placeholder for NLog integration
            // In a real application, you would use the NLog.Web.AspNetCore package
            return builder;
        }
    }

        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add configuration sources
                builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddEnvironmentVariables();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Configure connection string
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection")
                    ?? "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews();

                // Register areas
                builder.Services.Configure<RouteOptions>(options => options.LowercaseUrls = true);

                // Add bundling services
                builder.Services.AddWebOptimizer(pipeline =>
                {
                    // Configure your bundles here similar to BundleConfig
                });

                // Add logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();
                builder.Logging.AddNLog();

                // Add application settings from Web.config
                builder.Services.Configure<AppSettings>(options =>
                {
                    options.Environment = builder.Configuration["Environment"] ?? "Development";
                    options.AuthenticationService = builder.Configuration["Services/Authentication"] ?? "local";
                    options.DatabaseService = builder.Configuration["Services/Database"] ?? "local";
                    options.FileService = builder.Configuration["Services/FileService"] ?? "local";
                    options.ImageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
                    options.LoggingService = builder.Configuration["Services/LoggingService"] ?? "local";
                    options.ClientValidationEnabled = bool.Parse(builder.Configuration["ClientValidationEnabled"] ?? "true");
                });

                //Added Services
                
                var app = builder.Build();
                
                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }
                
                app.UseHttpsRedirection();
                app.UseStaticFiles();
                
                //Added Middleware
                
                app.UseRouting();

                app.UseAuthorization();

                // Register filters similar to FilterConfig
                app.UseExceptionHandler(errorApp =>
                {
                    errorApp.Run(async context =>
                    {
                        var loggerFactory = app.Services.GetService<ILoggerFactory>();
                        var logger = loggerFactory.CreateLogger("GlobalExceptionHandler");
                        var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                        var exception = exceptionHandlerPathFeature?.Error;

                        logger.LogError(exception, "Unhandled exception");

                        await context.Response.WriteAsync("An error occurred. Please try again later.");
                    });
                });
                
                // Register routes similar to RouteConfig
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                app.MapAreaControllerRoute(
                    name: "areas",
                    areaName: "{area}",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
                
                app.Run();
            }
        }
        
        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }

        public class AppSettings
        {
            public string Environment { get; set; }
            public string AuthenticationService { get; set; }
            public string DatabaseService { get; set; }
            public string FileService { get; set; }
            public string ImageValidationService { get; set; }
            public string LoggingService { get; set; }
            public bool ClientValidationEnabled { get; set; }

            // Authentication settings
            public string CognitoLocalClientId { get; set; }
            public string CognitoAppRunnerClientId { get; set; }
            public string CognitoMetadataAddress { get; set; }
            public string CognitoDomain { get; set; }

            // File service settings
            public string FilesBucketName { get; set; }
            public string FilesCloudFrontDomain { get; set; }
        }
    }