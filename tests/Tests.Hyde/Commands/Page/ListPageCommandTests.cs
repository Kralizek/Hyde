using AutoFixture.Idioms;
using Hyde.Commands.Page;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Tests.Commands.Page;

[TestFixture]
public class ListPageCommandTests
{
    private DirectoryInfo _site = null!;

    [SetUp]
    public void SetUp() => _site = Directory.CreateTempSubdirectory();

    [TearDown]
    public void TearDown() => _site.Delete(recursive: true);

    [Test, CustomAutoData]
    public void Constructor_is_guarded(GuardClauseAssertion assertion) => assertion.Verify(typeof(ListPageCommand).GetConstructors());

    [Test]
    public async Task Lists_page_paths_in_order_from_a_site_subdirectory()
    {
        File.WriteAllText(Path.Combine(_site.FullName, "_config.yml"), "");
        var pages = _site.CreateSubdirectory("_pages");
        var docs = pages.CreateSubdirectory("docs");
        File.WriteAllText(Path.Combine(docs.FullName, "[guide].html"), "");
        File.WriteAllText(Path.Combine(pages.FullName, "about.md"), "");
        File.WriteAllText(Path.Combine(_site.CreateSubdirectory("_posts").FullName, "post.md"), "");

        var (exitCode, output) = await RunCommand(docs);

        var guide = Path.Combine("docs", "[guide].html");
        Assert.That(exitCode, Is.Zero);
        Assert.That(output, Does.Contain("about.md").And.Contain(guide));
        Assert.That(output.IndexOf("about.md", StringComparison.Ordinal),
            Is.LessThan(output.IndexOf(guide, StringComparison.Ordinal)));
        Assert.That(output, Does.Not.Contain("post.md"));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task Reports_no_pages_without_creating_a_directory(bool directoryExists)
    {
        File.WriteAllText(Path.Combine(_site.FullName, "_config.yml"), "");
        if (directoryExists)
        {
            _site.CreateSubdirectory("_pages");
        }

        var (exitCode, output) = await RunCommand(_site);

        Assert.That(exitCode, Is.Zero);
        Assert.That(output, Does.Contain("No pages found"));
        Assert.That(Directory.Exists(Path.Combine(_site.FullName, "_pages")), Is.EqualTo(directoryExists));
    }

    [Test]
    public async Task Rejects_directories_outside_a_Jekyll_site()
    {
        var (exitCode, output) = await RunCommand(_site);

        Assert.That(exitCode, Is.Not.Zero);
        Assert.That(output, Does.Contain("Jekyll site"));
    }

    private static async Task<(int ExitCode, string Output)> RunCommand(DirectoryInfo directory)
    {
        using var output = new StringWriter();
        var console = AnsiConsole.Create(new AnsiConsoleSettings { Out = new AnsiConsoleOutput(output) });
        var app = new CommandApp<ListPageCommand>();
        app.Configure(config => config.ConfigureConsole(console));

        var exitCode = await app.RunAsync(new[] { "--site", directory.FullName });

        return (exitCode, output.ToString());
    }
}
