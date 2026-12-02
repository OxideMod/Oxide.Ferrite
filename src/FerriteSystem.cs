using Ferrite;
using Ferrite.Host;

namespace Oxide.Core.Ferrite
{
    /// <summary>
    /// Receives the engine's frame tick and quit from the host
    /// </summary>
    internal sealed class FerriteSystem : IHostSystem
    {
        public void Update()
        {
            if (Interface.Oxide.IsShuttingDown)
            {
                return;
            }

            FerriteScript.RealtimeSinceStartup = Time.realtimeSinceStartup;
            Interface.Oxide.OnFrame(Time.deltaTime);
        }

        public void Quit()
        {
            FerriteScript.Shutdown();
        }
    }
}
