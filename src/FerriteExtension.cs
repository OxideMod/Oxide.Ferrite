using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Ferrite;
using Ferrite.Host;
using Ferrite.Mods;
using Oxide.Core.Extensions;
using Oxide.Core.Ferrite.Plugins;

namespace Oxide.Core.Ferrite
{
    /// <summary>
    /// The extension class that represents this extension
    /// </summary>
    public class FerriteExtension : Extension
    {
        internal static Assembly Assembly = Assembly.GetExecutingAssembly();
        internal static AssemblyName AssemblyName = Assembly.GetName();
        internal static VersionNumber AssemblyVersion = new VersionNumber(AssemblyName.Version.Major, AssemblyName.Version.Minor, AssemblyName.Version.Build);
        internal static string AssemblyAuthors = ((AssemblyCompanyAttribute)Attribute.GetCustomAttribute(Assembly, typeof(AssemblyCompanyAttribute), false)).Company;

        /// <summary>
        /// Gets whether this extension is a core extension
        /// </summary>
        public override bool IsCoreExtension => true;

        /// <summary>
        /// Gets the name of this extension
        /// </summary>
        public override string Name => "Ferrite";

        /// <summary>
        /// Gets the author of this extension
        /// </summary>
        public override string Author => AssemblyAuthors;

        /// <summary>
        /// Gets the version of this extension
        /// </summary>
        public override VersionNumber Version => AssemblyVersion;

        public override IEnumerable<string> GetPreprocessorDirectives() => new[] { "FERRITE" };

        internal override byte[] FixSource(string fileName, byte[] data, IEnumerable<string> symbols, IEnumerable<string> references)
        {
            string text = Encoding.UTF8.GetString(data);
            string fixedText = FerriteSourceFixer.Fix(fileName, text, symbols, references, LogWarning);
            if (fixedText == text)
            {
                return data;
            }

            return Encoding.UTF8.GetBytes(fixedText);
        }

        private static void LogWarning(string message) => Interface.Oxide.LogWarning(message);

        internal override byte[] FixAssembly(string fileName, byte[] data, IEnumerable<string> references)
        {
            string name = Path.GetFileNameWithoutExtension(fileName);
            AssemblyFixOptions options = new AssemblyFixOptions();
            foreach (string reference in references)
            {
                if (File.Exists(reference) || Directory.Exists(reference))
                {
                    options.References.Add(reference);
                }
            }

            AssemblyFixResult result = ModFix.FixAssembly(data, options);
            if (result.Refused)
            {
                Interface.Oxide.LogError($"{name} was not loaded because it uses what this server does not have: {string.Join("; ", result.Missing)}");
                return null;
            }

            if (result.Changed)
            {
                List<string> kinds = new List<string>();
                foreach (KeyValuePair<string, int> pair in result.Fixed)
                {
                    kinds.Add($"{pair.Key} x{pair.Value}");
                }

                string message = $"{name} was built for Unity and only loads because of the Ferrite compatibility fixer ({string.Join(", ", kinds)}). Update it to make it natively compatible with Ferrite";
                if (result.Warnings.Count > 0)
                {
                    message += $" It may still look up Unity types by name: {string.Join("; ", result.Warnings)}";
                }

                Interface.Oxide.LogWarning(message);
                return result.Assembly;
            }

            return data;
        }

        /// <summary>
        /// Initializes a new instance of the FerriteExtension class
        /// </summary>
        /// <param name="manager"></param>
        public FerriteExtension(ExtensionManager manager) : base(manager)
        {
        }

        /// <summary>
        /// Loads this extension
        /// </summary>
        public override void Load()
        {
            Interface.Oxide.LogInfo($"Engine version: {Application.unityVersion}");

            Manager.RegisterPluginLoader(new FerritePluginLoader());

            Interface.Oxide.RegisterEngineClock(() => FerriteScript.RealtimeSinceStartup);

            Interface.Oxide.RegisterJsonConverter(new FerriteMathConverter(), FerriteMathConverter.Types);

            FerriteScript.Create();

            EngineHost.Current.AddSystem(new FerriteSystem());
        }

        /// <summary>
        /// Loads plugin watchers used by this extension
        /// </summary>
        /// <param name="pluginDirectory"></param>
        public override void LoadPluginWatchers(string pluginDirectory)
        {
        }

        /// <summary>
        /// Called when all other extensions have been loaded
        /// </summary>
        public override void OnModLoad()
        {
        }
    }
}
