using Spectre.Console;

namespace Hyde.Commands.Page;

public class PageSettings : Settings
{
    public DirectoryInfo PagesDirectory => new DirectoryInfo(Path.Combine(SiteDirectory.FullName, JekyllFolders.Pages));

    public override ValidationResult Validate()
    {
        if (!IsInJekyll)
        {
            return ValidationResult.Error("This command can only be executed while in a Jekyll site");
        }

        return base.Validate();
    }
}