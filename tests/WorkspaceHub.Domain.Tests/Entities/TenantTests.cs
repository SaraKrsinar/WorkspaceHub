using FluentAssertions;
using WorkspaceHub.Domain.Entities;
using WorkspaceHub.Domain.Events;

namespace WorkspaceHub.Domain.Tests.Entities;

public class TenantTests
{
    [Fact]
    public void Create_WithValidName_ShouldCreateTenantWithCorrectProperties()
    {
        // Arrange & Act
        var tenant = Tenant.Create("Acme Corporation", "admin@acme.com", TenantPlan.Professional);

        // Assert
        tenant.Name.Should().Be("Acme Corporation");
        tenant.Slug.Should().Be("acme-corporation");
        tenant.ContactEmail.Should().Be("admin@acme.com");
        tenant.Plan.Should().Be(TenantPlan.Professional);
        tenant.IsActive.Should().BeTrue();
        tenant.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithValidName_ShouldRaiseTenantCreatedEvent()
    {
        // Act
        var tenant = Tenant.Create("Test Corp", "test@corp.com");

        // Assert
        tenant.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<TenantCreatedEvent>();

        var domainEvent = (TenantCreatedEvent)tenant.DomainEvents.First();
        domainEvent.TenantId.Should().Be(tenant.Id);
        domainEvent.TenantName.Should().Be("Test Corp");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidName_ShouldThrowArgumentException(string? name)
    {
        // Act
        var act = () => Tenant.Create(name!, "email@test.com");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("name");
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalseAndRaiseEvent()
    {
        // Arrange
        var tenant = Tenant.Create("Active Corp", "active@corp.com");
        tenant.ClearDomainEvents();

        // Act
        tenant.Deactivate();

        // Assert
        tenant.IsActive.Should().BeFalse();
        tenant.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<TenantDeactivatedEvent>();
    }

    [Fact]
    public void UpdateDetails_ShouldUpdateNameSlugAndTimestamp()
    {
        // Arrange
        var tenant = Tenant.Create("Old Name", "old@email.com");

        // Act
        tenant.UpdateDetails("New Name", "A description", "new@email.com");

        // Assert
        tenant.Name.Should().Be("New Name");
        tenant.Slug.Should().Be("new-name");
        tenant.Description.Should().Be("A description");
        tenant.ContactEmail.Should().Be("new@email.com");
        tenant.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void ChangePlan_ShouldUpdatePlanAndTimestamp()
    {
        // Arrange
        var tenant = Tenant.Create("Corp", "corp@test.com", TenantPlan.Free);

        // Act
        tenant.ChangePlan(TenantPlan.Enterprise);

        // Assert
        tenant.Plan.Should().Be(TenantPlan.Enterprise);
        tenant.UpdatedAt.Should().NotBeNull();
    }
}
