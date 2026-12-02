using System;
using System.Collections.Generic;
using System.Reflection;
using Ferrite;
using Ferrite.Host;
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
