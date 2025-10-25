using System.Drawing;
using TestConfig.Domain.Enums;
using TestConfig.Domain.Interfaces;

namespace TestConfig.Domain.Entities;

public class Settings : IValueObject<Settings>
{
    public HashSet<HotKey> HotKeys { get; init; } = [];
    public string Font { get; init; } = string.Empty;
    public string ColorScheme { get; init; } = string.Empty;

    //Для конвертера, так был бы приватным
    public Settings()
    {
    }

    public Settings(HashSet<HotKey> hotKeys, string font, string colorScheme)
    {
        HotKeys = hotKeys;
        Font = font;
        ColorScheme = colorScheme;
    }

    public bool Equals(Settings? other)
    {
        if (other is null)
        {
            return false;
        }

        return HotKeys.SequenceEqual(other.HotKeys) &&
               Font.Equals(other.Font) &&
               ColorScheme == other.ColorScheme;
    }

    public override bool Equals(object obj)
    {
        if (obj is Settings other)
        {
            return Equals(other);
        }
        return false;
    }
}