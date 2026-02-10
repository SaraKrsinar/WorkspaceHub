using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using WorkspaceHub.Application.Features.Tasks.Commands;
using WorkspaceHub.Application.Interfaces;
using WorkspaceHub.Domain.Entities;

namespace WorkspaceHub.Application.Tests.Features.Tasks;

public class CreateTaskCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly Mock<ICacheService> _cacheServiceMock;
    private readonly CreateTaskCommandHandler _handler;
    private readonly Guid _tenantId = Guid.NewGuid();

    public CreateTaskCommandHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _tenantContextMock = new Mock<ITenantContext>();
        _cacheServiceMock = new Mock<ICacheService>();

        _tenantContextMock.Setup(x => x.TenantId).Returns(_tenantId);
        _tenantContextMock.Setup(x => x.IsResolved).Returns(true);

        var mockSet = new Mock<DbSet<WorkspaceTask>>();
        _contextMock.Setup(x => x.WorkspaceTasks).Returns(mockSet.Object);
        _contextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new CreateTaskCommandHandler(
            _contextMock.Object,
            _tenantContextMock.Object,
            _cacheServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldCreateTaskAndReturnDto()
    {
        // Arrange
        var command = new CreateTaskCommand
        {
            Title = "Implement login feature",
            Description = "Add JWT-based authentication",
            Priority = "High"
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Implement login feature");
        result.Description.Should().Be("Add JWT-based authentication");
        result.Priority.Should().Be("High");
        result.Status.Should().Be("Todo");
    }

    [Fact]
    public async Task Handle_ShouldPersistTaskToDatabase()
    {
        // Arrange
        var command = new CreateTaskCommand { Title = "Test task" };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _contextMock.Verify(x => x.WorkspaceTasks.Add(It.IsAny<WorkspaceTask>()), Times.Once);
        _contextMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldInvalidateTenantCache()
    {
        // Arrange
        var command = new CreateTaskCommand { Title = "Test task" };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _cacheServiceMock.Verify(
            x => x.RemoveByPrefixAsync(
                It.Is<string>(key => key.Contains(_tenantId.ToString())),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithInvalidPriority_ShouldDefaultToMedium()
    {
        // Arrange
        var command = new CreateTaskCommand
        {
            Title = "Test task",
            Priority = "InvalidPriority"
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Priority.Should().Be("Medium");
    }
}
