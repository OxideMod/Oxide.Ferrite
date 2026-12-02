using Ferrite;

namespace Oxide.Core.Ferrite
{
    /// <summary>
    /// The MonoBehaviour that holds Oxide's GameObject and captures engine exceptions
    /// </summary>
    public class FerriteScript : MonoBehaviour
    {
        public static GameObject Instance { get; private set; }

        public static float RealtimeSinceStartup { get; internal set; }

        public static void Create()
        {
            Instance = new GameObject("Oxide.Core.Ferrite");
            DontDestroyOnLoad(Instance);
            Instance.AddComponent<FerriteScript>();
        }

        private OxideMod oxideMod;

        private void Awake()
        {
            RealtimeSinceStartup = Time.realtimeSinceStartup;

            oxideMod = Interface.Oxide;

            Application.logMessageReceived += LogMessageReceived;
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= LogMessageReceived;

            if (oxideMod.IsShuttingDown)
            {
                return;
            }

            oxideMod.LogWarning("The Oxide Ferrite Script was destroyed (creating a new instance)");
            oxideMod.NextTick(Create);
        }

        private void OnApplicationQuit()
        {
            Shutdown();
        }

        internal static void Shutdown()
        {
            if (!Interface.Oxide.IsShuttingDown)
            {
                Interface.Call("OnServerShutdown");
                Interface.Oxide.OnFrame(0f);
                Interface.Oxide.OnShutdown();
            }
        }

        private void LogMessageReceived(string message, string stackTrace, LogType type)
        {
            if (type == LogType.Exception)
            {
                RemoteLogger.Exception(message, stackTrace);
            }
        }
    }
}
