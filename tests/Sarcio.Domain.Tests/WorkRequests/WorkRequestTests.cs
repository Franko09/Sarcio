using Sarcio.Domain.Common;
using Sarcio.Domain.Tests.Common;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Domain.Tests.WorkRequests;

public sealed class WorkRequestTests
{
    private static readonly DateTimeOffset ReportedAt = new(2026, 12, 24, 8, 15, 0, TimeSpan.Zero);

    private static WorkRequest Create(WorkRequestStatus status = WorkRequestStatus.Reported, Priority priority = Priority.Normal) =>
        new(new WorkRequestNumber(1042), "Press 3 leaking oil", "Press 3", null, priority, status, "Dana", null, ReportedAt);

    [Fact]
    public async Task CreateAsync_ShouldCreateReportedRequestWithNextNumber_WhenValuesAreValid()
    {
        var numbers = new FakeNumberGenerator();

        var request = await WorkRequest.CreateAsync(
            numbers, "  Press 3 leaking oil ", " Press 3 ", "   ", Priority.High, " Dana ", ReportedAt,
            TestContext.Current.CancellationToken);

        Assert.Equal("WR-1001", request.Number.ToString());
        Assert.Equal(WorkRequestStatus.Reported, request.Status);
        Assert.Equal("Press 3 leaking oil", request.Title);
        Assert.Equal("Press 3", request.Machine);
        Assert.Null(request.Description);
        Assert.Equal("Dana", request.ReportedBy);
        Assert.Null(request.AssignedTo);
        Assert.Equal(ReportedAt, request.ReportedAt);
        Assert.Equal(ReportedAt.AddDays(1), request.DueAt);
        Assert.True(request.IsEditable);
        Assert.True(request.CanCancel);
    }

    [Fact]
    public async Task CreateAsync_ShouldRefuseEveryMissingValueWithoutTakingNumber_WhenRequiredValuesAreBlank()
    {
        var numbers = new FakeNumberGenerator();

        await ValidationAssert.FailsAsync(
            () => WorkRequest.CreateAsync(numbers, " ", null, null, Priority.Normal, "", ReportedAt),
            ("title", "Title is required."),
            ("machine", "Machine is required."),
            ("reportedBy", "Reported by is required."));
        Assert.Equal(0, numbers.Taken);
    }

    [Fact]
    public async Task CreateAsync_ShouldRefuse_WhenValuesAreTooLong()
    {
        var numbers = new FakeNumberGenerator();

        await ValidationAssert.FailsAsync(
            () => WorkRequest.CreateAsync(
                numbers,
                new string('t', WorkRequest.TitleMaxLength + 1),
                new string('m', WorkRequest.MachineMaxLength + 1),
                new string('d', WorkRequest.DescriptionMaxLength + 1),
                Priority.Normal,
                new string('r', WorkRequest.PersonNameMaxLength + 1),
                ReportedAt),
            ("title", "Title can't be longer than 120 characters."),
            ("machine", "Machine can't be longer than 100 characters."),
            ("description", "Description can't be longer than 2000 characters."),
            ("reportedBy", "Reported by can't be longer than 100 characters."));
    }

    [Fact]
    public async Task CreateAsync_ShouldAccept_WhenValuesAreAtLengthLimits()
    {
        var request = await WorkRequest.CreateAsync(
            new FakeNumberGenerator(),
            new string('t', WorkRequest.TitleMaxLength),
            new string('m', WorkRequest.MachineMaxLength),
            new string('d', WorkRequest.DescriptionMaxLength),
            Priority.Normal,
            new string('r', WorkRequest.PersonNameMaxLength),
            ReportedAt,
            TestContext.Current.CancellationToken);

        Assert.Equal(WorkRequest.TitleMaxLength, request.Title.Length);
    }

    [Fact]
    public async Task CreateAsync_ShouldRefuse_WhenPriorityIsNotDefined()
    {
        await ValidationAssert.FailsAsync(
            () => WorkRequest.CreateAsync(new FakeNumberGenerator(), "Title", "Press 3", null, (Priority)99, "Dana", ReportedAt),
            ("priority", "Choose a priority."));
    }

    [Theory]
    [InlineData(Priority.Critical, 4)]
    [InlineData(Priority.High, 24)]
    [InlineData(Priority.Normal, 72)]
    [InlineData(Priority.Low, 120)]
    public async Task CreateAsync_ShouldSetDueDateFromPriority_WhenPriorityIsGiven(Priority priority, int hours)
    {
        var request = await WorkRequest.CreateAsync(
            new FakeNumberGenerator(), "Title", "Press 3", null, priority, "Dana", ReportedAt,
            TestContext.Current.CancellationToken);

        Assert.Equal(ReportedAt.AddHours(hours), request.DueAt);
    }

    [Fact]
    public void Constructor_ShouldRefuse_WhenStatusIsCancelled() =>
        ValidationAssert.Fails(
            () => Create(WorkRequestStatus.Cancelled),
            ("status", "A request is cancelled with a reason: create it open, then cancel it."));

    [Fact]
    public void Constructor_ShouldRefuse_WhenStatusIsNotDefined() =>
        ValidationAssert.Fails(() => Create((WorkRequestStatus)99), ("status", "Choose a status."));

    [Theory]
    [InlineData(WorkRequestStatus.Reported)]
    [InlineData(WorkRequestStatus.Assigned)]
    [InlineData(WorkRequestStatus.InProgress)]
    [InlineData(WorkRequestStatus.WaitingForParts)]
    public void IsEditableAndCanCancel_ShouldBeTrue_WhenStatusIsOpen(WorkRequestStatus status)
    {
        var request = Create(status);

        Assert.True(request.IsEditable);
        Assert.True(request.CanCancel);
    }

    [Theory]
    [InlineData(WorkRequestStatus.Done)]
    [InlineData(WorkRequestStatus.Closed)]
    public void IsEditableAndCanCancel_ShouldBeFalse_WhenStatusIsFinished(WorkRequestStatus status)
    {
        var request = Create(status);

        Assert.False(request.IsEditable);
        Assert.False(request.CanCancel);
    }

    [Fact]
    public void UpdateDetails_ShouldChangeDetailsAndMoveDueDate_WhenValuesAreValid()
    {
        var request = Create(priority: Priority.Low);

        request.UpdateDetails(" Press 3 leaking badly ", " Press 3 ", " Puddle under the ram ", Priority.Critical);

        Assert.Equal("Press 3 leaking badly", request.Title);
        Assert.Equal("Press 3", request.Machine);
        Assert.Equal("Puddle under the ram", request.Description);
        Assert.Equal(Priority.Critical, request.Priority);
        Assert.Equal(ReportedAt.AddHours(4), request.DueAt);
    }

    [Fact]
    public void UpdateDetails_ShouldKeepOldDetails_WhenValuesAreInvalid()
    {
        var request = Create();

        ValidationAssert.Fails(
            () => request.UpdateDetails("", "Press 3", null, Priority.High),
            ("title", "Title is required."));
        Assert.Equal("Press 3 leaking oil", request.Title);
        Assert.Equal(Priority.Normal, request.Priority);
    }

    [Theory]
    [InlineData(WorkRequestStatus.Done, "done")]
    [InlineData(WorkRequestStatus.Closed, "closed")]
    public void UpdateDetails_ShouldThrowConflict_WhenRequestIsFinished(WorkRequestStatus status, string statusText)
    {
        var request = Create(status);

        var exception = Assert.Throws<ConflictException>(() => request.UpdateDetails("New", "Press 3", null, Priority.High));

        Assert.Equal("Request can't be edited", exception.Title);
        Assert.Equal($"WR-1042 is {statusText}, so its details can no longer be changed.", exception.Message);
    }

    [Fact]
    public void UpdateDetails_ShouldThrowConflict_WhenRequestIsCancelled()
    {
        var request = Create();
        request.Cancel("Reported twice", ReportedAt.AddHours(1));

        var exception = Assert.Throws<ConflictException>(() => request.UpdateDetails("New", "Press 3", null, Priority.High));

        Assert.Equal("WR-1042 is cancelled, so its details can no longer be changed.", exception.Message);
    }

    [Fact]
    public void Cancel_ShouldRecordTrimmedReasonAndTime_WhenRequestIsOpen()
    {
        var request = Create(WorkRequestStatus.InProgress);
        var now = ReportedAt.AddHours(3);

        request.Cancel("  Reported twice, see WR-1003. ", now);

        Assert.Equal(WorkRequestStatus.Cancelled, request.Status);
        Assert.Equal("Reported twice, see WR-1003.", request.CancellationReason);
        Assert.Equal(now, request.CancelledAt);
        Assert.False(request.IsEditable);
        Assert.False(request.CanCancel);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void Cancel_ShouldRefuse_WhenReasonIsMissing(string? reason)
    {
        var request = Create();

        ValidationAssert.Fails(() => request.Cancel(reason, ReportedAt), ("reason", "Reason is required."));
        Assert.Equal(WorkRequestStatus.Reported, request.Status);
        Assert.Null(request.CancelledAt);
    }

    [Fact]
    public void Cancel_ShouldRefuse_WhenReasonIsTooLong() =>
        ValidationAssert.Fails(
            () => Create().Cancel(new string('r', WorkRequest.CancellationReasonMaxLength + 1), ReportedAt),
            ("reason", "Reason can't be longer than 500 characters."));

    [Fact]
    public void Cancel_ShouldSayAlreadyCancelled_WhenRequestIsCancelled()
    {
        var request = Create();
        request.Cancel("Reported twice", ReportedAt.AddHours(1));

        var exception = Assert.Throws<ConflictException>(() => request.Cancel("Again", ReportedAt.AddHours(2)));

        Assert.Equal("Request can't be cancelled", exception.Title);
        Assert.Equal("WR-1042 is already cancelled.", exception.Message);
        Assert.Equal("Reported twice", request.CancellationReason);
    }

    [Fact]
    public void Cancel_ShouldThrowConflict_WhenRequestIsDone() =>
        Assert.Equal(
            "WR-1042 is done, so it can no longer be cancelled.",
            Assert.Throws<ConflictException>(() => Create(WorkRequestStatus.Done).Cancel("Too late", ReportedAt)).Message);

    [Fact]
    public void IsOverdue_ShouldBeFalse_WhenDueDateIsNow()
    {
        var request = Create(priority: Priority.Critical);

        Assert.False(request.IsOverdue(request.DueAt));
    }

    [Fact]
    public void IsOverdue_ShouldBeTrue_WhenOpenPastDueDate()
    {
        var request = Create(priority: Priority.Critical);

        Assert.True(request.IsOverdue(request.DueAt.AddTicks(1)));
    }

    [Theory]
    [InlineData(WorkRequestStatus.Done)]
    [InlineData(WorkRequestStatus.Closed)]
    public void IsOverdue_ShouldBeFalse_WhenRequestIsFinished(WorkRequestStatus status) =>
        Assert.False(Create(status).IsOverdue(ReportedAt.AddYears(1)));

    [Fact]
    public void IsOverdue_ShouldBeFalse_WhenRequestIsCancelled()
    {
        var request = Create();
        request.Cancel("Reported twice", ReportedAt);

        Assert.False(request.IsOverdue(ReportedAt.AddYears(1)));
    }
}
