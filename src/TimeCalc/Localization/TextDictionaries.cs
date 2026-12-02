using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace TimeCalc.Localization;

internal sealed partial class EnglishTexts : ResourceDictionary
{
    public EnglishTexts() => AvaloniaXamlLoader.Load(this);
}

internal sealed partial class GermanTexts : ResourceDictionary
{
    public GermanTexts() => AvaloniaXamlLoader.Load(this);
}
