using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace ERP.API.Tests.Controllers;

public class HRControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public HRControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetDepartments_ShouldReturnOkWithDepartmentList()
    {
        var response = await _client.GetAsync("/api/v1/hr/departments");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var departments = await response.Content.ReadFromJsonAsync<List<DepartmentResponse>>();
        departments.Should().NotBeNull();
        departments.Should().NotBeEmpty();
        departments!.Count.Should().BeGreaterOrEqualTo(2);
    }

    [Fact]
    public async Task GetDepartments_ShouldIncludeEngineering()
    {
        var response = await _client.GetAsync("/api/v1/hr/departments");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var departments = await response.Content.ReadFromJsonAsync<List<DepartmentResponse>>();
        departments.Should().Contain(d => d.Name == "Engineering");
    }

    [Fact]
    public async Task GetDepartmentById_WithValidId_ShouldReturnDepartment()
    {
        var departmentId = "D0000000-0000-0000-0000-000000000001";

        var response = await _client.GetAsync($"/api/v1/hr/departments/{departmentId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var department = await response.Content.ReadFromJsonAsync<DepartmentResponse>();
        department.Should().NotBeNull();
        department!.Name.Should().Be("Engineering");
    }

    [Fact]
    public async Task GetDepartmentById_WithInvalidId_ShouldReturnNotFound()
    {
        var invalidId = Guid.NewGuid();

        var response = await _client.GetAsync($"/api/v1/hr/departments/{invalidId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateDepartment_WithValidData_ShouldReturnCreated()
    {
        var newDepartment = new
        {
            Name = "Marketing",
            Description = "Marketing and brand strategy department"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/hr/departments", newDepartment);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var department = await response.Content.ReadFromJsonAsync<DepartmentResponse>();
        department.Should().NotBeNull();
        department!.Name.Should().Be("Marketing");
    }

    [Fact]
    public async Task CreateDepartment_WithDuplicateName_ShouldReturnConflict()
    {
        var duplicateDepartment = new
        {
            Name = "Engineering",
            Description = "Duplicate engineering department"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/hr/departments", duplicateDepartment);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateDepartment_WithEmptyName_ShouldReturnBadRequest()
    {
        var invalidDepartment = new
        {
            Name = "",
            Description = "No name department"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/hr/departments", invalidDepartment);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetEmployees_ShouldReturnOkWithEmployeeList()
    {
        var response = await _client.GetAsync("/api/v1/hr/employees");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var employees = await response.Content.ReadFromJsonAsync<List<EmployeeResponse>>();
        employees.Should().NotBeNull();
    }

    [Fact]
    public async Task GetEmployeeById_WithInvalidId_ShouldReturnNotFound()
    {
        var invalidId = Guid.NewGuid();

        var response = await _client.GetAsync($"/api/v1/hr/employees/{invalidId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateEmployee_WithValidData_ShouldReturnCreated()
    {
        var newEmployee = new
        {
            EmployeeCode = "EMP-010",
            FirstName = "David",
            LastName = "Brown",
            Email = "david.brown@erp-demo.com",
            Phone = "+1-555-0110",
            HireDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            DepartmentId = "D0000000-0000-0000-0000-000000000001",
            Salary = 85000.00m
        };

        var response = await _client.PostAsJsonAsync("/api/v1/hr/employees", newEmployee);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var employee = await response.Content.ReadFromJsonAsync<EmployeeResponse>();
        employee.Should().NotBeNull();
        employee!.EmployeeCode.Should().Be("EMP-010");
        employee.FirstName.Should().Be("David");
        employee.LastName.Should().Be("Brown");
    }

    [Fact]
    public async Task CreateEmployee_WithEmptyCode_ShouldReturnBadRequest()
    {
        var invalidEmployee = new
        {
            EmployeeCode = "",
            FirstName = "Test",
            LastName = "User",
            Email = "test@erp-demo.com",
            Phone = "+1-555-0000",
            HireDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            DepartmentId = "D0000000-0000-0000-0000-000000000001",
            Salary = 50000.00m
        };

        var response = await _client.PostAsJsonAsync("/api/v1/hr/employees", invalidEmployee);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateEmployee_WithInvalidEmail_ShouldReturnBadRequest()
    {
        var invalidEmployee = new
        {
            EmployeeCode = "EMP-011",
            FirstName = "Test",
            LastName = "User",
            Email = "not-an-email",
            Phone = "+1-555-0000",
            HireDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            DepartmentId = "D0000000-0000-0000-0000-000000000001",
            Salary = 50000.00m
        };

        var response = await _client.PostAsJsonAsync("/api/v1/hr/employees", invalidEmployee);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateEmployee_WithNegativeSalary_ShouldReturnBadRequest()
    {
        var invalidEmployee = new
        {
            EmployeeCode = "EMP-012",
            FirstName = "Test",
            LastName = "User",
            Email = "test12@erp-demo.com",
            Phone = "+1-555-0000",
            HireDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            DepartmentId = "D0000000-0000-0000-0000-000000000001",
            Salary = -5000.00m
        };

        var response = await _client.PostAsJsonAsync("/api/v1/hr/employees", invalidEmployee);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateEmployee_WithEmptyDepartmentId_ShouldReturnBadRequest()
    {
        var invalidEmployee = new
        {
            EmployeeCode = "EMP-013",
            FirstName = "Test",
            LastName = "User",
            Email = "test13@erp-demo.com",
            Phone = "+1-555-0000",
            HireDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            DepartmentId = Guid.Empty.ToString(),
            Salary = 50000.00m
        };

        var response = await _client.PostAsJsonAsync("/api/v1/hr/employees", invalidEmployee);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetEmployeesByDepartment_ShouldReturnFilteredEmployees()
    {
        var departmentId = "D0000000-0000-0000-0000-000000000001";

        var response = await _client.GetAsync($"/api/v1/hr/employees?departmentId={departmentId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var employees = await response.Content.ReadFromJsonAsync<List<EmployeeResponse>>();
        employees.Should().NotBeNull();
        employees!.Should().OnlyContain(e => e.DepartmentId == Guid.Parse(departmentId));
    }

    private class DepartmentResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    private class EmployeeResponse
    {
        public Guid Id { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Guid DepartmentId { get; set; }
        public decimal Salary { get; set; }
    }
}
