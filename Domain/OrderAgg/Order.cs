using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.OrderAgg.Events;



namespace Shop.Domain.OrderAgg
{
    public class Order : AggregateRoot
    {
        private Order()
        {

        }
        public Order(int userId)
        {
            UserId = userId;
            Status = OrderStatus.Pending;
            Items = new List<OrderItem>();
        }

        public int UserId { get; private set; }
        public OrderStatus Status { get; private set; }
        public OrderAddress Address { get; private set; }
        public int Discount { get; private set; }
        public DateTime? LastUpdate { get; private set; }

        public List<OrderItem> Items { get; private set; }

        public int TotalPrice
        {
            get
            {
                return Items.Sum(i => i.TotalPrice);
            }
        }

        public void AddItem(OrderItem item)
        {
            var oldItem = Items.FirstOrDefault(x => x.ProductId == item.ProductId);
            if (oldItem != null)
            {
                oldItem.IncreaseCount(item.Count);
                return;
            }
            Items.Add(item);
        }
        public void RemoveItem(int itemId)
        {
            ChangeOrderGuard();
            var item = Items.FirstOrDefault(x => x.ProductId == itemId);
            if (item == null)
                throw new NullOrEmptyDomainDataException("سفارش پیدا نشد");
            Items.Remove(item);
        }
        public void IncreaseItemCount(int count, int itemId)
        {
            ChangeOrderGuard();
            var item = Items.FirstOrDefault(x => x.Id == itemId);
            if (item == null)
                throw new NullOrEmptyDomainDataException("item");
            item.IncreaseCount(count);
        }
        public void DecreaseItemCount(int count, int itemId)
        {
            ChangeOrderGuard();
            var item = Items.FirstOrDefault(x => x.Id == itemId);
            if (item == null)
                throw new NullOrEmptyDomainDataException("item");
            item.DecreaseCount(count);
        }
        public void Finally()
        {
            Status = OrderStatus.Finally;
            LastUpdate = DateTime.Now;
            AddDomainEvent(new OrderFinalized(Id));
        }
        public void ChangeStatus(OrderStatus status)
        {
            Status = status;
            LastUpdate = DateTime.Now;
        }
        public void Checkout(OrderAddress orderAddress)
        {
            ChangeOrderGuard();
            Address = orderAddress;
        }


        public void ChangeOrderGuard()
        {
            if (Status == OrderStatus.Pending)
                throw new InvalidDomainDataException("امکان ویرایش سفارش وجود ندارد");
        }
    }
}
