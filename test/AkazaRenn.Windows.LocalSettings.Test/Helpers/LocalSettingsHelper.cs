using Windows.Storage;

namespace AkazaRenn.Windows.LocalSettings.Test.Helpers;

public static class LocalSettingsHelper
{
    public static void DeleteAllSettings()
    {
        ApplicationData.Current.LocalSettings.Values.Clear();
    }
}
