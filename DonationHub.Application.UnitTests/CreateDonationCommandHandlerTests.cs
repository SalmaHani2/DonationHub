using DonationHub.Application.Common;
using DonationHub.Application.Features.Donation.Options;
using DonationHub.Application.Features.Donations.Commands.CreateDonation;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Moq;
using Xunit;
using DonationEntity = DonationHub.Domain.Entities.Donation;

namespace DonationHub.UnitTests.Application;

public class CreateDonationCommandHandlerTests
{
    private readonly Mock<IUnitOfWorks> _unitOfWork = new();
    private readonly Mock<IGenericRepository<Campaign>> _campaignRepository = new();
    private readonly Mock<IGenericRepository<DonationEntity>> _donationRepository = new();
    private readonly FakeTimeProvider _timeProvider = new(
        new DateTimeOffset(2026, 11, 21, 12, 0, 0, TimeSpan.Zero));
    private readonly IOptions<DonationOptions> _donationOptions = Options.Create(
        new DonationOptions
        {
            MinAmount = 1.00m,
            MaxAmount = 10000.00m,
            DefaultCurrency = "USD"
        });

    public CreateDonationCommandHandlerTests()
    {
        _unitOfWork
            .Setup(x => x.Repository<Campaign>())
            .Returns(_campaignRepository.Object);

        _unitOfWork
            .Setup(x => x.Repository<DonationEntity>())
            .Returns(_donationRepository.Object);
    }

    [Fact]
    public async Task Handle_WhenCampaignDoesNotExist_ShouldReturnNotFoundWithoutSaving()
    {
        var campaignId = Guid.NewGuid();

        _campaignRepository
            .Setup(x => x.GetByIdAsync(campaignId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Campaign?)null);

        var handler = CreateHandler();

        var result = await handler.Handle(
            new CreateDonationCommand(campaignId, Guid.NewGuid(), 25.00m),
            CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("Campaign.NotFound");

        _unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenCampaignIsNotActive_ShouldReturnConflictWithoutSaving()
    {
        var campaign = CreateCampaign(100);
        campaign.AddSucceededDonation(Money.Create(100, "USD"));

        _campaignRepository
            .Setup(x => x.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(campaign);

        var handler = CreateHandler();

        var result = await handler.Handle(
            new CreateDonationCommand(campaign.Id, Guid.NewGuid(), 25.00m),
            CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("Campaign.NotActive");

        _unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenAmountIsOutOfRange_ShouldReturnFailureWithoutSaving()
    {
        var campaign = CreateCampaign();

        _campaignRepository
            .Setup(x => x.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(campaign);

        var handler = CreateHandler();

        var result = await handler.Handle(
            new CreateDonationCommand(campaign.Id, Guid.NewGuid(), 10000.01m),
            CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("Donation.AmountOutOfRange");

        _unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenCampaignIsActive_ShouldCreatePendingDonationAndSaveOnce()
    {
        var campaign = CreateCampaign();
        var donorId = Guid.NewGuid();

        _campaignRepository
            .Setup(x => x.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(campaign);

        _donationRepository
            .Setup(x => x.AddAsync(It.IsAny<DonationEntity>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWork
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = CreateHandler();

        var result = await handler.Handle(
            new CreateDonationCommand(campaign.Id, donorId, 25.00m),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(DonationStatus.Pending.ToString());
        result.Value.Amount.Should().Be(25.00m);
        result.Value.CampaignId.Should().Be(campaign.Id);
        result.Value.DonorUserId.Should().Be(donorId);

        _donationRepository.Verify(
            x => x.AddAsync(
                It.Is<DonationEntity>(d =>
                    d.Status == DonationStatus.Pending &&
                    d.CampaignId == campaign.Id &&
                    d.DonorUserId == donorId),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private CreateDonationCommandHandler CreateHandler()
    {
        return new CreateDonationCommandHandler(
            _unitOfWork.Object,
            _timeProvider,
            _donationOptions);
    }

    private Campaign CreateCampaign(decimal goalAmount = 100)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;

        var result = Campaign.Create(
            Money.Create(goalAmount, "USD"),
            now.AddDays(10),
            now,
            Guid.NewGuid());

        return result.Value!;
    }
}
