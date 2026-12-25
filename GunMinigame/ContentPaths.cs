using System.IO;
using BepInEx;

namespace GunMinigame
{
    public static class ContentPaths
    {
        public static string Resolve(string pluginLocation, string name)
        {
            string directory = Path.GetDirectoryName(pluginLocation);
            string legacy = Path.Combine(Paths.PluginPath, name);
            if (string.IsNullOrEmpty(directory))
                return legacy;

            string local = Path.Combine(directory, name);
            if (Directory.Exists(local) || File.Exists(local))
                return local;

            return Directory.Exists(legacy) || File.Exists(legacy) ? legacy : local;
        }
    }
}
