using System.Diagnostics;
using LMKit.Global;
using LMKit.Model;
using Microsoft.Extensions.Logging;

namespace CarLedger.Infrastructure.Ai.LmKit;

/// <summary>
/// The local vision model, loaded once and shared. The first run downloads the model files to LM-Kit's model
/// folder (%LOCALAPPDATA%); later runs load them from there.
/// </summary>
public sealed class LmKitModel : IDisposable
{
    public LmKitModel(AiSettings aiSettings, ILogger<LmKitModel> logger)
    {
        // Starts LM-Kit's native runtime; it must run before any model is loaded.
        Runtime.Initialize();
        logger.LogInformation(
            "LM-Kit {Version} backend {Backend} (GPU support: {HasGpuSupport}).",
            Runtime.Version,
            Runtime.Backend,
            Runtime.HasGpuSupport);

        Stopwatch loadStopwatch = Stopwatch.StartNew();
        LM.DeviceConfiguration deviceConfiguration = new();
        if (aiSettings.GpuLayers is not null)
        {
            deviceConfiguration.GpuLayerCount = aiSettings.GpuLayers.Value;
        }

        Model = LM.LoadFromModelID(aiSettings.Model, deviceConfiguration: deviceConfiguration);

        logger.LogInformation(
            "Loaded model {ModelId} in {Seconds:F1}s ({GpuLayers}/{TotalLayers} layers on GPU).",
            aiSettings.Model,
            loadStopwatch.Elapsed.TotalSeconds,
            Model.GpuLayerCount,
            Model.LayerCount);
    }

    public LM Model { get; }

    public void Dispose()
    {
        Model.Dispose();
    }
}
