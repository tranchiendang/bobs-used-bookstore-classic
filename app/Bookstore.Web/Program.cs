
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
using System.Data.Entity.SqlServer;
using System.Data.Entity;
using Newtonsoft.Json;
using WebOptimizer;

    namespace Bookstore
    {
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

                // Configure connection string from Web.config
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection")
                    ?? "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

                // Entity Framework 6 doesn't require explicit service registration

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews()
                    .AddNewtonsoftJson(options => {
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    });

                // Register areas
                builder.Services.AddMvc()
                    .AddMvcOptions(options => {
                        // Configure global filters if needed
                    });

                // Add bundling services (alternative to BundleConfig)
                builder.Services.AddWebOptimizer(pipeline => {
                    // Configure bundles here
                });

                // Configure logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();

                // Add application settings from Web.config
                builder.Services.Configure<AppSettings>(options => {
                    options.ClientValidationEnabled = true;
                    options.Environment = builder.Configuration["Environment"] ?? "Development";
                    options.ServicesAuthentication = builder.Configuration["Services/Authentication"] ?? "local";
                    options.ServicesDatabase = builder.Configuration["Services/Database"] ?? "local";
                    options.ServicesFileService = builder.Configuration["Services/FileService"] ?? "local";
                    options.ServicesImageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
                    options.ServicesLoggingService = builder.Configuration["Services/LoggingService"] ?? "local";
                    options.AuthenticationCognitoLocalClientId = builder.Configuration["Authentication/Cognito/LocalClientId"];
                    options.AuthenticationCognitoAppRunnerClientId = builder.Configuration["Authentication/Cognito/AppRunnerClientId"];
                    options.AuthenticationCognitoMetadataAddress = builder.Configuration["Authentication/Cognito/MetadataAddress"];
                    options.AuthenticationCognitoCognitoDomain = builder.Configuration["Authentication/Cognito/CognitoDomain"];
                    options.FilesBucketName = builder.Configuration["Files/BucketName"];
                    options.FilesCloudFrontDomain = builder.Configuration["Files/CloudFrontDomain"];
                });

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

                // Use WebOptimizer middleware (alternative to BundleConfig)
                app.UseWebOptimizer();

                app.UseRouting();

                app.UseAuthorization();

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Register area routes
                app.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Global error handling
                app.Use(async (context, next) => {
                    try
                    {
                        await next();
                    }
                    catch (Exception ex)
                    {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogError(ex, "An unhandled exception occurred");
                        throw;
                    }
                });

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }

        public class AppSettings
        {
            public bool ClientValidationEnabled { get; set; }
            public string Environment { get; set; }
            public string ServicesAuthentication { get; set; }
            public string ServicesDatabase { get; set; }
            public string ServicesFileService { get; set; }
            public string ServicesImageValidationService { get; set; }
            public string ServicesLoggingService { get; set; }
            public string AuthenticationCognitoLocalClientId { get; set; }
            public string AuthenticationCognitoAppRunnerClientId { get; set; }
            public string AuthenticationCognitoMetadataAddress { get; set; }
            public string AuthenticationCognitoCognitoDomain { get; set; }
            public string FilesBucketName { get; set; }
            public string FilesCloudFrontDomain { get; set; }
        }
    }
