using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SumeroAkkadian.CuneiformGenerator.Domain.Transliterators;
using SumeroAkkadian.CuneiformGenerator.Domain.Enums;
using SumeroAkkadian.CuneiformGenerator.Domain.Transliterators.Factory;
using SumeroAkkadian.CuneiformGenerator.Domain.Transliterators.StrategyPatterns;
using ITransliterationStrategy = SumeroAkkadian.CuneiformGenerator.Domain.Transliterators.StrategyPatterns.ITransliterationStrategy;

namespace SumeroAkkadian.CuneiformGenerator
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Build configuration
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Setup DI
            var services = new ServiceCollection();
            services.AddSingleton<ITransliterationStrategy, CuneiformTransliterationStrategy>();
            services.AddSingleton<ITransliterationStrategy, GreekTransliterationStrategy>();
            services.AddSingleton<ITransliterationStrategy, CyrillicTransliterationStrategy>();
            services.AddSingleton<CuneiformTransliterationStrategy>();
            services.AddSingleton<GreekTransliterationStrategy>();
            services.AddSingleton<CyrillicTransliterationStrategy>();
            services.AddSingleton<GeezTransliterationStrategy>();
            services.AddSingleton<KanaTransliterationStrategy>();
            services.AddSingleton<PhoenicianTransliterationStrategy>();
            
            // Register more strategies here as needed, e.g.:
            // services.AddSingleton<GreekTransliterationStrategy>();
            string defaultStrategyKey = config["DefaultTransliterationStrategy"] ?? "Cuneiform";
            services.AddSingleton<ITransliterationStrategyFactory>(sp => new TransliterationStrategyFactory(sp, defaultStrategyKey));
            services.AddSingleton(config);
            services.AddTransient<MainPageForm>();
            var provider = services.BuildServiceProvider();

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(provider.GetRequiredService<MainPageForm>());
        }
    }
}