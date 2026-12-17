using System.CommandLine;
using App;

const string defaultFormat = "stylish";

var filepath1 = new Argument<FileInfo>("filepath1")
{
    Description = "path to the first file"
};

var filepath2 = new Argument<FileInfo>("filepath2")
{
    Description = "path to the second file"
};

var formatOption = new Option<string>("--format", "-f")
{
    Description = "output format",
    DefaultValueFactory = _ => defaultFormat
};

RootCommand rootCommand = new("Compares two dependency snapshots and shows what changed.")
{
    Arguments = { filepath1, filepath2 },
    Options = { formatOption }
};

rootCommand.SetAction(parseResult =>
{
    var file1 = parseResult.GetRequiredValue(filepath1);
    var file2 = parseResult.GetRequiredValue(filepath2);
    var format = parseResult.GetValue(formatOption) ?? defaultFormat;

    var diff = Differ.Generate(file1, file2, format);
    Console.WriteLine(diff);

    return 0;
});

return rootCommand.Parse(args).Invoke();
