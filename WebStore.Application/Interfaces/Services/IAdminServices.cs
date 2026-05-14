using WebStore.Application.DTOs;

namespace WebStore.Application.Interfaces.Services;

public interface IAdminAuthService
{
    Task<string?> LoginAsync(string username, string password, CancellationToken cancellationToken = default);
    Task LogoutAsync(string token, CancellationToken cancellationToken = default);
    Task<Admin?> GetProfileAsync(int adminId, CancellationToken cancellationToken = default);
    Task<Admin?> UpdateProfileAsync(int adminId, string username, string email, CancellationToken cancellationToken = default);
    Task ChangePasswordAsync(int adminId, string currentPassword, string newPassword, CancellationToken cancellationToken = default);
}

public interface ICategoryService
{
    Task<Category> CreateCategoryAsync(string name, string? description = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetAllCategoriesAsync(CancellationToken cancellationToken = default);
    Task<Category?> GetCategoryByIdAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<Category?> UpdateCategoryAsync(int categoryId, string name, string? description = null, CancellationToken cancellationToken = default);
    Task DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task ActivateCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task DeactivateCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
}

public interface IProductService
{
    Task<Product> CreateProductAsync(string name, decimal price, int quantity, int categoryId, string? description = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<Product?> UpdateProductAsync(int productId, string name, decimal price, int quantity, int categoryId, string? description = null, CancellationToken cancellationToken = default);
    Task DeleteProductAsync(int productId, CancellationToken cancellationToken = default);
    Task ActivateProductAsync(int productId, CancellationToken cancellationToken = default);
    Task DeactivateProductAsync(int productId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> SearchProductsAsync(string searchText, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<Product?> UpdateProductStockAsync(int productId, int quantity, CancellationToken cancellationToken = default);
    Task<Product?> UpdateProductPriceAsync(int productId, decimal price, CancellationToken cancellationToken = default);
}

public interface ICustomerManagementService
{
    Task<IReadOnlyList<Customer>> GetAllCustomersAsync(CancellationToken cancellationToken = default);
    Task<Customer?> GetCustomerByIdAsync(int customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Customer>> SearchCustomersAsync(string searchText, CancellationToken cancellationToken = default);
    Task ActivateCustomerAsync(int customerId, CancellationToken cancellationToken = default);
    Task DeactivateCustomerAsync(int customerId, CancellationToken cancellationToken = default);
}

public interface IAdminCartService
{
    Task<Cart?> GetCustomerCartAsync(int customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CartItem>> GetCustomerCartItemsAsync(int customerId, CancellationToken cancellationToken = default);
}

public interface IOrderService
{
    Task<IReadOnlyList<Order>> GetAllOrdersAsync(CancellationToken cancellationToken = default);
    Task<Order?> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> SearchOrdersAsync(string searchText, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetOrdersByStatusAsync(string status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetOrdersByCustomerAsync(int customerId, CancellationToken cancellationToken = default);
    Task<Order?> UpdateOrderStatusAsync(int orderId, string status, CancellationToken cancellationToken = default);
    Task<Order?> MarkOrderAsPendingAsync(int orderId, CancellationToken cancellationToken = default);
    Task<Order?> MarkOrderAsPaidAsync(int orderId, CancellationToken cancellationToken = default);
    Task<Order?> MarkOrderAsShippedAsync(int orderId, CancellationToken cancellationToken = default);
    Task<Order?> MarkOrderAsCompletedAsync(int orderId, CancellationToken cancellationToken = default);
    Task<Order?> MarkOrderAsCancelledAsync(int orderId, CancellationToken cancellationToken = default);
}
