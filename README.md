# AkazaRenn.Windows.LocalSettings

A Roslyn source generator for strongly typed settings backed by
`Windows.Storage.ApplicationData.Current.LocalSettings`.

The generator converts partial properties into persisted settings without
requiring manual backing fields.

## Requirements

Partial properties and the C# `field` keyword require .NET 11 or newer.

```xml
<TargetFramework>net11.0-windows10.0.26100.0</TargetFramework>
```

## Install

```xml
<PackageReference Include="AkazaRenn.Windows.LocalSettings" Version="1.0.1" />
```

## Usage

```csharp
using AkazaRenn.Windows.LocalSettings;

public sealed partial class Settings
{
    [LocalSetting]
    public partial double Volume { get; set; } = 0.75;
}
```

The property initializer is the fallback value. The fully qualified property
name, `Your.Namespace.Settings.Volume`, is the local settings key.

The generated implementation is equivalent to:

```csharp
private readonly bool initialized = false;

public Settings()
{
    Volume = SettingsManager.GetNativeSetting("Volume", Volume);
    initialized = true;
}

public event EventHandler<SettingValueChangedEventArgs<double>>? VolumeChanged;

public partial double Volume
{
    get => field;
    set
    {
        if (!EqualityComparer<double>.Default.Equals(field, value))
        {
            double oldValue = field;
            field = value;

            if (initialized)
            {
                SettingsManager.SetNativeSetting("Volume", value);
                VolumeChanged?.Invoke(this, new(oldValue, value));
            }
        }
    }
}
```

During construction, the property setter hydrates `field` from storage while
`initialized` is false, so it does not write the value back or raise an event.
Later assignments persist and raise the property's typed event.

## Events

Each setting generates a typed event:

```csharp
settings.VolumeChanged += (sender, args) =>
{
    double previous = args.OldValue;
    double current = args.NewValue;
};
```

The package intentionally does not generate `INotifyPropertyChanged` or a general
`PropertyChanged` event.

To persist a setting without generating its changed event:

```csharp
## Storage selection

Types supported by `Windows.Storage.ApplicationData.LocalSettings` are stored
natively. Other types are serialized as JSON with `System.Text.Json`.

Settings are stored in the root
`ApplicationData.Current.LocalSettings.Values` container. Keys use
`Full.Type.Name.PropertyName`, which prevents unrelated classes from sharing a
key accidentally.

Windows local-settings keys are limited to 255 characters and each value is
limited to 8 KB. Renaming a type or property changes its storage key.

## License

MIT. See [LICENSE.txt](LICENSE.txt).

## Acknowledgements

This project is based on
[JasonWei512/WinUI-ObservableSettings](https://github.com/JasonWei512/WinUI-ObservableSettings).
