namespace App;

public static class Differ
{
    public static string Generate(FileInfo filepath1, FileInfo filepath2, DiffFormat format)
    {
        return "";
    }

    private static string ReadFile(FileInfo fileInfo)
    {
        return File.ReadAllText(fileInfo.FullName);
    }
}
