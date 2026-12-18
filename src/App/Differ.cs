using System.Collections.Immutable;
using System.Text;
using System.Text.Json;

namespace App;

public static class Differ
{
    public static string Generate(
        string filePath1,
        string filePath2,
        string format = Constants.DiffDefaultFormat
    )
    {
        var content1 = GetData(filePath1);
        var content2 = GetData(filePath2);

        var compareResult = Compare(content1, content2);

        var sb = new StringBuilder();
        sb.AppendLine("{");
        foreach (var keyValuePair in compareResult)
        {
            switch (keyValuePair.Value.Status)
            {
                case DiffStatus.NotChanged:
                    sb.AppendLine($"    {keyValuePair.Key}: {keyValuePair.Value.Left}");
                    break;
                case DiffStatus.Added:
                    sb.AppendLine($"  + {keyValuePair.Key}: {keyValuePair.Value.Right}");
                    break;
                case DiffStatus.Removed:
                    sb.AppendLine($"  - {keyValuePair.Key}: {keyValuePair.Value.Left}");
                    break;
                case DiffStatus.Changed:
                    sb.AppendLine($"  - {keyValuePair.Key}: {keyValuePair.Value.Left}");
                    sb.AppendLine($"  + {keyValuePair.Key}: {keyValuePair.Value.Right}");
                    break;
            }
        }

        sb.Append("}");
        return sb.ToString();
    }

    private static IDictionary<string, NodeDiff> Compare(
        Dictionary<string, string> left,
        Dictionary<string, string> right
    )
    {
        return left
            .Keys.Union(right.Keys, StringComparer.Ordinal)
            .Select(key =>
            {
                var leftContains = left.TryGetValue(key, out var valueLeft);
                var rightContains = right.TryGetValue(key, out var valueRight);

                var nodeDiff = new NodeDiff()
                {
                    Status = DiffStatus.NotChanged,
                    Left = valueLeft,
                    Right = valueRight,
                };
                if (leftContains && !rightContains)
                {
                    nodeDiff.Status = DiffStatus.Removed;
                }
                else if (!leftContains && rightContains)
                {
                    nodeDiff.Status = DiffStatus.Added;
                }
                else if (!string.Equals(valueLeft, valueRight, StringComparison.Ordinal))
                {
                    nodeDiff.Status = DiffStatus.Changed;
                }

                return new KeyValuePair<string, NodeDiff>(key, nodeDiff);
            })
            .ToImmutableSortedDictionary(StringComparer.Ordinal, null);
    }

    private static Dictionary<string, string> GetData(string filepath)
    {
        var fileInfo = new FileInfo(filepath);
        var jsonString = ReadFile(fileInfo);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(jsonString)
            ?? new Dictionary<string, string>();
    }

    private static string ReadFile(FileInfo fileInfo)
    {
        return File.ReadAllText(fileInfo.FullName);
    }

    private class NodeDiff
    {
        public DiffStatus Status { get; set; }
        public string? Left { get; init; }
        public string? Right { get; init; }
    }

    enum DiffStatus
    {
        NotChanged,
        Added,
        Removed,
        Changed,
    }
}
