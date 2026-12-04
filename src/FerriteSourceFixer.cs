using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Ferrite.Mods;

namespace Oxide.Core.Ferrite
{
    /// <summary>
    /// Applies the Ferrite compatibility fixes to plugin sources before they are compiled
    /// </summary>
    public static class FerriteSourceFixer
    {
        private static readonly Regex UnityUsing = new Regex(@"^([ \t]*using[ \t]+UnityEngine[ \t]*;)", RegexOptions.Multiline);
        private static readonly Regex FerriteUsing = new Regex(@"^[ \t]*using[ \t]+Ferrite[ \t]*;", RegexOptions.Multiline);
        private const int MaxRemovedLines = 64;
        private static bool MissingReferenceLogged;

        /// <summary>
        /// Adds the Ferrite using directive to a plugin source and applies the Ferrite compatibility fixes, keeping its line numbers
        /// </summary>
        /// <param name="fileName">The plugin file name</param>
        /// <param name="text">The plugin source</param>
        /// <param name="symbols">The preprocessor symbols the plugin is compiled with</param>
        /// <param name="references">The file paths of the assemblies the plugin is compiled against</param>
        /// <param name="warn">Receives each warning message</param>
        public static string Fix(string fileName, string text, IEnumerable<string> symbols, IEnumerable<string> references, Action<string> warn)
        {
            if (UnityUsing.IsMatch(text) && !FerriteUsing.IsMatch(text))
            {
                text = UnityUsing.Replace(text, "$1 using Ferrite;", 1);
                warn($"Plugin {fileName} only compiles because Oxide added 'using Ferrite;'. Add it to the plugin to make it natively compatible with Ferrite (wrap it in '#if FERRITE' to keep Unity support)");
            }

            SourceFixOptions options = new SourceFixOptions { ReferencesOnly = true, Defines = symbols.ToList() };
            foreach (string file in references)
            {
                options.References.Add(file);
            }

            SourceFixResult result;
            try
            {
                result = ModFix.FixSource(fileName, text, options);
            }
            catch (FileNotFoundException ex)
            {
                if (!MissingReferenceLogged)
                {
                    MissingReferenceLogged = true;
                    warn($"Plugins are compiled without the Ferrite source fixer because {ex.FileName} no longer exists");
                }

                return text;
            }

            foreach (SourceFinding finding in result.Left)
            {
                if (finding.Rule == "ModFix")
                {
                    warn($"Ferrite source fixer, plugin {fileName}: {finding.Message}");
                    break;
                }
            }

            string mapped = MapLines(text, result.Text);
            if (result.Changed && ReferenceEquals(mapped, text))
            {
                warn($"Plugin {fileName} was not fixed by the Ferrite source fixer because the fix would move its line numbers");
            }
            else if (result.Changed)
            {
                List<string> rules = new List<string>();
                foreach (KeyValuePair<string, int> rule in result.Fixed)
                {
                    rules.Add($"{rule.Key} x{rule.Value}");
                }

                warn($"Plugin {fileName} only compiles because of the Ferrite compatibility fixer ({string.Join(", ", rules)}). Update it to make it natively compatible with Ferrite");
            }

            return mapped;
        }

        private static string MapLines(string original, string fixedText)
        {
            string[] a = original.Split('\n');
            string[] b = fixedText.Split('\n');
            if (a.Length == b.Length)
            {
                return fixedText;
            }

            List<string> output = new List<string>();
            int i = 0, j = 0;
            while (j < b.Length)
            {
                if (i < a.Length && a[i] == b[j])
                {
                    output.Add(b[j++]);
                    i++;
                    continue;
                }

                int delete = 1;
                while (delete < MaxRemovedLines && i + delete < a.Length && a[i + delete] != b[j])
                {
                    delete++;
                }

                if (i + delete < a.Length && a[i + delete] == b[j])
                {
                    for (int k = 0; k < delete; k++)
                    {
                        output.Add(string.Empty);
                    }

                    i += delete;
                }
                else
                {
                    output.Add(b[j++]);
                    i++;
                }
            }

            while (output.Count < a.Length)
            {
                output.Add(string.Empty);
            }

            return output.Count == a.Length ? string.Join("\n", output) : original;
        }
    }
}
