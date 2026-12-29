using Hyde.Utilities;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Hyde.Commands.Page;

public class ListPageCommand : AsyncCommand<ListPageCommand.ListPageSettings>
{
    private readonly IAnsiConsole _console;

    public class ListPageSettings : PageSettings
    {
    }

    public ListPageCommand(IAnsiConsole console)
    {
        _console = console ?? throw new ArgumentNullException(nameof(console));
    }

    public override Task<int> ExecuteAsync(CommandContext context, ListPageSettings settings)
    {
        settings.Dump();

        var pages = settings.PagesDirectory;
        var table = new Table().AddColumn("File name");

        if (pages.Exists)
        {
            var options = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                AttributesToSkip = FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint
            };

            var paths = pages.EnumerateFiles("*", options)
                .Select(file => Path.GetRelativePath(pages.FullName, file.FullName))
                .OrderBy(path => path, StringComparer.Ordinal);

            foreach (var path in paths)
            {
                table.AddRow(new Text(path));
            }
        }

        if (table.Rows.Count == 0)
        {
            _console.WriteLine("No pages found.");
        }
        else
        {
            _console.Write(table);
        }

        return Task.FromResult(0);
    }
}