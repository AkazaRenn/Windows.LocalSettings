namespace AkazaRenn.Windows.LocalSettings;

/// <summary>
/// Generates persistence and a typed changed event for a partial property.
/// </summary>
/// <remarks>
/// The property initializer supplies the fallback used when no compatible value is stored.
/// </remarks>
[AttributeUsage(AttributeTargets.Property)]
public sealed class LocalSettingAttribute : Attribute
{
}
