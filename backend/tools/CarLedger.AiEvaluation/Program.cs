using CarLedger.AiEvaluation;
using CarLedger.Application.Shared.Ai;
using CarLedger.Infrastructure.Ai;
using CarLedger.Infrastructure.Documents;
using DotNetEnv;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Runtime.Versioning;
using System.Text.Json;

[assembly: SupportedOSPlatform("windows")]
[assembly: SupportedOSPlatform("linux")]

// Re-run with: dotnet run --project backend/tools/CarLedger.AiEvaluation
//   --documents <folder>   folder with the pictures and expected.json (default: docs/documents)
//   --only <Provider>      run only the entries of that provider (LmKit, OpenAi, Anthropic)
//   --show-values          print read and expected values of wrong fields (personal data)
//   --list-models          list the local models that can read pictures, then exit
Env.TraversePath().Load();

string[] arguments = args;
if (arguments.Contains("--list-models"))
{
    ModelCatalog.PrintVisionModels(Console.Out);
    return;
}

string documentsFolder = GetOption(arguments, "--documents") ?? FindDefaultDocumentsFolder();
string? onlyProvider = GetOption(arguments, "--only");
bool showValues = arguments.Contains("--show-values");

IConfigurationRoot configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("evaluation.json")
    .AddJsonFile("prompts.json")
    .AddEnvironmentVariables()
    .Build();

EvaluationSettings evaluationSettings = configuration.GetSection("Evaluation").Get<EvaluationSettings>()!;
PromptSettings promptSettings = configuration.GetSection("Prompts").Get<PromptSettings>()!;

string expectedPath = Path.Combine(documentsFolder, "expected.json");
if (!File.Exists(expectedPath))
{
    Console.Error.WriteLine($"Missing {expectedPath}. See backend/tools/CarLedger.AiEvaluation/expected.example.json.");
    Environment.ExitCode = 1;
    return;
}

JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };
ExpectedSet expectedSet = JsonSerializer.Deserialize<ExpectedSet>(File.ReadAllText(expectedPath), jsonOptions)!;

using ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
{
    builder.SetMinimumLevel(LogLevel.Warning);
    builder.AddSimpleConsole();
});

foreach (EvaluationRun run in evaluationSettings.Runs)
{
    bool isSkippedByFilter = onlyProvider is not null
        && !run.Provider.ToString().Equals(onlyProvider, StringComparison.OrdinalIgnoreCase);
    if (isSkippedByFilter)
    {
        continue;
    }

    string runTitle = $"{run.Provider} · {run.Model}";
    AiSettings aiSettings = new()
    {
        Provider = run.Provider,
        Model = run.Model,
        GpuLayers = run.GpuLayers,
        ApiKey = configuration[$"Ai:{run.Provider}:ApiKey"],
        RequestTimeoutSeconds = evaluationSettings.RequestTimeoutSeconds
    };

    try
    {
        aiSettings.Validate();
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine();
        Console.WriteLine($"## {runTitle}");
        Console.WriteLine($"Skipped: {exception.Message}");
        continue;
    }

    DocumentReadingRunner runner = RunnerFactory.Create(aiSettings, promptSettings, loggerFactory, out IDisposable? modelToDispose);
    List<DocumentOutcome> outcomes = [];

    try
    {
        foreach (ExpectedDocument document in expectedSet.Documents)
        {
            List<AiImage> images = LoadImages(documentsFolder, document);
            DocumentOutcome outcome = await runner.RunAsync(document, images, CancellationToken.None);
            outcomes.Add(outcome);
        }
    }
    finally
    {
        modelToDispose?.Dispose();
    }

    ReportWriter.Write(runTitle, outcomes, showValues, Console.Out);
}

static List<AiImage> LoadImages(string documentsFolder, ExpectedDocument document)
{
    List<AiImage> images = [];

    foreach (string fileName in document.Files)
    {
        byte[] fileBytes = File.ReadAllBytes(Path.Combine(documentsFolder, fileName));
        images.AddRange(DocumentImageLoader.Load(fileBytes, fileName));
    }

    return images;
}

static string? GetOption(string[] arguments, string name)
{
    int index = Array.IndexOf(arguments, name);
    if (index < 0 || index + 1 >= arguments.Length)
    {
        return null;
    }

    return arguments[index + 1];
}

static string FindDefaultDocumentsFolder()
{
    DirectoryInfo? directory = new(AppContext.BaseDirectory);
    while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "AGENTS.md")))
    {
        directory = directory.Parent;
    }

    string repositoryRoot = directory?.FullName ?? Directory.GetCurrentDirectory();

    return Path.Combine(repositoryRoot, "docs", "documents");
}
