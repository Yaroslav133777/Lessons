using System.Globalization;

namespace LessonsProject;

/// <summary>
/// Единый формат дат, не зависящий от текущей культуры.
/// На вход принимаем формат из подсказки приложения и формат, в котором сохраняем файлы.
/// </summary>
public static class LessonDateFormat
{
    private static readonly string[] SupportedFormats = ["yyyy.MM.dd", "dd.MM.yyyy", "yyyy-MM-dd"];
    private const string OutputFormat = "dd.MM.yyyy";
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    public static bool TryParse(string value, out DateOnly date)
    {
        return DateOnly.TryParseExact(value, SupportedFormats, Culture, DateTimeStyles.None, out date);
    }

    public static string Format(DateOnly date)
    {
        return date.ToString(OutputFormat, Culture);
    }
}
