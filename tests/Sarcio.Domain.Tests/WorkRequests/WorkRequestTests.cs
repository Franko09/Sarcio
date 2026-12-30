using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Tests.Assets;
using Sarcio.Domain.Tests.Common;
using Sarcio.Domain.Tests.Users;
using Sarcio.Domain.Tests.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;

namespace Sarcio.Domain.Tests.WorkRequests;

public sealed class WorkRequestTests
{
    private static readonly DateTimeOffset ReportedAt = new(2026, 12, 24, 8, 15, 0, TimeSpan.Zero);

    private static WorkRequest Create(
        WorkRequestStatus status = WorkRequestStatus.Reported, Priority priority = Priority.Normal, Asset? asset = null) =>
        new(new WorkRequestNumber(1042), "Press 3 leaking oil", asset ?? Assets().Get("PRS-03"), null, priority, status, Dana, null, ReportedAt);

    private static readonly User Dana = new("Dana Roy", TestRoles.Operator.Id, "dana@sarcio.example", null, null);

    private static readonly User Kevin = new("Kevin Bouchard", TestRoles.Technician.Id, null, null, null);

    private static readonly User Julie = new("Julie Gagnon", TestRoles.Technician.Id, null, null, null);

    /// <summary>Dana Roy (operator), Kevin Bouchard and Julie Gagnon (technicians) active; Old Timer deactivated.</summary>
    private static FakeUserRepository Users()
    {
        var users = new FakeUserRepository();
        users.Add(Dana);
        users.Add(Kevin);
        users.Add(Julie);
        var gone = new User("Old Timer", TestRoles.Technician.Id, null, null, null);
        gone.Deactivate(ReportedAt.AddDays(-30));
        users.Add(gone);
        return users;
    }

    private static Task AssignAsync(WorkRequest request, Guid? technicianId, FakeUserRepository? users = null) =>
        request.AssignAsync(users ?? Users(), new FakeRoleRepository(), technicianId, TestContext.Current.CancellationToken);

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

        await request.UpdateDetailsAsync(assets, Users(), new FakeRoleRepository(), " Press 4 leaking badly ", " prs-04 ", " Puddle under the ram ", Priority.Critical, reportedById: null, technicianId: null,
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
            () => request.UpdateDetailsAsync(assets, Users(), new FakeRoleRepository(), "", "PRS-04", null, Priority.High, reportedById: null, technicianId: null),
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

        await request.UpdateDetailsAsync(assets, Users(), new FakeRoleRepository(), "Oven 1 won't heat", "OVN-01", null, Priority.High, reportedById: null, technicianId: null, TestContext.Current.CancellationToken);

        Assert.Equal(assets.Get("OVN-01").Id, request.AssetId);
        Assert.Equal("Oven 1 won't heat", request.Title);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldRefuseAsset_WhenSwitchingToRetiredAsset()
    {
        var assets = Assets();
        var request = Create(asset: assets.Get("PRS-03"));

        await ValidationAssert.FailsAsync(
            () => request.UpdateDetailsAsync(assets, Users(), new FakeRoleRepository(), "Title", "OVN-01", null, Priority.High, reportedById: null, technicianId: null),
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
            () => request.UpdateDetailsAsync(Assets(), Users(), new FakeRoleRepository(), "New", "PRS-03", null, Priority.High, reportedById: null, technicianId: null, TestContext.Current.CancellationToken));

        Assert.Equal("Request can't be edited", exception.Title);
        Assert.Equal($"WR-1042 is {statusText}, so its details can no longer be changed.", exception.Message);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldThrowConflict_WhenRequestIsCancelled()
    {
        var request = Create();
        request.Cancel("Reported twice", ReportedAt.AddHours(1));

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => request.UpdateDetailsAsync(Assets(), Users(), new FakeRoleRepository(), "New", "PRS-03", null, Priority.High, reportedById: null, technicianId: null, TestContext.Current.CancellationToken));

        Assert.Equal("WR-1042 is cancelled, so its details can no longer be changed.", exception.Message);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldAssignTechnicianAndMoveToAssigned_WhenOneIsChosen()
    {
        var request = Create();

        await request.UpdateDetailsAsync(
            Assets(), Users(), new FakeRoleRepository(), "Title", "PRS-03", null, Priority.High, reportedById: null, Kevin.Id, TestContext.Current.CancellationToken);

        Assert.Equal(Kevin.Id, request.AssignedToId);
        Assert.Equal(WorkRequestStatus.Assigned, request.Status);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldKeepTechnicianAndStatus_WhenNoneOrTheSameIsChosen()
    {
        var request = Create(WorkRequestStatus.InProgress);
        var users = Users();
        await AssignAsync(request, Kevin.Id, users);

        await request.UpdateDetailsAsync(Assets(), users, new FakeRoleRepository(), "Title", "PRS-03", null, Priority.High, reportedById: null, null, TestContext.Current.CancellationToken);
        await request.UpdateDetailsAsync(Assets(), users, new FakeRoleRepository(), "Again", "PRS-03", null, Priority.High, reportedById: null, Kevin.Id, TestContext.Current.CancellationToken);

        Assert.Equal(Kevin.Id, request.AssignedToId);
        Assert.Equal(WorkRequestStatus.InProgress, request.Status);
        Assert.Equal("Again", request.Title);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldRefuseEverythingTogetherAndChangeNothing_WhenTechnicianAndDetailsAreInvalid()
    {
        var request = Create();

        await ValidationAssert.FailsAsync(
            () => request.UpdateDetailsAsync(Assets(), Users(), new FakeRoleRepository(), "", "PRS-03", null, Priority.High, reportedById: null, Dana.Id),
            ("title", "Title is required."),
            ("technicianId", "Dana Roy can't be assigned repairs. Choose a technician."));
        Assert.Null(request.AssignedToId);
        Assert.Equal("Press 3 leaking oil", request.Title);
        Assert.Equal(WorkRequestStatus.Reported, request.Status);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldChangeReporter_WhenAnotherActiveUserIsChosen()
    {
        var request = Create();

        await request.UpdateDetailsAsync(
            Assets(), Users(), new FakeRoleRepository(), "Title", "PRS-03", null, Priority.High, Kevin.Id, null, TestContext.Current.CancellationToken);

        Assert.Equal(Kevin.Id, request.ReportedById);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldKeepReporter_WhenTheyWereDeactivatedAndAreStillChosen()
    {
        var users = Users();
        var reporter = OldTimer(users);
        var request = new WorkRequest(
            new WorkRequestNumber(1042), "Press 3 leaking oil", Assets().Get("PRS-03"), null, Priority.Normal,
            WorkRequestStatus.Reported, reporter, null, ReportedAt);

        await request.UpdateDetailsAsync(
            Assets(), users, new FakeRoleRepository(), "Corrected", "PRS-03", null, Priority.High, reporter.Id, null, TestContext.Current.CancellationToken);

        Assert.Equal(reporter.Id, request.ReportedById);
        Assert.Equal("Corrected", request.Title);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldRefuseReporterAndChangeNothing_WhenTheyAreDeactivatedOrUnknown()
    {
        var request = Create();
        var users = Users();

        await ValidationAssert.FailsAsync(
            () => request.UpdateDetailsAsync(Assets(), users, new FakeRoleRepository(), "New title", "PRS-03", null, Priority.High, OldTimer(users).Id, null),
            ("reportedById", "Old Timer is deactivated. Choose an active user."));
        await ValidationAssert.FailsAsync(
            () => request.UpdateDetailsAsync(Assets(), Users(), new FakeRoleRepository(), "New title", "PRS-03", null, Priority.High, Guid.NewGuid(), null),
            ("reportedById", "There is no such user. Choose someone in the list."));
        Assert.Equal(Dana.Id, request.ReportedById);
        Assert.Equal("Press 3 leaking oil", request.Title);
    }

    [Fact]
    public async Task AssignAsync_ShouldSetTechnicianAndMoveToAssigned_WhenRequestIsReported()
    {
        var request = Create();

        await AssignAsync(request, Kevin.Id);

        Assert.Equal(Kevin.Id, request.AssignedToId);
        Assert.Equal(WorkRequestStatus.Assigned, request.Status);
    }

    [Theory]
    [InlineData(WorkRequestStatus.InProgress)]
    [InlineData(WorkRequestStatus.WaitingForParts)]
    public async Task AssignAsync_ShouldKeepStatus_WhenRequestIsAlreadyUnderway(WorkRequestStatus status)
    {
        var request = Create(status);

        await AssignAsync(request, Kevin.Id);

        Assert.Equal(Kevin.Id, request.AssignedToId);
        Assert.Equal(status, request.Status);
    }

    [Fact]
    public async Task AssignAsync_ShouldReplaceTechnician_WhenReassigned()
    {
        var request = Create();
        var users = Users();
        await AssignAsync(request, Kevin.Id, users);

        await AssignAsync(request, Julie.Id, users);

        Assert.Equal(Julie.Id, request.AssignedToId);
        Assert.Equal(WorkRequestStatus.Assigned, request.Status);
    }

    [Fact]
    public async Task AssignAsync_ShouldRefuseAndKeepTechnician_WhenSameTechnicianIsChosen()
    {
        var request = Create();
        var users = Users();
        await AssignAsync(request, Kevin.Id, users);

        await ValidationAssert.FailsAsync(
            () => AssignAsync(request, Kevin.Id, users),
            ("technicianId", "Kevin Bouchard is already assigned to it."));
        Assert.Equal(Kevin.Id, request.AssignedToId);
    }

    [Fact]
    public async Task AssignAsync_ShouldAssign_WhenAnyRoleOfTheUserCanTakeRepairs()
    {
        var roles = new FakeRoleRepository();
        var lead = new Role("Team lead", null, [Permission.ViewRequests, Permission.TakeRepairs]);
        roles.Add(lead);
        var users = Users();
        var sam = new User("Sam Lead", lead.Id, null, null, null);
        users.Add(sam);
        var request = Create();

        await request.AssignAsync(users, roles, sam.Id, TestContext.Current.CancellationToken);

        Assert.Equal(sam.Id, request.AssignedToId);
    }

    [Fact]
    public async Task AssignAsync_ShouldRefuseAndKeepStatus_WhenUserIsNotATechnician()
    {
        var request = Create();

        await ValidationAssert.FailsAsync(
            () => AssignAsync(request, Dana.Id),
            ("technicianId", "Dana Roy can't be assigned repairs. Choose a technician."));
        Assert.Null(request.AssignedToId);
        Assert.Equal(WorkRequestStatus.Reported, request.Status);
    }

    [Fact]
    public Task AssignAsync_ShouldRefuse_WhenTechnicianIsDeactivated()
    {
        var users = Users();

        return ValidationAssert.FailsAsync(
            () => AssignAsync(Create(), OldTimer(users).Id, users),
            ("technicianId", "Old Timer is deactivated. Choose an active technician."));
    }

    [Fact]
    public Task AssignAsync_ShouldRefuse_WhenUserIsUnknown() =>
        ValidationAssert.FailsAsync(
            () => AssignAsync(Create(), Guid.NewGuid()),
            ("technicianId", "There is no such user. Choose someone in the list."));

    [Theory]
    [InlineData(null)]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public Task AssignAsync_ShouldAskForTechnician_WhenNoneIsChosen(string? technicianId) =>
        ValidationAssert.FailsAsync(
            () => AssignAsync(Create(), technicianId is null ? null : Guid.Parse(technicianId)),
            ("technicianId", "Choose a technician."));

    [Theory]
    [InlineData(WorkRequestStatus.Done, "WR-1042 is done, so it can no longer be assigned.")]
    [InlineData(WorkRequestStatus.Closed, "WR-1042 is closed, so it can no longer be assigned.")]
    public async Task AssignAsync_ShouldRefuseWithConflict_WhenRequestIsNoLongerOpen(WorkRequestStatus status, string message)
    {
        var request = Create(status);

        var conflict = await Assert.ThrowsAsync<ConflictException>(() => AssignAsync(request, Kevin.Id));

        Assert.Equal("Request can't be assigned", conflict.Title);
        Assert.Equal(message, conflict.Message);
        Assert.Null(request.AssignedToId);
    }

    [Fact]
    public async Task AssignAsync_ShouldRefuseWithConflict_WhenRequestIsCancelled()
    {
        var request = Create();
        request.Cancel("Reported twice", ReportedAt.AddHours(1));

        await Assert.ThrowsAsync<ConflictException>(() => AssignAsync(request, Kevin.Id));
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
