using BepInEx;

namespace SwapTools;

[BepInAutoPlugin(id: "io.github.danielstegink.swaptools")]
public partial class SwapTools : BaseUnityPlugin
{
    /// <summary>
    /// Static instance for ease of reference
    /// </summary>
    internal static SwapTools instance;

    private void Awake()
    {
        // Put your initialization logic here
        instance = this;

        CheatManager.CanChangeEquipsAnywhere = true;

        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }

    /// <summary>
    /// Shared logger for external classes
    /// </summary>
    /// <param name="message"></param>
    internal void Log(string message)
    {
        Logger.LogInfo(message);
    }
}