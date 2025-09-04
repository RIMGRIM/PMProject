namespace PMProject.Infrastructure.Importing.Abstractions;


public record ImportWarning(int Row, string Message);
public record ImportError(int Row, string Message);


public class ImportResult<T>
{
public List<T> Rows { get; } = new();
public List<ImportWarning> Warnings { get; } = new();
public List<ImportError> Errors { get; } = new();


public bool HasErrors => Errors.Count > 0;
}