using WebStore.Application.DTOs;
using WebStore.Application.Interfaces.Repositories;
using WebStore.Application.Interfaces.Services;

namespace WebStore.Application.Services;

public sealed class AdminAuthService : IAdminAuthService
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminAuthService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<string?> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var admin = _unitOfWork.AdminRepository
            .Query(x => x.Username == username)
            .FirstOrDefault();

        if (admin == null || !ServiceRules.IsActive(admin) || !PasswordHelper.Matches(password, admin.PasswordHash))
            return Task.FromResult<string?>(null);

        return Task.FromResult<string?>(SessionTokenStore.CreateAdminToken(admin.Id));
    }

    public Task LogoutAsync(string token, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SessionTokenStore.RemoveAdminToken(token);
        return Task.CompletedTask;
    }

    public Task<Admin?> GetProfileAsync(int adminId, CancellationToken cancellationToken = default)
    {
        ServiceRules.EnsurePositive(adminId, nameof(adminId));
        return _unitOfWork.AdminRepository.GetByIdAsync(adminId, cancellationToken);
    }

    public async Task<Admin?> UpdateProfileAsync(int adminId, string username, string email, CancellationToken cancellationToken = default)
    {
        ServiceRules.EnsurePositive(adminId, nameof(adminId));

        var admin = await _unitOfWork.AdminRepository.GetByIdAsync(adminId, cancellationToken);
        if (admin == null)
            return null;

        admin.Username = username;
        admin.Email = email;
        admin.Activity ??= new ActivityInfo();
        admin.Activity.UpdateDate = DateTime.UtcNow;

        await _unitOfWork.AdminRepository.UpdateAsync(admin);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return admin;
    }

    public async Task ChangePasswordAsync(int adminId, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        ServiceRules.EnsurePositive(adminId, nameof(adminId));

        var admin = await _unitOfWork.AdminRepository.GetByIdAsync(adminId, cancellationToken)
            ?? throw new InvalidOperationException("Admin was not found.");

        if (!PasswordHelper.Matches(currentPassword, admin.PasswordHash))
            throw new InvalidOperationException("Current password is not correct.");

        admin.PasswordHash = PasswordHelper.Hash(newPassword);
        admin.Activity ??= new ActivityInfo();
        admin.Activity.UpdateDate = DateTime.UtcNow;

        await _unitOfWork.AdminRepository.UpdateAsync(admin);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public sealed class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Category> CreateCategoryAsync(string name, string? description = null, CancellationToken cancellationToken = default)
    {
        var category = new Category
        {
            Name = name,
            Description = description,
            Activity = new ActivityInfo()
        };

        await _unitOfWork.CategoryRepository.InsertAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return category;
    }

    public Task<IReadOnlyList<Category>> GetAllCategoriesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<IReadOnlyList<Category>>(_unitOfWork.CategoryRepository
            .Query(category => true)
            .ToList());
    }

    public Task<Category?> GetCategoryByIdAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        ServiceRules.EnsurePositive(categoryId, nameof(categoryId));
        return _unitOfWork.CategoryRepository.GetByIdAsync(categoryId, cancellationToken);
    }

    public async Task<Category?> UpdateCategoryAsync(int categoryId, string name, string? description = null, CancellationToken cancellationToken = default)
    {
        var category = await GetCategoryByIdAsync(categoryId, cancellationToken);
        if (category == null)
            return null;

        category.Name = name;
        category.Description = description;
        category.Activity ??= new ActivityInfo();
        category.Activity.UpdateDate = DateTime.UtcNow;

        await _unitOfWork.CategoryRepository.UpdateAsync(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return category;
    }

    public async Task DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        var category = await GetCategoryByIdAsync(categoryId, cancellationToken);
        if (category == null)
            return;

        _unitOfWork.CategoryRepository.Delete(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ActivateCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        var category = await GetCategoryByIdAsync(categoryId, cancellationToken)
            ?? throw new InvalidOperationException("Category was not found.");

        ServiceRules.SetActive(category, true);
        await _unitOfWork.CategoryRepository.UpdateAsync(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        var category = await GetCategoryByIdAsync(categoryId, cancellationToken)
            ?? throw new InvalidOperationException("Category was not found.");

        ServiceRules.SetActive(category, false);
        await _unitOfWork.CategoryRepository.UpdateAsync(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public sealed class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Product> CreateProductAsync(string name, decimal price, int quantity, int categoryId, string? description = null, CancellationToken cancellationToken = default)
    {
        ServiceRules.EnsureMoney(price, nameof(price));
        ServiceRules.EnsurePositive(categoryId, nameof(categoryId));

        var category = await _unitOfWork.CategoryRepository.GetByIdAsync(categoryId, cancellationToken)
            ?? throw new InvalidOperationException("Category was not found.");

        var product = new Product
        {
            Name = name,
            Price = price,
            Quantity = quantity,
            CategoryId = category.Id,
            Category = category,
            Description = description,
            Activity = new ActivityInfo()
        };

        await _unitOfWork.ProductRepository.InsertAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return product;
    }

    public Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<IReadOnlyList<Product>>(_unitOfWork.ProductRepository
            .Query(product => true, product => product.Category)
            .ToList());
    }

    public Task<Product?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ServiceRules.EnsurePositive(productId, nameof(productId));

        var product = _unitOfWork.ProductRepository
            .Query(x => x.Id == productId, x => x.Category)
            .FirstOrDefault();

        return Task.FromResult(product);
    }

    public async Task<Product?> UpdateProductAsync(int productId, string name, decimal price, int quantity, int categoryId, string? description = null, CancellationToken cancellationToken = default)
    {
        var product = await GetProductByIdAsync(productId, cancellationToken);
        if (product == null)
            return null;

        var category = await _unitOfWork.CategoryRepository.GetByIdAsync(categoryId, cancellationToken)
            ?? throw new InvalidOperationException("Category was not found.");

        product.Name = name;
        product.Price = price;
        product.Quantity = quantity;
        product.CategoryId = category.Id;
        product.Category = category;
        product.Description = description;
        product.Activity ??= new ActivityInfo();
        product.Activity.UpdateDate = DateTime.UtcNow;

        await _unitOfWork.ProductRepository.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return product;
    }

    public async Task DeleteProductAsync(int productId, CancellationToken cancellationToken = default)
    {
        var product = await GetProductByIdAsync(productId, cancellationToken);
        if (product == null)
            return;

        _unitOfWork.ProductRepository.Delete(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public Task ActivateProductAsync(int productId, CancellationToken cancellationToken = default) =>
        SetProductActivityAsync(productId, true, cancellationToken);

    public Task DeactivateProductAsync(int productId, CancellationToken cancellationToken = default) =>
        SetProductActivityAsync(productId, false, cancellationToken);

    public Task<IReadOnlyList<Product>> SearchProductsAsync(string searchText, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        searchText ??= string.Empty;

        return Task.FromResult<IReadOnlyList<Product>>(_unitOfWork.ProductRepository
            .Query(product => product.Name.Contains(searchText) || (product.Description != null && product.Description.Contains(searchText)))
            .ToList());
    }

    public Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<IReadOnlyList<Product>>(_unitOfWork.ProductRepository
            .Query(product => product.CategoryId == categoryId)
            .ToList());
    }

    public async Task<Product?> UpdateProductStockAsync(int productId, int quantity, CancellationToken cancellationToken = default)
    {
        var product = await GetProductByIdAsync(productId, cancellationToken);
        if (product == null)
            return null;

        product.Quantity = quantity;
        product.Activity ??= new ActivityInfo();
        product.Activity.UpdateDate = DateTime.UtcNow;

        await _unitOfWork.ProductRepository.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return product;
    }

    public async Task<Product?> UpdateProductPriceAsync(int productId, decimal price, CancellationToken cancellationToken = default)
    {
        var product = await GetProductByIdAsync(productId, cancellationToken);
        if (product == null)
            return null;

        product.Price = price;
        product.Activity ??= new ActivityInfo();
        product.Activity.UpdateDate = DateTime.UtcNow;

        await _unitOfWork.ProductRepository.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return product;
    }

    private async Task SetProductActivityAsync(int productId, bool isActive, CancellationToken cancellationToken)
    {
        var product = await GetProductByIdAsync(productId, cancellationToken)
            ?? throw new InvalidOperationException("Product was not found.");

        ServiceRules.SetActive(product, isActive);
        await _unitOfWork.ProductRepository.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public sealed class CustomerManagementService : ICustomerManagementService
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomerManagementService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<IReadOnlyList<Customer>> GetAllCustomersAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<IReadOnlyList<Customer>>(_unitOfWork.CustomerRepository
            .Query(customer => true)
            .ToList());
    }

    public Task<Customer?> GetCustomerByIdAsync(int customerId, CancellationToken cancellationToken = default)
    {
        ServiceRules.EnsurePositive(customerId, nameof(customerId));
        return _unitOfWork.CustomerRepository.GetByIdAsync(customerId, cancellationToken);
    }

    public Task<IReadOnlyList<Customer>> SearchCustomersAsync(string searchText, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        searchText ??= string.Empty;

        return Task.FromResult<IReadOnlyList<Customer>>(_unitOfWork.CustomerRepository
            .Query(customer => customer.Username.Contains(searchText) || customer.Email.Contains(searchText))
            .ToList());
    }

    public Task ActivateCustomerAsync(int customerId, CancellationToken cancellationToken = default) =>
        SetCustomerActivityAsync(customerId, true, cancellationToken);

    public Task DeactivateCustomerAsync(int customerId, CancellationToken cancellationToken = default) =>
        SetCustomerActivityAsync(customerId, false, cancellationToken);

    private async Task SetCustomerActivityAsync(int customerId, bool isActive, CancellationToken cancellationToken)
    {
        var customer = await GetCustomerByIdAsync(customerId, cancellationToken)
            ?? throw new InvalidOperationException("Customer was not found.");

        ServiceRules.SetActive(customer, isActive);
        await _unitOfWork.CustomerRepository.UpdateAsync(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public sealed class AdminCartService : IAdminCartService
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminCartService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<Cart?> GetCustomerCartAsync(int customerId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var cart = _unitOfWork.CartRepository
            .Query(x => x.Id == customerId, x => x.Customer)
            .FirstOrDefault();

        if (cart != null)
            cart.Items = GetCustomerCartItems(customerId);

        return Task.FromResult(cart);
    }

    public Task<IReadOnlyList<CartItem>> GetCustomerCartItemsAsync(int customerId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<CartItem>>(GetCustomerCartItems(customerId));
    }

    private List<CartItem> GetCustomerCartItems(int customerId) =>
        _unitOfWork.CartItemRepository
            .Query(x => x.CartId == customerId, x => x.Product, x => x.Cart)
            .ToList();
}

public sealed class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<IReadOnlyList<Order>> GetAllOrdersAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<IReadOnlyList<Order>>(_unitOfWork.OrderRepository
            .Query(order => true, order => order.Customer, order => order.Items)
            .ToList());
    }

    public Task<Order?> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var order = _unitOfWork.OrderRepository
            .Query(x => x.Id == orderId, x => x.Customer, x => x.Items)
            .FirstOrDefault();

        return Task.FromResult(order);
    }

    public Task<IReadOnlyList<Order>> SearchOrdersAsync(string searchText, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        searchText ??= string.Empty;

        return Task.FromResult<IReadOnlyList<Order>>(_unitOfWork.OrderRepository
            .Query(order => order.Status.Contains(searchText) || order.Customer.Username.Contains(searchText) || order.Customer.Email.Contains(searchText), order => order.Customer)
            .ToList());
    }

    public Task<IReadOnlyList<Order>> GetOrdersByStatusAsync(string status, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<IReadOnlyList<Order>>(_unitOfWork.OrderRepository
            .Query(order => order.Status == status, order => order.Customer, order => order.Items)
            .ToList());
    }

    public Task<IReadOnlyList<Order>> GetOrdersByCustomerAsync(int customerId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<IReadOnlyList<Order>>(_unitOfWork.OrderRepository
            .Query(order => order.CustomerId == customerId, order => order.Customer, order => order.Items)
            .ToList());
    }

    public async Task<Order?> UpdateOrderStatusAsync(int orderId, string status, CancellationToken cancellationToken = default)
    {
        var order = await GetOrderByIdAsync(orderId, cancellationToken);
        if (order == null)
            return null;

        order.Status = status;
        await _unitOfWork.OrderRepository.UpdateAsync(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return order;
    }

    public Task<Order?> MarkOrderAsPendingAsync(int orderId, CancellationToken cancellationToken = default) =>
        UpdateOrderStatusAsync(orderId, ServiceRules.Pending, cancellationToken);

    public Task<Order?> MarkOrderAsPaidAsync(int orderId, CancellationToken cancellationToken = default) =>
        UpdateOrderStatusAsync(orderId, ServiceRules.Paid, cancellationToken);

    public Task<Order?> MarkOrderAsShippedAsync(int orderId, CancellationToken cancellationToken = default) =>
        UpdateOrderStatusAsync(orderId, ServiceRules.Shipped, cancellationToken);

    public Task<Order?> MarkOrderAsCompletedAsync(int orderId, CancellationToken cancellationToken = default) =>
        UpdateOrderStatusAsync(orderId, ServiceRules.Completed, cancellationToken);

    public Task<Order?> MarkOrderAsCancelledAsync(int orderId, CancellationToken cancellationToken = default) =>
        UpdateOrderStatusAsync(orderId, ServiceRules.Cancelled, cancellationToken);
}
