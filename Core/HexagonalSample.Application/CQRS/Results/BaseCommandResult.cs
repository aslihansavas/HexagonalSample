namespace HexagonalSample.Application.CQRS.Results;

public abstract class BaseCommandResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
}

