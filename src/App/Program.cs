using System.CommandLine;

RootCommand rootCommand = new("Compares two dependency snapshots and shows what changed.");
return rootCommand.Parse(args).Invoke();
