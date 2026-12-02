using System;
using Oxide.Core.Plugins;

namespace Oxide.Core.Ferrite.Plugins
{
    /// <summary>
    /// Responsible for loading Ferrite core plugins
    /// </summary>
    public class FerritePluginLoader : PluginLoader
    {
        public override Type[] CorePlugins => new[] { typeof(FerriteCore) };
    }
}
