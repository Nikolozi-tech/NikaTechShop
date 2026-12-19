using Microsoft.EntityFrameworkCore.Diagnostics;

namespace NikaTechShop.Tests.Infrastructure;

public sealed class SimulatedFailureException : Exception
{
    public SimulatedFailureException()
        : base("Simulated failure after changes were written to the database.")
    {
    }
}

public sealed class FailAfterSaveInterceptor : SaveChangesInterceptor
{
    public override ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        throw new SimulatedFailureException();
    }
}
