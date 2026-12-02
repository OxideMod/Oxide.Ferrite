using Ferrite;
using Oxide.Core.Ferrite.Logging;
using Oxide.Core.Plugins;

namespace Oxide.Core.Ferrite.Plugins
{
    /// <summary>
    /// The core Ferrite plugin
    /// </summary>
    public class FerriteCore : CSPlugin
    {
        private FerriteLogger logger;

        /// <summary>
        /// Initializes a new instance of the FerriteCore class
        /// </summary>
        public FerriteCore()
        {
            Title = "Ferrite";
            Author = FerriteExtension.AssemblyAuthors;
            Version = FerriteExtension.AssemblyVersion;
        }

        /// <summary>
        /// Called when the it's safe to initialize logging
        /// </summary>
        [HookMethod("InitLogging")]
        private void InitLogging()
        {
            Interface.Oxide.NextTick(() =>
            {
                logger = new FerriteLogger();
                Interface.Oxide.RootLogger.AddLogger(logger);
                Interface.Oxide.RootLogger.DisableCache();
            });
        }

        #region Console/Logging

        /// <summary>
        /// Prints an info message to the server console/log
        /// </summary>
        /// <param name="message"></param>
        public void Print(string message) => Debug.Log(message);

        /// <summary>
        /// Prints a warning message to the server console/log
        /// </summary>
        /// <param name="message"></param>
        public void PrintWarning(string message) => Debug.LogWarning(message);

        /// <summary>
        /// Prints an error message to the server console/log
        /// </summary>
        /// <param name="message"></param>
        public void PrintError(string message) => Debug.LogError(message);

        #endregion Console/Logging
    }
}
