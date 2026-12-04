namespace AkazaRenn.Windows.LocalSettings;

/// <summary>
/// Generates persistence and a typed changed event for a partial property.
/// </summary>
/// <remarks>
/// The property initializer supplies the fallback used when no compatible value is stored.
/// </remarks>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ObservableSettingAttribute : Attribute
{
    /// <param name="raiseEvent">
    /// Whether to generate and raise the property's typed changed event.
    /// </param>
    public ObservableSettingAttribute(bool raiseEvent = true)
    {
    }
}
