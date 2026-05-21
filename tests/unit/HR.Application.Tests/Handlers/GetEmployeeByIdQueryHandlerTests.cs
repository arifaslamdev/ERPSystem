using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Enums;
using ERP.Domain.ValueObjects;
using ERP.Domain.Interfaces;
using HR.Application.Queries.GetEmployeeById;
using HR.Domain.Entities;
using FluentAssertions;
using Moq;
using Xunit;

namespace HR.Application.Tests.Handlers;

public class GetEmployeeByIdQueryHandlerTests
{
    private readonly Mock<IEmployeeRepository> _repositoryMock;
    private readonly GetEmployeeByIdQueryHandler _handler;

    public GetEmployeeByIdQueryHandlerTests()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _handler = new GetEmployeeByIdQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidId_ReturnsSuccessWithEmployee()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var department = new Department("Engineering", "Tech department");

        var employee = new Employee(
            "EMP001",
            "John",
            "Doe",
            "john.doe@company.com",
            "555-0100",
            department,
            "Software Engineer",
            DateTime.UtcNow,
            new Money(75000m, "USD"),
            new Address("123 Main St", "Boston", "MA", "USA", "02101"));

        typeof(Employee).GetProperty("Id")!.SetValue(employee, employeeId);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        var query = new GetEmployeeByIdQuery(employeeId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(employeeId);
        result.Value.FirstName.Should().Be("John");
        result.Value.LastName.Should().Be("Doe");
        result.Value.Email.Should().Be("john.doe@company.com");
        result.Value.Position.Should().Be("Software Engineer");
    }

    [Fact]
    public async Task Handle_WithNonExistentId_ReturnsFailure()
    {
        // Arrange
        var employeeId = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        var query = new GetEmployeeByIdQuery(employeeId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("Employee.NotFound");
    }
}