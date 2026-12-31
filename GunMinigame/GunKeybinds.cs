using System.Collections.Generic;
using UnityEngine;

namespace GunMinigame
{
    public static class GunKeybinds
    {
        internal const string Rack = "marksmanrack";
        internal const string Unload = "marksmanunload";
        internal const string ToggleWindow = "gunminigame.togglewindow";

        private static readonly Dictionary<string, KeyCode> defaults = new Dictionary<string, KeyCode>
        {
            [Rack] = KeyCode.E,
            [Unload] = KeyCode.G,
            [ToggleWindow] = KeyCode.H
        };

        // The bundled plugin registers its own controls during Awake.
        public static void Register(string name, KeyCode defaultKey) => defaults[name] = defaultKey;

        internal static void AddDefaults(List<Setting> settings)
        {
            foreach (var bind in defaults)
            {
                // Full releases already provide the marksman controls.
                if (settings.Exists(setting => setting.name == bind.Key)) continue;
                settings.Add(new SettingKeybind
                {
                    name = bind.Key,
                    value = bind.Value,
                    category = Setting.SettingCategory.Input
                });
            }
        }

        private static SettingKeybind Find(string name)
            => Settings.settings?.Find(setting => setting.name == name) as SettingKeybind;

        internal static void Restore()
        {
            // Together can load settings before either plugin registers its defaults.
            if (Settings.settings == null) return;
            foreach (string name in defaults.Keys)
            {
                if (Find(name) != null) continue;
                Debug.Log($"[GunMinigame] Reloading game settings to register missing keybind '{name}'.");
                Settings.LoadSettings();
                break;
            }

            foreach (string name in defaults.Keys)
            {
                var bind = Find(name);
                if (bind == null)
                    Debug.LogWarning($"[GunMinigame] Missing keybind '{name}' after settings load.");
                else if (KeyBinds.GetBind(name) != bind.value)
                    KeyBinds.CacheBind(bind);
            }
        }
    }
}
