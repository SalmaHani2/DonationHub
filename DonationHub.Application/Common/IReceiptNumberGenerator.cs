namespace DonationHub.Application.Abstractions.Payments;

public interface IReceiptNumberGenerator
{
    Task<string> GenerateAsync(
        int year,
        CancellationToken cancellationToken);
}
