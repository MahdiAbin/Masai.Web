using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.OrderAgg
{
    public class OrderItem : BaseEntity
    {
        public OrderItem(int orderId, int productId, int count, int price)
        {
            PriceGuard(price);
            CountGuard(count);
            OrderId = orderId;
            ProductId = productId;
            Count = count;
            Price = price;
        }

        public int OrderId { get; private set; }
        public int ProductId { get; private set; }
        public int Count { get; internal set; }
        public int Price { get; private set; }
        public int TotalPrice => Count * Price;

        public void IncreaseCount(int count)
        {
            Count += count;
        }

        public void DecreaseCount(int count)
        {
            if (Count == 1)
                return;
            if (Count - count <= 0)
                return;

            Count -= count;
        }

        public void PriceGuard(int newPrice)
        {
            if (newPrice < 100)
                throw new InvalidDomainDataException("مبلغ کالا نامعتبر است");
        }

        public void CountGuard(int count)
        {
            if (count < 1)
                throw new InvalidDomainDataException();
        }
    }
}
