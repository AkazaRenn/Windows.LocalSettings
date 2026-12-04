using AkazaRenn.Windows.LocalSettings.Test.Testers;

namespace AkazaRenn.Windows.LocalSettings.Test.Tests;

public partial class NativeNullableSettings
{
    [ObservableSetting] public partial System.Int16? Int16Null { get; set; } = null;
    [ObservableSetting] public partial System.UInt16? UInt16Null { get; set; } = null;
    [ObservableSetting] public partial System.Int32? Int32Null { get; set; } = null;
    [ObservableSetting] public partial System.UInt32? UInt32Null { get; set; } = null;
    [ObservableSetting] public partial System.Int64? Int64Null { get; set; } = null;
    [ObservableSetting] public partial System.UInt64? UInt64Null { get; set; } = null;
    [ObservableSetting] public partial System.Single? SingleNull { get; set; } = null;
    [ObservableSetting] public partial System.Double? DoubleNull { get; set; } = null;
    [ObservableSetting] public partial System.Boolean? BooleanNull { get; set; } = null;
    [ObservableSetting] public partial System.Char? CharNull { get; set; } = null;
    [ObservableSetting] public partial System.DateTimeOffset? DateTimeOffsetNull { get; set; } = null;
    [ObservableSetting] public partial System.TimeSpan? TimeSpanNull { get; set; } = null;
    [ObservableSetting] public partial System.Guid? GuidNull { get; set; } = null;
    [ObservableSetting] public partial global::Windows.Foundation.Point? PointNull { get; set; } = null;
    [ObservableSetting] public partial global::Windows.Foundation.Size? SizeNull { get; set; } = null;
    [ObservableSetting] public partial global::Windows.Foundation.Rect? RectNull { get; set; } = null;
    [ObservableSetting] public partial System.String? StringNull { get; set; } = null;
}

[TestClass]
public partial class NativeNullableSettingsTest : SettingsTest<NativeNullableSettings>
{
    [DataTestMethod]
    [DynamicData(nameof(Data_NativeNullableSettings_AssignMultipleTimes))]
    public void NativeNullableSettings_AssignMultipleTimes(SettingTester<NativeNullableSettings> settingTester)
    {
        NativeNullableSettings settings = new();
        settingTester.Test(settings);
    }

    public static DynamicDataSource<SettingTester<NativeNullableSettings>> Data_NativeNullableSettings_AssignMultipleTimes => new()
    {
        NativeSettingTester<System.Int16?>(s => s.Int16Null, 1, null, 2, null, 3),
        NativeSettingTester<System.UInt16?>(s => s.UInt16Null, 1, null, 2, null, 3),
        NativeSettingTester<System.Int32?>(s => s.Int32Null, 1, null, 2, null, 3),
        NativeSettingTester<System.UInt32?>(s => s.UInt32Null, 1, null, 2, null, 3),
        NativeSettingTester<System.Int64?>(s => s.Int64Null, 1, null, 2, null, 3),
        NativeSettingTester<System.UInt64?>(s => s.UInt64Null, 1, null, 2, null, 3),
        NativeSettingTester<System.Single?>(s => s.SingleNull, 1.5f, null, -2.5f, null, 3.5f),
        NativeSettingTester<System.Double?>(s => s.DoubleNull, 1.5, null, -2.5, null, 3.5),
        NativeSettingTester<System.Boolean?>(s => s.BooleanNull, true, null, false, null, true),
        NativeSettingTester<System.Char?>(s => s.CharNull, 'A', null, 'b', null, 'C'),

        NativeSettingTester<System.DateTimeOffset?>(s => s.DateTimeOffsetNull,
            new DateTimeOffset(new DateTime(1926, 08, 17, 22, 11, 30)),
            null,
            new DateTimeOffset(new DateTime(1926, 08, 17, 00, 00, 00)),
            null,
            new DateTimeOffset(new DateTime(1926, 08, 17, 18, 18, 00))),

        NativeSettingTester<System.TimeSpan?>(s => s.TimeSpanNull,
            new TimeSpan(11, 45, 14),
            null,
            new TimeSpan(12, 34, 56),
            null,
            new TimeSpan(00, 00, 00)),

        NativeSettingTester<System.Guid?>(s => s.GuidNull,
            new Guid("b7a09284-8104-4533-be18-3570f082e554"),
            null,
            new Guid("802b6015-66f2-4229-af9d-4f1d9fe698a6"),
            null,
            new Guid("4794b50f-9210-4268-85eb-d7edebb798f1")),

        NativeSettingTester<global::Windows.Foundation.Point?>(s => s.PointNull,
            new global::Windows.Foundation.Point(1, 2),
            null,
            new global::Windows.Foundation.Point(3, 4),
            null,
            new global::Windows.Foundation.Point(5, 6)),

        NativeSettingTester<global::Windows.Foundation.Size?>(s => s.SizeNull,
            new global::Windows.Foundation.Size(3, 4),
            null,
            new global::Windows.Foundation.Size(5, 6),
            null,
            new global::Windows.Foundation.Size(7, 8)),

        NativeSettingTester<global::Windows.Foundation.Rect?>(s => s.RectNull,
            new global::Windows.Foundation.Rect(5, 6, 7, 8),
            null,
            new global::Windows.Foundation.Rect(1, 2, 3, 4),
            null,
            new global::Windows.Foundation.Rect(5, 6, 7, 8)),

        NativeSettingTester<System.String?>(s => s.StringNull, "Hahaha", null, "哈哈哈", null, "ははは"),
    };
}
