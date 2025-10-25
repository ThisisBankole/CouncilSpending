
namespace CouncilSpending.Domain.Exceptions;

public class DuplicateTransactionException : DomainException
{
    public string Fingerprint { get; }

    public DuplicateTransactionException(string fingerprint) 
        : base($"Transaction with fingerprint '{fingerprint}' already exists")
    {
        Fingerprint = fingerprint;
    }
}