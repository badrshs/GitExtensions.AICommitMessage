using System;
using System.Windows.Forms;
using GitExtensions.Extensibility.Settings;

namespace GitExtensions.AICommitMessage
{
    // Keep optional values blank in the editor and distinguish first-run suggestions from saved defaults.
    internal sealed class GenerationSetting(StringSetting setting, TextBox input,
        Func<SettingsSource, string> effectiveValue) : ISetting, ISettingControlBinding
    {
        public string Name => setting.Name;
        public string Caption => setting.Caption;

        public ISettingControlBinding CreateControlBinding() => this;
        public ISetting GetSetting() => this;
        public Control GetControl() => input;
        string ISettingControlBinding.Caption() => Caption;

        public void LoadSetting(SettingsSource settings)
            => input.Text = settings.SettingLevel == SettingLevel.Effective ? effectiveValue(settings) : setting[settings];

        public void SaveSetting(SettingsSource settings)
        {
            string value = input.Text.Trim();
            if (settings.SettingLevel == SettingLevel.Effective)
            {
                if (value.Length == 0)
                {
                    value = setting.DefaultValue;
                }

                if (value == (setting[settings] ?? string.Empty))
                {
                    return;
                }
            }

            setting[settings] = value.Length == 0 ? null : value;
        }
    }
}
