using WebStore.Application.DTOs;

namespace WebStore.Application.Interfaces.Services;

public interface ICustomerAuthService
{
    Task<Customer> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken = default);
    Task<string?> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
    Task LogoutAsync(string token, CancellationToken cancellationToken = default);
    Task<Customer?> GetProfileAsync(int customerId, CancellationToken cancellationToken = default);
    Task<Customer?> UpdateProfileAsync(int customerId, string username, string email, CancellationToken cancellationToken = default);
    Task ChangePasswordAsync(int customerId, string currentPassword, string newPassword, CancellationToken cancellationToken = default);
}

public interface ICustomerProductService
{
    Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> SearchProductsAsync(string searchText, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> FilterProductsAsync(decimal? minPrice, decimal? maxPrice, bool onlyAvailable, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> SortProductsAsync(string sortBy, bool descending = false, CancellationToken cancellationToken = default);
}

public interface ICustomerCartService
{
    Task<Cart?> GetCartAsync(int customerId, CancellationToken cancellationToken = default);
    Task<CartItem> AddToCartAsync(int customerId, int productId, int quantity, CancellationToken cancellationToken = default);
    Task RemoveFromCartAsync(int customerId, int productId, CancellationToken cancellationToken = default);
    Task<CartItem> IncreaseCartItemQuantityAsync(int customerId, int productId, int amount = 1, CancellationToken cancellationToken = default);
    Task<CartItem?> DecreaseCartItemQuantityAsync(int customerId, int productId, int amount = 1, CancellationToken cancellationToken = default);
    Task ClearCartAsync(int customerId, CancellationToken cancellationToken = default);
    Task<decimal> GetCartTotalAsync(int customerId, CancellationToken cancellationToken = default);
}

public interface ICustomerOrderService
{
    Task<Order> CreateOrderAsync(int customerId, CancellationToken cancellationToken = default);
    Task<Order> PlaceOrderAsync(int customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetMyOrdersAsync(int customerId, CancellationToken cancellationToken = default);
    Task<Order?> GetMyOrderByIdAsync(int customerId, int orderId, CancellationToken cancellationToken = default);
    Task CancelOrderAsync(int customerId, int orderId, CancellationToken cancellationToken = default);
}
