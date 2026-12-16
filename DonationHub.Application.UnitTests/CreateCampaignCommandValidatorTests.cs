using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Application.Features.Campaigns.Command.CreateCampaign;
using FluentAssertions;
using DonationHub.Application.Localization;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Time.Testing;
using Xunit;
using Moq;

namespace DonationHub.UnitTests.Application;

public class CreateCampaignCommandValidatorTests
{
    private readonly FakeTimeProvider _timeProvider;
    private readonly CreateCampaignCommandValidator _validator;

    public CreateCampaignCommandValidatorTests()
    {
        _timeProvider = new FakeTimeProvider(
            new DateTimeOffset(2026, 11, 21, 12, 0, 0, TimeSpan.Zero));

        var localizer = new Mock<IStringLocalizer<SharedResource>>();
        localizer
            .Setup(x => x[It.IsAny<string>()])
            .Returns((string key) => new LocalizedString(key, key));
        localizer
            .Setup(x => x[It.IsAny<string>(), It.IsAny<object[]>()])
            .Returns((string key, object[] _) => new LocalizedString(key, key));

        _validator = new CreateCampaignCommandValidator(
            _timeProvider,
            localizer.Object);
    }

    [Fact]
    public async Task Validate_WhenTitlesAreMissing_ShouldFail()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Campaign.TitleAr = "";
        command.Campaign.TitleEn = "";

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Campaign.TitleAr");
        result.Errors.Should().Contain(x => x.PropertyName == "Campaign.TitleEn");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public async Task Validate_WhenGoalAmountIsNotPositive_ShouldFail(decimal amount)
    {
        // Arrange
        var command = CreateValidCommand();
        command.Campaign.GoalAmount = amount;

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Campaign.GoalAmount");
    }

    [Fact]
    public async Task Validate_WhenCategoryIdIsEmpty_ShouldFail()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Campaign.CategoryId = Guid.Empty;

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Campaign.CategoryId");
    }

    private CreateCampaignCommand CreateValidCommand()
    {
        return new CreateCampaignCommand(
            new CreateCampaignDto
            {
                TitleAr = "حملة",
                TitleEn = "Campaign",
                DescriptionAr = "وصف",
                DescriptionEn = "Description",
                GoalAmount = 100,
                EndDate = _timeProvider.GetUtcNow().UtcDateTime.AddDays(10),
                CategoryId = Guid.NewGuid()
            },
            Guid.NewGuid());
    }
}