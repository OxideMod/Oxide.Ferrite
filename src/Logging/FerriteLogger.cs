using System.Threading;
using Ferrite;
using Logger = Oxide.Core.Logging.Logger;
using LogType = Oxide.Core.Logging.LogType;

namespace Oxide.Core.Ferrite.Logging
{
    /// <summary>
    /// A logger that writes to the engine console
    /// </summary>
    public sealed class FerriteLogger : Logger
    {
        private readonly Thread mainThread = Thread.CurrentThread;

        /// <summary>
        /// Initializes a new instance of the FerriteLogger class
        /// </summary>
        public FerriteLogger() : base(true)
        {
        }

        /// <summary>
        /// Immediately writes a message to the engine console
        /// </summary>
        /// <param name="message"></param>
        protected override void ProcessMessage(LogMessage message)
        {
            if (Thread.CurrentThread != mainThread && !Interface.Oxide.IsShuttingDown)
            {
                Interface.Oxide.NextTick(() => ProcessMessage(message));
                return;
            }

            switch (message.Type)
            {
                case LogType.Error:
                    Debug.LogError(message.ConsoleMessage);
                    break;

                case LogType.Warning:
                    Debug.LogWarning(message.ConsoleMessage);
                    break;

                default:
                    Debug.Log(message.ConsoleMessage);
                    break;
            }
        }
    }
}
