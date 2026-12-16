using System;
using System.Configuration;
using System.Collections.Specialized;
using Avalonia.Styling;
using Cards625.Avalonia.Views;

namespace Cards625.Avalonia.Services;
internal class ApplicationSettings
{
    private static NameValueCollection Settings => ConfigurationManager.AppSettings;
    
    private const string KeyTheme = "Theme";
    private const string ValueDefault = "Default";
    private const string ValueLight = "Light";
    private const string ValueDark = "Dark";
    
    public ApplicationSettings()
    {
        Set(KeyTheme, ValueDefault, true);
    }
    public void Load()
    {
        UpdateTheme(Theme);
    }

    public bool IsShowingName { get; set; } = true;
    public string Theme
    {
        get => Settings[KeyTheme] ?? ValueDefault;
        set 
        {
            UpdateTheme(value); 
            Set(KeyTheme, value);
        } 
    }

    private static void UpdateTheme(string variant)
    {
        MainWindow.Get().RequestedThemeVariant = variant switch
        {
            ValueDefault => ThemeVariant.Default,
            ValueLight => ThemeVariant.Light,
            ValueDark => ThemeVariant.Dark,
            _ => throw new NotSupportedException()
        };
    }
    private static void Set(string key, string value, bool init = false)
    {
        var configFile = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        var settings = configFile.AppSettings.Settings;
        if (settings[key] == null)
            settings.Add(key, value);
        else if (init)
            return;
        else
            settings[key].Value = value;

        configFile.Save(ConfigurationSaveMode.Modified);
        ConfigurationManager.RefreshSection(configFile.AppSettings.SectionInformation.Name);
    }
}
