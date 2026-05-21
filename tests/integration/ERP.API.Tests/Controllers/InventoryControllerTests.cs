using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace ERP.API.Tests.Controllers;

public class InventoryControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public InventoryControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProducts_ShouldReturnOkWithProductList()
    {
        var response = await _client.GetAsync("/api/v1/inventory/products");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<ProductResponse>>();
        products.Should().NotBeNull();
        products.Should().NotBeEmpty();
        products!.Count.Should().BeGreaterOrEqualTo(3);
    }

    [Fact]
    public async Task GetProducts_ShouldIncludeLaptop()
    {
        var response = await _client.GetAsync("/api/v1/inventory/products");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<ProductResponse>>();
        products.Should().Contain(p => p.ProductCode == "PRD-001" && p.ProductName == "Laptop");
    }

    [Fact]
    public async Task GetProductById_WithValidId_ShouldReturnProduct()
    {
        var productId = "P0000000-0000-0000-0000-000000000001";

        var response = await _client.GetAsync($"/api/v1/inventory/products/{productId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var product = await response.Content.ReadFromJsonAsync<ProductResponse>();
        product.Should().NotBeNull();
        product!.ProductCode.Should().Be("PRD-001");
        product.ProductName.Should().Be("Laptop");
        product.UnitPrice.Should().Be(1299.99m);
    }

    [Fact]
    public async Task GetProductById_WithInvalidId_ShouldReturnNotFound()
    {
        var invalidId = Guid.NewGuid();

        var response = await _client.GetAsync($"/api/v1/inventory/products/{invalidId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateProduct_WithValidData_ShouldReturnCreated()
    {
        var newProduct = new
        {
            ProductCode = "PRD-100",
            ProductName = "Wireless Mouse",
            Category = "Electronics",
            UnitOfMeasure = "Each",
            UnitPrice = 29.99m,
            CostPrice = 12.00m,
            ReorderLevel = 25
        };

        var response = await _client.PostAsJsonAsync("/api/v1/inventory/products", newProduct);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var product = await response.Content.ReadFromJsonAsync<ProductResponse>();
        product.Should().NotBeNull();
        product!.ProductCode.Should().Be("PRD-100");
        product.ProductName.Should().Be("Wireless Mouse");
    }

    [Fact]
    public async Task CreateProduct_WithDuplicateCode_ShouldReturnConflict()
    {
        var duplicateProduct = new
        {
            ProductCode = "PRD-001",
            ProductName = "Duplicate Laptop",
            Category = "Electronics",
            UnitOfMeasure = "Each",
            UnitPrice = 999.99m,
            CostPrice = 500.00m,
            ReorderLevel = 5
        };

        var response = await _client.PostAsJsonAsync("/api/v1/inventory/products", duplicateProduct);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateProduct_WithEmptyCode_ShouldReturnBadRequest()
    {
        var invalidProduct = new
        {
            ProductCode = "",
            ProductName = "No Code Product",
            Category = "Electronics",
            UnitOfMeasure = "Each",
            UnitPrice = 10.00m,
            CostPrice = 5.00m,
            ReorderLevel = 0
        };

        var response = await _client.PostAsJsonAsync("/api/v1/inventory/products", invalidProduct);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateProduct_WithNegativePrice_ShouldReturnBadRequest()
    {
        var invalidProduct = new
        {
            ProductCode = "PRD-200",
            ProductName = "Negative Price Product",
            Category = "Test",
            UnitOfMeasure = "Each",
            UnitPrice = -10.00m,
            CostPrice = 5.00m,
            ReorderLevel = 0
        };

        var response = await _client.PostAsJsonAsync("/api/v1/inventory/products", invalidProduct);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateProduct_WithNegativeReorderLevel_ShouldReturnBadRequest()
    {
        var invalidProduct = new
        {
            ProductCode = "PRD-300",
            ProductName = "Negative Reorder Product",
            Category = "Test",
            UnitOfMeasure = "Each",
            UnitPrice = 10.00m,
            CostPrice = 5.00m,
            ReorderLevel = -1
        };

        var response = await _client.PostAsJsonAsync("/api/v1/inventory/products", invalidProduct);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateProduct_WithValidData_ShouldReturnOk()
    {
        var productId = "P0000000-0000-0000-0000-000000000001";
        var updateRequest = new
        {
            ProductCode = "PRD-001",
            ProductName = "Laptop Pro",
            Category = "Electronics",
            UnitOfMeasure = "Each",
            UnitPrice = 1499.99m,
            CostPrice = 900.00m,
            ReorderLevel = 15
        };

        var response = await _client.PutAsJsonAsync($"/api/v1/inventory/products/{productId}", updateRequest);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreateStockMovement_WithValidData_ShouldReturnCreated()
    {
        var stockMovement = new
        {
            MovementType = "In",
            ProductId = "P0000000-0000-0000-0000-000000000001",
            WarehouseId = "W0000000-0000-0000-0000-000000000001",
            Quantity = 50,
            UnitCost = 850.00m,
            Reference = "PO-2024-001"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/inventory/stock-movements", stockMovement);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await response.Content.ReadFromJsonAsync<StockMovementResponse>();
        result.Should().NotBeNull();
        result!.MovementType.Should().Be("In");
        result.Quantity.Should().Be(50);
    }

    [Fact]
    public async Task CreateStockMovement_WithInvalidProductId_ShouldReturnBadRequest()
    {
        var stockMovement = new
        {
            MovementType = "In",
            ProductId = Guid.NewGuid().ToString(),
            WarehouseId = "W0000000-0000-0000-0000-000000000001",
            Quantity = 10,
            UnitCost = 100.00m,
            Reference = "PO-2024-002"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/inventory/stock-movements", stockMovement);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateStockMovement_WithZeroQuantity_ShouldReturnBadRequest()
    {
        var stockMovement = new
        {
            MovementType = "In",
            ProductId = "P0000000-0000-0000-0000-000000000001",
            WarehouseId = "W0000000-0000-0000-0000-000000000001",
            Quantity = 0,
            UnitCost = 850.00m,
            Reference = "PO-2024-003"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/inventory/stock-movements", stockMovement);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetStockMovements_ShouldReturnOk()
    {
        var response = await _client.GetAsync("/api/v1/inventory/stock-movements");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetStockMovements_ByProduct_ShouldReturnFilteredResults()
    {
        var productId = "P0000000-0000-0000-0000-000000000001";

        var response = await _client.GetAsync($"/api/v1/inventory/stock-movements?productId={productId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private class ProductResponse
    {
        public Guid Id { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string UnitOfMeasure { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal CostPrice { get; set; }
        public int ReorderLevel { get; set; }
        public bool IsActive { get; set; }
    }

    private class StockMovementResponse
    {
        public Guid Id { get; set; }
        public string MovementType { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public string Reference { get; set; } = string.Empty;
    }
}
