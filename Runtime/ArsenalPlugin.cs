using BepInEx;

namespace PhantasmsArsenal
{
    [BepInPlugin("ua.ncmod.phantasms-arsenal", "Phantasm's Arsenal", "1.1.19")]
    [BepInDependency("com.nikkorap.blueprinter", "2.2.0")]
    public sealed class ArsenalPlugin : BaseUnityPlugin
    {
        private AircraftMountCompatibility mountCompatibility;
        private ExperimentalMissiles experimentalMissiles;

        private void Awake()
        {
            mountCompatibility = new AircraftMountCompatibility(Logger);
            experimentalMissiles = new ExperimentalMissiles(Logger);
            gameObject.AddComponent<ITGT.Display>();
            Logger.LogInfo("Phantasm's Arsenal 1.1.19: Nuclear Option 0.35 runtime.");
        }

        private void OnDestroy()
        {
            experimentalMissiles?.Dispose();
            mountCompatibility?.Dispose();
        }
    }
}
