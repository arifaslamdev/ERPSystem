using ERP.Domain.Enums;
using ERP.Domain.ValueObjects;
using Finance.Application.Commands.PostJournalEntry;
using Finance.Domain.Entities;
using ERP.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace ERP.Application.Tests.Handlers.Finance;

public class PostJournalEntryCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithMissingAccount_ShouldFailBeforeSave()
    {
        var entryId = Guid.NewGuid();
        var accountId = Guid.NewGuid();
        var postedBy = Guid.NewGuid();

        var line1 = new JournalEntryLine(Guid.Empty, accountId, new Money(100m, "USD"), Money.Zero("USD"));
        var line2 = new JournalEntryLine(Guid.Empty, accountId, Money.Zero("USD"), new Money(100m, "USD"));
        var entry = new JournalEntry("JE-20260101-0001", "Test", DateTime.UtcNow.Date, new[] { line1, line2 }, "USD");

        var jeRepo = new Mock<IRepository<JournalEntry>>();
        jeRepo.Setup(x => x.GetByIdAsync(entryId, It.IsAny<CancellationToken>())).ReturnsAsync(entry);

        var coaRepo = new Mock<IRepository<ChartOfAccount>>();
        coaRepo.Setup(x => x.GetByIdAsync(accountId, It.IsAny<CancellationToken>())).ReturnsAsync((ChartOfAccount?)null);

        var uow = new Mock<IUnitOfWork>();

        var sut = new PostJournalEntryCommandHandler(jeRepo.Object, coaRepo.Object, uow.Object);

        var result = await sut.Handle(new PostJournalEntryCommand { JournalEntryId = entryId, PostedBy = postedBy }, default);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("PostJournalEntry.AccountNotFound");
        uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        entry.Status.Should().Be(JournalEntryStatus.Draft);
    }
}
