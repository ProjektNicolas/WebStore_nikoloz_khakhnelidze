using WebStore.Application.DTOs;
using WebStore.Application.Interfaces.Repositories;
using WebStore.Application.Interfaces.Services;

namespace WebStore.Application.Services;

public sealed class CustomerAuthService : ICustomerAuthService
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomerAuthService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Customer> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required.", nameof(username));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        var existing = _unitOfWork.CustomerRepository
            .Query(customer => customer.Email == email)
            .FirstOrDefault();

        if (existing != null)
            throw new InvalidOperationException("A customer with this email already exists.");

        var customer = new Customer
        {
            Username = username,
            Email = email,
            PasswordHash = PasswordHelper.Hash(password),
            Activity = new ActivityInfo()
        };

        await _unitOfWork.CustomerRepository.InsertAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer;
    }

    public Task<string?> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var customer = _unitOfWork.CustomerRepository
            .Query(x => x.Email == email)
            .FirstOrDefault();

        if (customer == null || !ServiceRules.IsActive(customer) || !PasswordHelper.Matches(password, customer.PasswordHash))
            return Task.FromResult<string?>(null);

        return Task.FromResult<string?>(SessionTokenStore.CreateCustomerToken(customer.Id));
    }

    public Task LogoutAsync(string token, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SessionTokenStore.RemoveCustomerToken(token);
        return Task.CompletedTask;
    }

    public Task<Customer?> GetProfileAsync(int customerId, CancellationToken cancellationToken = default)
    {
        ServiceRules.EnsurePositive(customerId, nameof(customerId));
        return _unitOfWork.CustomerRepository.GetByIdAsync(customerId, cancellationToken);
    }

    public async Task<Customer?> UpdateProfileAsync(int customerId, string username, string email, CancellationToken cancellationToken = default)
    {
        ServiceRules.EnsurePositive(customerId, nameof(customerId));

        var customer = await _unitOfWork.CustomerRepository.GetByIdAsync(customerId, cancellationToken);
        if (customer == null)
            return null;

        customer.Username = username;
        customer.Email = email;
        customer.Activity ??= new ActivityInfo();
        customer.Activity.UpdateDate = DateTime.UtcNow;

        await _unitOfWork.CustomerRepository.UpdateAsync(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer;
    }

    public async Task ChangePasswordAsync(int customerId, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        ServiceRules.EnsurePositive(customerId, nameof(customerId));

        var customer = await _unitOfWork.CustomerRepository.GetByIdAsync(customerId, cancellationToken)
            ?? throw new InvalidOperationException("Customer was not found.");

        if (!PasswordHelper.Matches(currentPassword, customer.PasswordHash))
            throw new InvalidOperationException("Current password is not correct.");

        customer.PasswordHash = PasswordHelper.Hash(newPassword);
        customer.Activity ??= new ActivityInfo();
        customer.Activity.UpdateDate = DateTime.UtcNow;

        await _unitOfWork.CustomerRepository.UpdateAsync(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public sealed class CustomerProductService : ICustomerProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomerProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<IReadOnlyList<Product>>(_unitOfWork.ProductRepository
            .Query(product => product.Activity.IsActive)
            .ToList());
    }

    public Task<Product?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ServiceRules.EnsurePositive(productId, nameof(productId));

        var product = _unitOfWork.ProductRepository
            .Query(x => x.Id == productId && x.Activity.IsActive, x => x.Category)
            .FirstOrDefault();

        return Task.FromResult(product);
    }

    public Task<IReadOnlyList<Product>> SearchProductsAsync(string searchText, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        searchText ??= string.Empty;

        return Task.FromResult<IReadOnlyList<Product>>(_unitOfWork.ProductRepository
            .Query(product => product.Activity.IsActive && product.Name.Contains(searchText))
            .ToList());
    }

    public Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ServiceRules.EnsurePositive(categoryId, nameof(categoryId));

        return Task.FromResult<IReadOnlyList<Product>>(_unitOfWork.ProductRepository
            .Query(product => product.Activity.IsActive && product.CategoryId == categoryId)
            .ToList());
    }

    public Task<IReadOnlyList<Product>> FilterProductsAsync(decimal? minPrice, decimal? maxPrice, bool onlyAvailable, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var products = _unitOfWork.ProductRepository.Query(product => product.Activity.IsActive).AsEnumerable();

        if (minPrice.HasValue)
            products = products.Where(product => product.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            products = products.Where(product => product.Price <= maxPrice.Value);

        if (onlyAvailable)
            products = products.Where(product => product.Quantity > 0);

        return Task.FromResult<IReadOnlyList<Product>>(products.ToList());
    }

    public Task<IReadOnlyList<Product>> SortProductsAsync(string sortBy, bool descending = false, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var products = _unitOfWork.ProductRepository
            .Query(product => product.Activity.IsActive)
            .AsEnumerable();

        products = sortBy.Trim().ToLowerInvariant() switch
        {
            "price" => descending ? products.OrderByDescending(x => x.Price) : products.OrderBy(x => x.Price),
            "quantity" => descending ? products.OrderByDescending(x => x.Quantity) : products.OrderBy(x => x.Quantity),
            _ => descending ? products.OrderByDescending(x => x.Name) : products.OrderBy(x => x.Name)
        };

        return Task.FromResult<IReadOnlyList<Product>>(products.ToList());
    }
}

public sealed class CustomerCartService : ICustomerCartService
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomerCartService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<Cart?> GetCartAsync(int customerId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ServiceRules.EnsurePositive(customerId, nameof(customerId));

        return Task.FromResult(LoadCart(customerId));
    }

    public async Task<CartItem> AddToCartAsync(int customerId, int productId, int quantity, CancellationToken cancellationToken = default)
    {
        ServiceRules.EnsurePositive(customerId, nameof(customerId));
        ServiceRules.EnsurePositive(productId, nameof(productId));
        ServiceRules.EnsurePositive(quantity, nameof(quantity));

        var cart = await EnsureCartAsync(customerId, cancellationToken);
        var product = await _unitOfWork.ProductRepository.GetByIdAsync(productId, cancellationToken)
            ?? throw new InvalidOperationException("Product was not found.");

        if (!ServiceRules.IsActive(product) || product.Quantity < quantity)
            throw new InvalidOperationException("Product is not available in the requested quantity.");

        var item = LoadCartItem(customerId, productId);
        if (item == null)
        {
            item = new CartItem
            {
                CartId = cart.Id,
                Cart = cart,
                ProductId = product.Id,
                Product = product,
                Quantity = quantity,
                ItemAddedDate = DateTime.UtcNow
            };
            await _unitOfWork.CartItemRepository.InsertAsync(item, cancellationToken);
        }
        else
        {
            item.Quantity += quantity;
            await _unitOfWork.CartItemRepository.UpdateAsync(item);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task RemoveFromCartAsync(int customerId, int productId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var item = LoadCartItem(customerId, productId);
        if (item == null)
            return;

        _unitOfWork.CartItemRepository.Delete(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<CartItem> IncreaseCartItemQuantityAsync(int customerId, int productId, int amount = 1, CancellationToken cancellationToken = default)
    {
        ServiceRules.EnsurePositive(amount, nameof(amount));

        var item = LoadCartItem(customerId, productId)
            ?? throw new InvalidOperationException("Cart item was not found.");

        item.Quantity += amount;
        await _unitOfWork.CartItemRepository.UpdateAsync(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return item;
    }

    public async Task<CartItem?> DecreaseCartItemQuantityAsync(int customerId, int productId, int amount = 1, CancellationToken cancellationToken = default)
    {
        ServiceRules.EnsurePositive(amount, nameof(amount));

        var item = LoadCartItem(customerId, productId);
        if (item == null)
            return null;

        if (item.Quantity <= amount)
        {
            _unitOfWork.CartItemRepository.Delete(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return null;
        }

        item.Quantity -= amount;
        await _unitOfWork.CartItemRepository.UpdateAsync(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return item;
    }

    public async Task ClearCartAsync(int customerId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        foreach (var item in LoadCartItems(customerId))
            _unitOfWork.CartItemRepository.Delete(item);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public Task<decimal> GetCartTotalAsync(int customerId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var total = LoadCartItems(customerId)
            .Sum(item => item.Product.Price * item.Quantity);

        return Task.FromResult(total);
    }

    private async Task<Cart> EnsureCartAsync(int customerId, CancellationToken cancellationToken)
    {
        var cart = LoadCart(customerId);
        if (cart != null)
            return cart;

        var customer = await _unitOfWork.CustomerRepository.GetByIdAsync(customerId, cancellationToken)
            ?? throw new InvalidOperationException("Customer was not found.");

        cart = new Cart
        {
            Id = customer.Id,
            Customer = customer
        };

        await _unitOfWork.CartRepository.InsertAsync(cart, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return cart;
    }

    private Cart? LoadCart(int customerId)
    {
        var cart = _unitOfWork.CartRepository
            .Query(x => x.Id == customerId, x => x.Customer)
            .FirstOrDefault();

        if (cart != null)
            cart.Items = LoadCartItems(customerId).ToList();

        return cart;
    }

    private CartItem? LoadCartItem(int customerId, int productId) =>
        _unitOfWork.CartItemRepository
            .Query(x => x.CartId == customerId && x.ProductId == productId, x => x.Product, x => x.Cart)
            .FirstOrDefault();

    private List<CartItem> LoadCartItems(int customerId) =>
        _unitOfWork.CartItemRepository
            .Query(x => x.CartId == customerId, x => x.Product, x => x.Cart)
            .ToList();
}

public sealed class CustomerOrderService : ICustomerOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomerOrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Order> CreateOrderAsync(int customerId, CancellationToken cancellationToken = default)
    {
        var order = BuildOrderFromCart(customerId, ServiceRules.Created);

        await _unitOfWork.OrderRepository.InsertAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return order;
    }

    public async Task<Order> PlaceOrderAsync(int customerId, CancellationToken cancellationToken = default)
    {
        var order = BuildOrderFromCart(customerId, ServiceRules.Pending);

        foreach (var orderItem in order.Items)
        {
            if (orderItem.Product.Quantity < orderItem.Quantity)
                throw new InvalidOperationException($"Not enough stock for product {orderItem.Product.Name}.");

            orderItem.Product.Quantity -= orderItem.Quantity;
            await _unitOfWork.ProductRepository.UpdateAsync(orderItem.Product);
        }

        await _unitOfWork.OrderRepository.InsertAsync(order, cancellationToken);

        foreach (var cartItem in LoadCartItems(customerId))
            _unitOfWork.CartItemRepository.Delete(cartItem);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return order;
    }

    public Task<IReadOnlyList<Order>> GetMyOrdersAsync(int customerId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<IReadOnlyList<Order>>(_unitOfWork.OrderRepository
            .Query(order => order.CustomerId == customerId, order => order.Customer, order => order.Items)
            .ToList());
    }

    public Task<Order?> GetMyOrderByIdAsync(int customerId, int orderId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var order = _unitOfWork.OrderRepository
            .Query(x => x.CustomerId == customerId && x.Id == orderId, x => x.Customer, x => x.Items)
            .FirstOrDefault();

        return Task.FromResult(order);
    }

    public async Task CancelOrderAsync(int customerId, int orderId, CancellationToken cancellationToken = default)
    {
        var order = await GetMyOrderByIdAsync(customerId, orderId, cancellationToken)
            ?? throw new InvalidOperationException("Order was not found.");

        if (order.Status is ServiceRules.Paid or ServiceRules.Shipped or ServiceRules.Completed)
            throw new InvalidOperationException("This order can no longer be cancelled.");

        order.Status = ServiceRules.Cancelled;
        await _unitOfWork.OrderRepository.UpdateAsync(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private Order BuildOrderFromCart(int customerId, string status)
    {
        var customer = _unitOfWork.CustomerRepository.GetById(customerId)
            ?? throw new InvalidOperationException("Customer was not found.");

        var cartItems = LoadCartItems(customerId);
        if (cartItems.Count == 0)
            throw new InvalidOperationException("Cart is empty.");

        var order = new Order
        {
            CustomerId = customerId,
            Customer = customer,
            Status = status,
            OrderProcessedDate = DateTime.UtcNow
        };

        foreach (var cartItem in cartItems)
        {
            var orderItem = new OrderItem
            {
                Order = order,
                ProductId = cartItem.ProductId,
                Product = cartItem.Product,
                Quantity = cartItem.Quantity,
                ItemPrice = cartItem.Product.Price
            };

            order.Items.Add(orderItem);
        }

        order.TotalPrice = order.Items.Sum(item => item.ItemPrice * item.Quantity);
        return order;
    }

    private List<CartItem> LoadCartItems(int customerId) =>
        _unitOfWork.CartItemRepository
            .Query(x => x.CartId == customerId, x => x.Product)
            .ToList();
}
