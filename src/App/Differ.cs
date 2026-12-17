using System.Text.Json;

namespace App;

public static class Differ
{
    public static string Generate(FileInfo filepath1, FileInfo filepath2, DiffFormat format)
    {
        var content1 = GetData(filepath1);
        var content2 = GetData(filepath2);
        return $"{content1.Count} vs {content2.Count}: {format}";
    }

    private static Dictionary<string, string> GetData(FileInfo fileInfo)
    {
        var jsonString = ReadFile(fileInfo);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(jsonString) ?? new Dictionary<string, string>();
    }

    private static string ReadFile(FileInfo fileInfo)
    {
        return File.ReadAllText(fileInfo.FullName);
    }
}
