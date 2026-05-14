using WebStore.Domain.Resources;

namespace WebStore.Domain.Entities;

public sealed class Order
{
    public int Id { get; private set; }
    public int CustomerId { get; private set; }
    public DateTime OrderProcessedDate { get; private set; }


    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public decimal TotalPrice => _items.Sum(x => x.TotalPrice);

    private Order() { }

    public static Order Create(int customerId, List<OrderItem> items)
    {
        if (customerId <= 0)
            throw new ArgumentNullException(OrderDomainMessages.CustomerRequired);

        if (items == null || !items.Any())
            throw new ArgumentNullException(OrderDomainMessages.OrderItemsRequired);

        var order = new Order
        {
            CustomerId = customerId,
            OrderProcessedDate = DateTime.UtcNow 
        };

        order._items.AddRange(items);

        return order;
    }

    public static void SetId(Order order, int id)
    {
        if (order == null)
            throw new ArgumentNullException(OrderDomainMessages.EmptyOrder);

        if (id < 0)
            throw new ArgumentNullException(OrderDomainMessages.NegativeId);

        order.Id = id;
    }

    public sealed class OrderItem
    {
        public int Id { get; private set; }
        public int ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal TotalPrice => UnitPrice * Quantity;

        private OrderItem() { }

        public static OrderItem Create(int productId, int quantity, decimal unitPrice)
        {
            if (quantity <= 0)
                throw new ArgumentNullException(OrderDomainMessages.InvalidQuantity);

            if (unitPrice <= 0)
                throw new ArgumentNullException(OrderDomainMessages.InvalidPrice);

            return new OrderItem
            {
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = unitPrice
            };
        }
    }
}
