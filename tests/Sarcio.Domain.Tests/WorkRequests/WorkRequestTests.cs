using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Tests.Assets;
using Sarcio.Domain.Tests.Common;
using Sarcio.Domain.Tests.Users;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Domain.Tests.WorkRequests;

public sealed class WorkRequestTests
{
    private static readonly DateTimeOffset ReportedAt = new(2026, 12, 24, 8, 15, 0, TimeSpan.Zero);

    private static WorkRequest Create(
        WorkRequestStatus status = WorkRequestStatus.Reported, Priority priority = Priority.Normal, Asset? asset = null) =>
        new(new WorkRequestNumber(1042), "Press 3 leaking oil", asset ?? Assets().Get("PRS-03"), null, priority, status, Dana, null, ReportedAt);

    private static readonly User Dana = new("Dana Roy", UserRole.Operator, "dana@sarcio.example", null, null);

    /// <summary>Dana Roy active; Old Timer deactivated.</summary>
    private static FakeUserRepository Users()
    {
        var users = new FakeUserRepository();
        users.Add(Dana);
        var gone = new User("Old Timer", UserRole.Operator, null, null, null);
        gone.Deactivate(ReportedAt.AddDays(-30));
        users.Add(gone);
        return users;
    }

    private static User OldTimer(FakeUserRepository users) =>
        users.GetAllAsync().Result.Single(user => user.Name == "Old Timer");

    /// <summary>PRS-03 and PRS-04 in use, OVN-01 retired.</summary>
    private static FakeAssetRepository Assets()
    {
        var assets = new FakeAssetRepository("PRS-03", "PRS-04", "OVN-01");
        assets.Get("OVN-01").Retire(ReportedAt.AddDays(-30));
        return assets;
    }

    private static Task<WorkRequest> CreateAsync(
        FakeNumberGenerator numbers, string? assetTag = "PRS-03", string? title = "Title", Priority priority = Priority.Normal) =>
        WorkRequest.CreateAsync(numbers, Assets(), Users(), title, assetTag, null, priority, Dana.Id, ReportedAt, TestContext.Current.CancellationToken);

    [Fact]
    public async Task CreateAsync_ShouldCreateReportedRequestWithNextNumber_WhenValuesAreValid()
    {
        var numbers = new FakeNumberGenerator();
        var assets = Assets();

        var request = await WorkRequest.CreateAsync(
            numbers, assets, Users(), "  Press 3 leaking oil ", " prs-03 ", "   ", Priority.High, Dana.Id, ReportedAt,
            TestContext.Current.CancellationToken);

        Assert.Equal("WR-1001", request.Number.ToString());
        Assert.Equal(WorkRequestStatus.Reported, request.Status);
        Assert.Equal("Press 3 leaking oil", request.Title);
        Assert.Equal(assets.Get("PRS-03").Id, request.AssetId);
        Assert.Null(request.Description);
        Assert.Equal(Dana.Id, request.ReportedById);
        Assert.Null(request.AssignedToId);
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
            () => WorkRequest.CreateAsync(numbers, Assets(), Users(), " ", null, null, Priority.Normal, null, ReportedAt),
            ("title", "Title is required."),
            ("assetTag", "Choose an asset."),
            ("reportedById", "Choose who reported it."));
        Assert.Equal(0, numbers.Taken);
    }

    [Fact]
    public async Task CreateAsync_ShouldRefuse_WhenValuesAreTooLong()
    {
        var numbers = new FakeNumberGenerator();

        await ValidationAssert.FailsAsync(
            () => WorkRequest.CreateAsync(
                numbers,
                Assets(),
                Users(),
                new string('t', WorkRequest.TitleMaxLength + 1),
                "PRS-03",
                new string('d', WorkRequest.DescriptionMaxLength + 1),
                Priority.Normal,
                Dana.Id,
                ReportedAt),
            ("title", "Title can't be longer than 120 characters."),
            ("description", "Description can't be longer than 2000 characters."));
    }

    [Fact]
    public async Task CreateAsync_ShouldAccept_WhenValuesAreAtLengthLimits()
    {
        var request = await WorkRequest.CreateAsync(
            new FakeNumberGenerator(),
            Assets(),
            Users(),
            new string('t', WorkRequest.TitleMaxLength),
            "PRS-03",
            new string('d', WorkRequest.DescriptionMaxLength),
            Priority.Normal,
            Dana.Id,
            ReportedAt,
            TestContext.Current.CancellationToken);

        Assert.Equal(WorkRequest.TitleMaxLength, request.Title.Length);
    }

    [Fact]
    public async Task CreateAsync_ShouldRefuseReporterWithoutTakingNumber_WhenUserIsUnknown()
    {
        var numbers = new FakeNumberGenerator();

        await ValidationAssert.FailsAsync(
            () => WorkRequest.CreateAsync(numbers, Assets(), Users(), "Title", "PRS-03", null, Priority.Normal, Guid.NewGuid(), ReportedAt),
            ("reportedById", "There is no such user. Choose someone in the list."));
        Assert.Equal(0, numbers.Taken);
    }

    [Fact]
    public Task CreateAsync_ShouldRefuseReporter_WhenUserIsDeactivated()
    {
        var users = Users();

        return ValidationAssert.FailsAsync(
            () => WorkRequest.CreateAsync(new FakeNumberGenerator(), Assets(), users, "Title", "PRS-03", null, Priority.Normal, OldTimer(users).Id, ReportedAt),
            ("reportedById", "Old Timer is deactivated. Choose an active user."));
    }

    [Fact]
    public Task CreateAsync_ShouldRefuseReporter_WhenIdIsEmpty() =>
        ValidationAssert.FailsAsync(
            () => WorkRequest.CreateAsync(new FakeNumberGenerator(), Assets(), Users(), "Title", "PRS-03", null, Priority.Normal, Guid.Empty, ReportedAt),
            ("reportedById", "Choose who reported it."));

    [Fact]
    public async Task CreateAsync_ShouldRefuse_WhenPriorityIsNotDefined()
    {
        await ValidationAssert.FailsAsync(
            () => CreateAsync(new FakeNumberGenerator(), priority: (Priority)99),
            ("priority", "Choose a priority."));
    }

    [Theory]
    [InlineData("XYZ-99", "There is no asset XYZ-99.")]
    [InlineData(" not a tag ", "There is no asset not a tag.")]
    public async Task CreateAsync_ShouldRefuseAsset_WhenNoAssetHasTag(string assetTag, string message)
    {
        var numbers = new FakeNumberGenerator();

        await ValidationAssert.FailsAsync(() => CreateAsync(numbers, assetTag), ("assetTag", message));
        Assert.Equal(0, numbers.Taken);
    }

    [Fact]
    public async Task CreateAsync_ShouldRefuseAssetWithOtherErrors_WhenAssetIsRetired()
    {
        var numbers = new FakeNumberGenerator();

        await ValidationAssert.FailsAsync(
            () => CreateAsync(numbers, "ovn-01", title: ""),
            ("title", "Title is required."),
            ("assetTag", "OVN-01 is retired. Choose an asset in use."));
        Assert.Equal(0, numbers.Taken);
    }

    [Theory]
    [InlineData(Priority.Critical, 4)]
    [InlineData(Priority.High, 24)]
    [InlineData(Priority.Normal, 72)]
    [InlineData(Priority.Low, 120)]
    public async Task CreateAsync_ShouldSetDueDateFromPriority_WhenPriorityIsGiven(Priority priority, int hours)
    {
        var request = await CreateAsync(new FakeNumberGenerator(), priority: priority);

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
    public async Task UpdateDetailsAsync_ShouldChangeDetailsAssetAndDueDate_WhenValuesAreValid()
    {
        var assets = Assets();
        var request = Create(priority: Priority.Low, asset: assets.Get("PRS-03"));

        await request.UpdateDetailsAsync(
            assets, " Press 4 leaking badly ", " prs-04 ", " Puddle under the ram ", Priority.Critical,
            TestContext.Current.CancellationToken);

        Assert.Equal("Press 4 leaking badly", request.Title);
        Assert.Equal(assets.Get("PRS-04").Id, request.AssetId);
        Assert.Equal("Puddle under the ram", request.Description);
        Assert.Equal(Priority.Critical, request.Priority);
        Assert.Equal(ReportedAt.AddHours(4), request.DueAt);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldKeepOldDetails_WhenValuesAreInvalid()
    {
        var assets = Assets();
        var request = Create(asset: assets.Get("PRS-03"));

        await ValidationAssert.FailsAsync(
            () => request.UpdateDetailsAsync(assets, "", "PRS-04", null, Priority.High),
            ("title", "Title is required."));
        Assert.Equal("Press 3 leaking oil", request.Title);
        Assert.Equal(assets.Get("PRS-03").Id, request.AssetId);
        Assert.Equal(Priority.Normal, request.Priority);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldKeepAsset_WhenItWasRetiredAfterBeingLinked()
    {
        var assets = Assets();
        var request = Create(asset: assets.Get("OVN-01"));

        await request.UpdateDetailsAsync(assets, "Oven 1 won't heat", "OVN-01", null, Priority.High, TestContext.Current.CancellationToken);

        Assert.Equal(assets.Get("OVN-01").Id, request.AssetId);
        Assert.Equal("Oven 1 won't heat", request.Title);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldRefuseAsset_WhenSwitchingToRetiredAsset()
    {
        var assets = Assets();
        var request = Create(asset: assets.Get("PRS-03"));

        await ValidationAssert.FailsAsync(
            () => request.UpdateDetailsAsync(assets, "Title", "OVN-01", null, Priority.High),
            ("assetTag", "OVN-01 is retired. Choose an asset in use."));
        Assert.Equal(assets.Get("PRS-03").Id, request.AssetId);
    }

    [Theory]
    [InlineData(WorkRequestStatus.Done, "done")]
    [InlineData(WorkRequestStatus.Closed, "closed")]
    public async Task UpdateDetailsAsync_ShouldThrowConflict_WhenRequestIsFinished(WorkRequestStatus status, string statusText)
    {
        var request = Create(status);

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => request.UpdateDetailsAsync(Assets(), "New", "PRS-03", null, Priority.High, TestContext.Current.CancellationToken));

        Assert.Equal("Request can't be edited", exception.Title);
        Assert.Equal($"WR-1042 is {statusText}, so its details can no longer be changed.", exception.Message);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldThrowConflict_WhenRequestIsCancelled()
    {
        var request = Create();
        request.Cancel("Reported twice", ReportedAt.AddHours(1));

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => request.UpdateDetailsAsync(Assets(), "New", "PRS-03", null, Priority.High, TestContext.Current.CancellationToken));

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
