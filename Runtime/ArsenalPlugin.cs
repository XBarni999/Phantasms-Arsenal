using BepInEx;

namespace PhantasmsArsenal
{
    [BepInPlugin("ua.ncmod.phantasms-arsenal", "Phantasm's Arsenal", "1.1.16")]
    [BepInDependency("com.nikkorap.blueprinter", "2.0.1")]
    public sealed class ArsenalPlugin : BaseUnityPlugin
    {
        private AircraftMountCompatibility mountCompatibility;

        private void Awake()
        {
            mountCompatibility = new AircraftMountCompatibility(Logger);
            gameObject.AddComponent<ITGT.Display>();
            Logger.LogInfo("Phantasm's Arsenal 1.1.16: HAVE DASH II and aircraft mount compatibility.");
        }

        private void OnDestroy() => mountCompatibility?.Dispose();
    }
}
