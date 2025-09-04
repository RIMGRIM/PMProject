namespace PMProject.Infrastructure.Importing.Options;


public class ImportOptions
{
public Dictionary<string, TemplateOptions> Templates { get; set; } = new();
}


public class TemplateOptions
{
public List<string> SheetNameHints { get; set; } = new();
public List<string> RequiredColumns { get; set; } = new();
public Dictionary<string, List<string>> ColumnAliases { get; set; } = new();
}