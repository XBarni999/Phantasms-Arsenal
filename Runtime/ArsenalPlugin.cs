using BepInEx;

namespace PhantasmsArsenal
{
    [BepInPlugin("ua.ncmod.phantasms-arsenal", "Phantasm's Arsenal", "1.1.15")]
    [BepInDependency("com.nikkorap.blueprinter", "2.0.1")]
    public sealed class ArsenalPlugin : BaseUnityPlugin
    {
        private AircraftMountCompatibility mountCompatibility;

        private void Awake()
        {
            mountCompatibility = new AircraftMountCompatibility(Logger);
            gameObject.AddComponent<ITGT.Display>();
            Logger.LogInfo("Phantasm's Arsenal 1.1.15: aircraft mount compatibility and I-TGT input.");
        }

        private void OnDestroy() => mountCompatibility?.Dispose();
    }
}
