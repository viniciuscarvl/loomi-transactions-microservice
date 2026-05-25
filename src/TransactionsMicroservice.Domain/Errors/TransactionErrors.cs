using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Domain.Errors;

public static class TransactionErrors
{
    public static readonly Error NotFound = new("Transaction.NotFound", "Transaction was not found.");
}
