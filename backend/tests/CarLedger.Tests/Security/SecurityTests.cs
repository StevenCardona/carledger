using System.Reflection;
using System.Text.RegularExpressions;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.Tests.Security;

/// <summary>
/// Static checks of the API surface. The running-API checks (401 without a token on every Swagger route, headers,
/// 413, 429 with Retry-After) are in backend/scripts/check-security.mjs.
/// </summary>
public class SecurityTests
{
    private static readonly Assembly WebApi = typeof(ApiController).Assembly;

    [Fact]
    public void EveryController_InheritsApiController()
    {
        List<string> others = WebApi.GetTypes()
            .Where(type => typeof(ControllerBase).IsAssignableFrom(type) && !type.IsAbstract && !typeof(ApiController).IsAssignableFrom(type))
            .Select(type => type.Name)
            .ToList();

        Assert.Empty(others);
    }

    [Fact]
    public void NoControllerOrAction_AllowsAnonymousAccess()
    {
        IEnumerable<Type> controllers = WebApi.GetTypes().Where(type => typeof(ApiController).IsAssignableFrom(type) && !type.IsAbstract);
        List<string> anonymous = [];
        foreach (Type controller in controllers)
        {
            if (controller.GetCustomAttribute<AllowAnonymousAttribute>() is not null)
            {
                anonymous.Add(controller.Name);
            }

            IEnumerable<MethodInfo> actions = controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);
            anonymous.AddRange(actions
                .Where(action => action.GetCustomAttribute<AllowAnonymousAttribute>() is not null)
                .Select(action => $"{controller.Name}.{action.Name}"));
        }

        Assert.Empty(anonymous);
    }

    [Fact]
    public void NoLogMessage_NamesADocumentNumberPlatePhoneOrImage()
    {
        string sourceFolder = Path.Combine(FindRepositoryRoot(), "backend", "src");
        Regex logCall = new(@"\.Log(Trace|Debug|Information|Warning|Error|Critical)\((?<arguments>[^;]*);", RegexOptions.Singleline);
        Regex sensitive = new(@"DocumentNumber|Plate|Phone|Image|FileKey|ApiKey", RegexOptions.IgnoreCase);
        List<string> offenders = [];
        foreach (string file in Directory.EnumerateFiles(sourceFolder, "*.cs", SearchOption.AllDirectories))
        {
            bool isBuildOutput = file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}") || file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}");
            if (isBuildOutput)
            {
                continue;
            }

            string text = File.ReadAllText(file);
            foreach (Match match in logCall.Matches(text))
            {
                if (sensitive.IsMatch(match.Groups["arguments"].Value))
                {
                    offenders.Add(Path.GetFileName(file));
                }
            }
        }

        Assert.Empty(offenders);
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? folder = new(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "AGENTS.md")))
        {
            folder = folder.Parent;
        }

        return folder?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }
}
