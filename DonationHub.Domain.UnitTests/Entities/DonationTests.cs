using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace DonationHub.UnitTests.Domain;

public class DonationTests
{
    private readonly FakeTimeProvider _timeProvider = new(
        new DateTimeOffset(2026, 11, 21, 12, 0, 0, TimeSpan.Zero));

    private DateTime CurrentTime =>
        _timeProvider.GetUtcNow().UtcDateTime;

    [Fact]
    public void Create_WhenAmountIsWithinRange_ShouldStartAsPending()
    {
        var result = Donation.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Money.Create(25.00m, "USD"),
            1.00m,
            10000.00m,
            CurrentTime);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(DonationStatus.Pending);
        result.Value.Amount.Amount.Should().Be(25.00m);
        result.Value.CompletedAt.Should().BeNull();
    }

    [Theory]
    [InlineData(0.50)]
    [InlineData(10000.01)]
    public void Create_WhenAmountIsOutOfRange_ShouldReturnFailure(decimal amount)
    {
        var result = Donation.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Money.Create(amount, "USD"),
            1.00m,
            10000.00m,
            CurrentTime);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("Donation.AmountOutOfRange");
    }
}
