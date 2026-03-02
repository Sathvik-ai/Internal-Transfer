namespace Nalashaa.WarehouseManagement.Domain.Exceptions;

/// <summary>
/// Thrown when a domain / business rule is violated during transfer processing.
/// Maps to HTTP 409 Conflict at the API boundary.
/// </summary>
public class TransferBusinessException : Exception
{
    public TransferBusinessException(string message) : base(message) { }
}
