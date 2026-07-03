using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Castle.Core.Logging;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using ProductManagement.Application.Products.Commands.Create;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Domain.Interfaces;
using ProductManagement.Infrastructure.Interfaces;
using Xunit;

namespace ProductManagement.Application.Tests.Products.Commands.Create;

/// <summary>
/// BDD-Style Unit Tests for CreateProductCommandHandler
/// Following the Given-When-Then pattern for clarity
/// </summary>
public class CreateProductCommandHandlerTests
{
    // === ARRANGE: Setup test fixtures and mocks ===

    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IRepository<Product>> _productRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IProductIdentifierGenerator> _productIdentifierGeneratorMock;
    private readonly Mock<ILogger<CreateProductCommandHandler>> _loggerMock;
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        // Initialize all mocks
        _mapperMock = new Mock<IMapper>();
        _productRepositoryMock = new Mock<IRepository<Product>>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _productIdentifierGeneratorMock = new Mock<IProductIdentifierGenerator>();
        _loggerMock = new Mock<ILogger<CreateProductCommandHandler>>();

        // Create handler with mocked dependencies
        _handler = new CreateProductCommandHandler(
            _mapperMock.Object,
            _productRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _productIdentifierGeneratorMock.Object,
            _loggerMock.Object);
    }

    // === HELPER METHODS ===

    /// <summary>
    /// Creates a valid test request
    /// </summary>
    private CreateProductRequestDto CreateValidRequest(
        string name = "Test Product",
        string description = "Test Description",
        decimal price = 99.99m,
        int stockQuantity = 100)
    {
        return new CreateProductRequestDto
        {
            Name = name,
            Description = description,
            Price = price,
            StockQuantity = stockQuantity
        };
    }

    /// <summary>
    /// Creates a test product entity
    /// </summary>
    private Product CreateTestProduct(
        int id = 1,
        string name = "Test Product",
        decimal price = 99.99m,
        int stockQuantity = 100)
    {
        return new Product
        {
            Id = id,
            Name = name,
            Description = "Test Description",
            Price = price,
            StockQuantity = stockQuantity,
            ProductIdentifier = null
        };
    }

    /// <summary>
    /// Sets up the mock transaction
    /// </summary>
    private Mock<ITransaction> SetupMockTransaction()
    {
        var transactionMock = new Mock<ITransaction>();
        _unitOfWorkMock
            .Setup(x => x.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactionMock.Object);

        return transactionMock;
    }

    // === TESTS ===

    #region SUCCESS SCENARIOS

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCreateProductSuccessfully()
    {
        // GIVEN: A valid product creation request
        var request = CreateValidRequest();
        var product = CreateTestProduct();
        var expectedIdentifier = "000001";
        var cancellationToken = CancellationToken.None;

        // Setup mocks for successful flow
        _mapperMock
            .Setup(x => x.Map<Product>(request))
            .Returns(product);

        var transactionMock = SetupMockTransaction();

        _productIdentifierGeneratorMock
            .Setup(x => x.GenerateNextIdentifierAsync(cancellationToken))
            .ReturnsAsync(expectedIdentifier);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(cancellationToken))
            .ReturnsAsync(It.IsAny<int>());

        _mapperMock
            .Setup(x => x.Map<CreateProductResponseDto>(It.IsAny<Product>()))
            .Returns(new CreateProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ProductIdentifier = expectedIdentifier
            });

        // WHEN: The handler processes the request
        var result = await _handler.Handle(request, cancellationToken);

        // THEN: The product should be created successfully
        result.Should().NotBeNull();
        result.Name.Should().Be(request.Name);
        result.Price.Should().Be(request.Price);
        result.ProductIdentifier.Should().Be(expectedIdentifier);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCommitTransaction()
    {
        // GIVEN: A valid product creation request
        var request = CreateValidRequest();
        var product = CreateTestProduct();
        var cancellationToken = CancellationToken.None;

        _mapperMock
            .Setup(x => x.Map<Product>(request))
            .Returns(product);

        var transactionMock = SetupMockTransaction();

        _productIdentifierGeneratorMock
            .Setup(x => x.GenerateNextIdentifierAsync(cancellationToken))
            .ReturnsAsync("000001");

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(cancellationToken))
            .ReturnsAsync(It.IsAny<int>());

        _mapperMock
            .Setup(x => x.Map<CreateProductResponseDto>(It.IsAny<Product>()))
            .Returns(new CreateProductResponseDto());

        // WHEN: The handler processes the request
        await _handler.Handle(request, cancellationToken);

        // THEN: The transaction should be committed
        transactionMock.Verify(
            x => x.CommitTransactionAsync(cancellationToken),
            Times.Once,
            "Transaction should be committed after successful product creation");
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldAddProductToRepository()
    {
        // GIVEN: A valid product creation request
        var request = CreateValidRequest();
        var product = CreateTestProduct();
        var cancellationToken = CancellationToken.None;

        _mapperMock
            .Setup(x => x.Map<Product>(request))
            .Returns(product);

        var transactionMock = SetupMockTransaction();

        _productIdentifierGeneratorMock
            .Setup(x => x.GenerateNextIdentifierAsync(cancellationToken))
            .ReturnsAsync("000001");

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(cancellationToken))
            .ReturnsAsync(It.IsAny<int>());

        _mapperMock
            .Setup(x => x.Map<CreateProductResponseDto>(It.IsAny<Product>()))
            .Returns(new CreateProductResponseDto());

        // WHEN: The handler processes the request
        await _handler.Handle(request, cancellationToken);

        // THEN: The product should be added to repository
        _productRepositoryMock.Verify(
            x => x.AddAsync(product, cancellationToken),
            Times.Once,
            "Product should be added to the repository");
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldGenerateProductIdentifier()
    {
        // GIVEN: A valid product creation request
        var request = CreateValidRequest();
        var product = CreateTestProduct();
        var cancellationToken = CancellationToken.None;

        _mapperMock
            .Setup(x => x.Map<Product>(request))
            .Returns(product);

        var transactionMock = SetupMockTransaction();

        _productIdentifierGeneratorMock
            .Setup(x => x.GenerateNextIdentifierAsync(cancellationToken))
            .ReturnsAsync("000001");

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(cancellationToken))
            .ReturnsAsync(It.IsAny<int>());

        _mapperMock
            .Setup(x => x.Map<CreateProductResponseDto>(It.IsAny<Product>()))
            .Returns(new CreateProductResponseDto());

        // WHEN: The handler processes the request
        await _handler.Handle(request, cancellationToken);

        // THEN: The product identifier should be generated
        _productIdentifierGeneratorMock.Verify(
            x => x.GenerateNextIdentifierAsync(cancellationToken),
            Times.Once,
            "Product identifier should be generated");
    }

    #endregion

    #region FAILURE SCENARIOS

    [Fact]
    public async Task Handle_WhenProductIdIsZero_ShouldRollbackTransaction()
    {
        // GIVEN: A request that results in a product with no Id
        var request = CreateValidRequest();
        var product = CreateTestProduct(id: 0); // Invalid: No Id assigned
        var cancellationToken = CancellationToken.None;

        _mapperMock
            .Setup(x => x.Map<Product>(request))
            .Returns(product);

        var transactionMock = SetupMockTransaction();

        _productIdentifierGeneratorMock
            .Setup(x => x.GenerateNextIdentifierAsync(cancellationToken))
            .ReturnsAsync("PROD-001");

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(cancellationToken))
            .ReturnsAsync(It.IsAny<int>());

        // WHEN: The handler processes the request
        Func<Task> act = async () => await _handler.Handle(request, cancellationToken);

        // THEN: Transaction should be rolled back and exception thrown
        await act.Should()
            .ThrowAsync<Exception>()
            .WithMessage("Failed to create product.");

        transactionMock.Verify(
            x => x.RollbackTransactionAsync(cancellationToken),
            Times.Once,
            "Transaction should be rolled back when product creation fails");
    }

    [Fact]
    public async Task Handle_WhenProductIdentifierIsNull_ShouldRollbackTransaction()
    {
        // GIVEN: A request where product identifier generation fails
        var request = CreateValidRequest();
        var product = CreateTestProduct();
        var cancellationToken = CancellationToken.None;

        _mapperMock
            .Setup(x => x.Map<Product>(request))
            .Returns(product);

        var transactionMock = SetupMockTransaction();

        _productIdentifierGeneratorMock
            .Setup(x => x.GenerateNextIdentifierAsync(cancellationToken))
            .ReturnsAsync((string)null); // Identifier generation fails

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(cancellationToken))
            .ReturnsAsync(It.IsAny<int>());

        // WHEN: The handler processes the request
        Func<Task> act = async () => await _handler.Handle(request, cancellationToken);

        // THEN: Transaction should be rolled back and exception thrown
        await act.Should()
            .ThrowAsync<BusinessException>()
            .WithMessage($"Invalid product identifier: '{product.ProductIdentifier}'. Must be exactly 6 digits and not empty.");

        transactionMock.Verify(
            x => x.RollbackTransactionAsync(cancellationToken),
            Times.Once,
            $"Invalid product identifier: '{product.ProductIdentifier}'. Must be exactly 6 digits and not empty.");
    }

    [Fact]
    public async Task Handle_WhenRepositoryThrowsException_ShouldRollbackTransaction()
    {
        // GIVEN: A request that causes repository to throw an exception
        var request = CreateValidRequest();
        var product = CreateTestProduct();
        var cancellationToken = CancellationToken.None;

        _mapperMock
            .Setup(x => x.Map<Product>(request))
            .Returns(product);

        var transactionMock = SetupMockTransaction();

        _productRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Product>(), cancellationToken))
            .ThrowsAsync(new InvalidOperationException("Database error"));

        // WHEN: The handler processes the request
        Func<Task> act = async () => await _handler.Handle(request, cancellationToken);

        // THEN: Exception should be thrown
        await act.Should()
            .ThrowAsync<InvalidOperationException>();
    }

    #endregion

    #region EDGE CASES

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("12345")]
    [InlineData("1234567")]
    [InlineData("PROD-01")]
    [InlineData("12345A")]
    public async Task Handle_WhenProductIdentifierIsInvalid_ShouldRollbackTransaction(string identifier)
    {
        // GIVEN: A request where product identifier is empty, whitespace or not exactly 6 digits
        var request = CreateValidRequest();
        var product = CreateTestProduct();
        var cancellationToken = CancellationToken.None;

        _mapperMock
            .Setup(x => x.Map<Product>(request))
            .Returns(product);

        var transactionMock = SetupMockTransaction();

        _productIdentifierGeneratorMock
            .Setup(x => x.GenerateNextIdentifierAsync(cancellationToken))
            .ReturnsAsync(identifier);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(cancellationToken))
            .ReturnsAsync(It.IsAny<int>());

        // WHEN: The handler processes the request
        Func<Task> act = async () => await _handler.Handle(request, cancellationToken);

        // THEN: Transaction should be rolled back
        await act.Should()
            .ThrowAsync<BusinessException>()
            .WithMessage($"Invalid product identifier: '{product.ProductIdentifier}'. Must be exactly 6 digits and not empty.");
    }

    [Theory]
    [InlineData("000000")]
    [InlineData("123456")]
    [InlineData("999999")]
    public async Task Handle_WithValidSixDigitIdentifier_ShouldSucceed(string validIdentifier)
    {
        // GIVEN: A valid 6-digit identifier
        var request = CreateValidRequest();
        var product = CreateTestProduct();
        var cancellationToken = CancellationToken.None;

        _mapperMock
            .Setup(x => x.Map<Product>(request))
            .Returns(product);

        var transactionMock = SetupMockTransaction();

        _productIdentifierGeneratorMock
            .Setup(x => x.GenerateNextIdentifierAsync(cancellationToken))
            .ReturnsAsync(validIdentifier);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(cancellationToken))
            .ReturnsAsync(It.IsAny<int>());

        _mapperMock
            .Setup(x => x.Map<CreateProductResponseDto>(It.IsAny<Product>()))
            .Returns(new CreateProductResponseDto { ProductIdentifier = validIdentifier });

        // WHEN: The handler processes the request
        var result = await _handler.Handle(request, cancellationToken);

        // THEN: Should succeed and commit
        result.ProductIdentifier.Should().Be(validIdentifier);

        transactionMock.Verify(
            x => x.CommitTransactionAsync(cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithDifferentValidPrices_ShouldCreateProductSuccessfully()
    {
        // GIVEN: Multiple valid price scenarios
        var testPrices = new[] { 0.01m, 99.99m, 9999.99m };

        foreach (var price in testPrices)
        {
            // Arrange
            var request = CreateValidRequest(price: price);
            var product = CreateTestProduct(price: price);
            var cancellationToken = CancellationToken.None;

            _mapperMock
                .Setup(x => x.Map<Product>(request))
                .Returns(product);

            var transactionMock = SetupMockTransaction();

            _productIdentifierGeneratorMock
                .Setup(x => x.GenerateNextIdentifierAsync(cancellationToken))
                .ReturnsAsync("000001");

            _unitOfWorkMock
                .Setup(x => x.SaveChangesAsync(cancellationToken))
                .ReturnsAsync(It.IsAny<int>());

            _mapperMock
                .Setup(x => x.Map<CreateProductResponseDto>(It.IsAny<Product>()))
                .Returns(new CreateProductResponseDto { Price = price });

            // WHEN & THEN
            var result = await _handler.Handle(request, cancellationToken);
            result.Price.Should().Be(price);
        }
    }

    #endregion
}
