using DonationHub.Application.Features.Donations.Commands.CreateDonation;
using FluentAssertions;
using Xunit;

namespace DonationHub.UnitTests.Application;

public class CreateDonationCommandValidatorTests
{
    private readonly CreateDonationCommandValidator _validator = new();

    [Fact]
    public async Task Validate_WhenAmountIsZero_ShouldFail()
    {
        var command = new CreateDonationCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            0);

        var result = await _validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Amount");
    }

    [Fact]
    public async Task Validate_WhenCommandIsValid_ShouldPass()
    {
        var command = new CreateDonationCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            25.00m);

        var result = await _validator.ValidateAsync(command);

        result.IsValid.Should().BeTrue();
    }
}
