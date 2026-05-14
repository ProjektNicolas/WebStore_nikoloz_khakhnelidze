using WebStore.Domain.Resources;

namespace WebStore.Domain.Entities;

public sealed class Cart
{
    public int Id { get; private set; } 

    private readonly List<CartItem> _items = new();
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    private Cart() { }

    public static Cart Create(int customerId)
    {
        if (customerId <= 0)
            throw new ArgumentNullException(CartDomainMessages.CustomerRequired);

        return new Cart { Id = customerId };
    }

    public void AddOrUpdateItem(int productId, int quantity)
    {
        var existingItem = _items.FirstOrDefault(x => x.ProductId == productId);

        if (existingItem != null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + quantity);
        }
        else
        {
            _items.Add(CartItem.Create(productId, quantity));
        }
    }

    public void RemoveItem(int productId)
    {
        var item = _items.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
        {
            _items.Remove(item);
        }
    }

    public void Clear() => _items.Clear();

    public sealed class CartItem
    {
        public int Id { get; private set; }
        public int ProductId { get; private set; }
        public int Quantity { get; private set; }
        public DateTime ItemAddedDate { get; private set; }

        private CartItem() { }

        public static CartItem Create(int productId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentNullException(CartDomainMessages.InvalidQuantity);

            return new CartItem
            {
                ProductId = productId,
                Quantity = quantity,
                ItemAddedDate = DateTime.UtcNow
            };
        }

        public void UpdateQuantity(int newQuantity)
        {
            if (newQuantity <= 0)
                throw new ArgumentNullException(CartDomainMessages.InvalidQuantity);

            Quantity = newQuantity;
        }

        public static void SetId(CartItem cartItem, int id)
        {
            if (id <= 0)
                throw new ArgumentNullException(CartDomainMessages.InvalidId);

            cartItem.Id = id;
        }
    }
}
