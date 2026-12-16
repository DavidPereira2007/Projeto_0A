using BackEnd.Repository;
using BackEnd.Services;
using Microsoft.Extensions.DependencyInjection;
using System.CommandLine;
using CLI.Commands;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);

        using var serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });

        var rootCommand = new RootCommand("Aplicativo de linha de comando para organizar estudos.");

        rootCommand.Subcommands.Add(CreateStudy.Create(serviceProvider.GetRequiredService<StudyService>()));
        rootCommand.Subcommands.Add(GetAllStudies.Create(serviceProvider.GetRequiredService<StudyService>()));
        rootCommand.Subcommands.Add(DeleteStudy.Create(serviceProvider.GetRequiredService<StudyService>()));
        rootCommand.Subcommands.Add(ModifyStudy.Create(serviceProvider.GetRequiredService<StudyService>()));
        rootCommand.Subcommands.Add(CreateTopic.Create(
            serviceProvider.GetRequiredService<StudyService>(),
            serviceProvider.GetRequiredService<TopicService>()));
        rootCommand.Subcommands.Add(GetAllTopics.Create(
            serviceProvider.GetRequiredService<StudyService>(),
            serviceProvider.GetRequiredService<TopicService>()));
        rootCommand.Subcommands.Add(DeleteTopic.Create(
            serviceProvider.GetRequiredService<StudyService>(),
            serviceProvider.GetRequiredService<TopicService>()));
        rootCommand.Subcommands.Add(ModifyTopic.Create(
            serviceProvider.GetRequiredService<StudyService>(),
            serviceProvider.GetRequiredService<TopicService>()));



        return rootCommand.Parse(args).Invoke();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<IRepository<User>>(_ =>
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrWhiteSpace(localAppData))
            {
                throw new InvalidOperationException("Não foi possível localizar a pasta de dados local do usuário.");
            }

            var dataDirectory = Path.Combine(localAppData, "Projeto_0A");
            Directory.CreateDirectory(dataDirectory);

            return new JsonRepository<User>(Path.Combine(dataDirectory, "studies.json"));
        });
        services.AddSingleton<RepositoryService>();
        services.AddSingleton<StudyService>();
        services.AddSingleton<TopicService>();
    }
}