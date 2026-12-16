
using DonationHub.Application.Abstractions.Payments;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Services;

public class SqlReceiptNumberGenerator : IReceiptNumberGenerator
{
    private readonly AppDbContext _context;

    public SqlReceiptNumberGenerator(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateAsync(
        int year,
        CancellationToken cancellationToken)
    {
        var sequence = await _context.Database
            .SqlQueryRaw<long>(
                "SELECT NEXT VALUE FOR dbo.DonationReceiptSequence AS [Value]")
            .SingleAsync(cancellationToken);

        return $"DN-{year}-{sequence:D6}";
    }
}
