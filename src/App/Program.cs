using System.CommandLine;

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
    DefaultValueFactory = _ => "stylish"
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
    var formatValue = parseResult.GetValue(formatOption);

    Console.WriteLine(file1);
    Console.WriteLine(file2);
    Console.WriteLine(formatValue);

    return 0;
});

return rootCommand.Parse(args).Invoke();
