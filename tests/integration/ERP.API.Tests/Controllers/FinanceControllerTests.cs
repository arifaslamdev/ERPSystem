using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace ERP.API.Tests.Controllers;

public class FinanceControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public FinanceControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetChartOfAccounts_ShouldReturnOkWithAccountList()
    {
        var response = await _client.GetAsync("/api/v1/finance/accounts");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var accounts = await response.Content.ReadFromJsonAsync<List<ChartOfAccountResponse>>();
        accounts.Should().NotBeNull();
        accounts.Should().NotBeEmpty();
        accounts!.Count.Should().BeGreaterOrEqualTo(9);
    }

    [Fact]
    public async Task GetChartOfAccounts_ShouldIncludeCashAccount()
    {
        var response = await _client.GetAsync("/api/v1/finance/accounts");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var accounts = await response.Content.ReadFromJsonAsync<List<ChartOfAccountResponse>>();
        accounts.Should().Contain(a => a.AccountCode == "1000" && a.AccountName == "Cash");
    }

    [Fact]
    public async Task GetAccountById_WithValidId_ShouldReturnAccount()
    {
        var cashAccountId = "A0000000-0000-0000-0000-000000000001";

        var response = await _client.GetAsync($"/api/v1/finance/accounts/{cashAccountId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var account = await response.Content.ReadFromJsonAsync<ChartOfAccountResponse>();
        account.Should().NotBeNull();
        account!.AccountCode.Should().Be("1000");
        account.AccountName.Should().Be("Cash");
    }

    [Fact]
    public async Task GetAccountById_WithInvalidId_ShouldReturnNotFound()
    {
        var invalidId = Guid.NewGuid().ToString();

        var response = await _client.GetAsync($"/api/v1/finance/accounts/{invalidId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateAccount_WithValidData_ShouldReturnCreated()
    {
        var newAccount = new
        {
            AccountCode = "1300",
            AccountName = "Prepaid Expenses",
            AccountType = "Asset"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/finance/accounts", newAccount);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var account = await response.Content.ReadFromJsonAsync<ChartOfAccountResponse>();
        account.Should().NotBeNull();
        account!.AccountCode.Should().Be("1300");
        account.AccountName.Should().Be("Prepaid Expenses");
    }

    [Fact]
    public async Task CreateAccount_WithDuplicateCode_ShouldReturnConflict()
    {
        var duplicateAccount = new
        {
            AccountCode = "1000",
            AccountName = "Duplicate Cash",
            AccountType = "Asset"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/finance/accounts", duplicateAccount);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateAccount_WithEmptyCode_ShouldReturnBadRequest()
    {
        var invalidAccount = new
        {
            AccountCode = "",
            AccountName = "Test Account",
            AccountType = "Asset"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/finance/accounts", invalidAccount);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateJournalEntry_WithBalancedLines_ShouldReturnCreated()
    {
        var journalEntry = new
        {
            EntryDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            Description = "Integration test journal entry",
            Reference = "TEST-JE-001",
            Lines = new[]
            {
                new
                {
                    AccountId = "A0000000-0000-0000-0000-000000000001",
                    Debit = 5000.00m,
                    Credit = 0m,
                    Description = "Debit cash"
                },
                new
                {
                    AccountId = "A0000000-0000-0000-0000-000000000006",
                    Debit = 0m,
                    Credit = 5000.00m,
                    Description = "Credit revenue"
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/v1/finance/journal-entries", journalEntry);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await response.Content.ReadFromJsonAsync<JournalEntryResponse>();
        result.Should().NotBeNull();
        result!.Description.Should().Be("Integration test journal entry");
    }

    [Fact]
    public async Task CreateJournalEntry_WithUnbalancedLines_ShouldReturnBadRequest()
    {
        var journalEntry = new
        {
            EntryDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            Description = "Unbalanced entry",
            Reference = "TEST-JE-002",
            Lines = new[]
            {
                new
                {
                    AccountId = "A0000000-0000-0000-0000-000000000001",
                    Debit = 5000.00m,
                    Credit = 0m,
                    Description = "Debit"
                },
                new
                {
                    AccountId = "A0000000-0000-0000-0000-000000000006",
                    Debit = 0m,
                    Credit = 3000.00m,
                    Description = "Credit"
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/v1/finance/journal-entries", journalEntry);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateJournalEntry_WithSingleLine_ShouldReturnBadRequest()
    {
        var journalEntry = new
        {
            EntryDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            Description = "Single line entry",
            Reference = "TEST-JE-003",
            Lines = new[]
            {
                new
                {
                    AccountId = "A0000000-0000-0000-0000-000000000001",
                    Debit = 5000.00m,
                    Credit = 0m,
                    Description = "Single line"
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/v1/finance/journal-entries", journalEntry);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateJournalEntry_WithNoLines_ShouldReturnBadRequest()
    {
        var journalEntry = new
        {
            EntryDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            Description = "No lines entry",
            Reference = "TEST-JE-004",
            Lines = Array.Empty<object>()
        };

        var response = await _client.PostAsJsonAsync("/api/v1/finance/journal-entries", journalEntry);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetJournalEntries_ShouldReturnOkWithEntries()
    {
        var response = await _client.GetAsync("/api/v1/finance/journal-entries");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var entries = await response.Content.ReadFromJsonAsync<List<JournalEntryResponse>>();
        entries.Should().NotBeNull();
    }

    private class ChartOfAccountResponse
    {
        public Guid Id { get; set; }
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    private class JournalEntryResponse
    {
        public Guid Id { get; set; }
        public string EntryNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsPosted { get; set; }
    }
}
