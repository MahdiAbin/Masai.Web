using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.CartAgg
{
    public class Cart : AggregateRoot
    {
        private Cart()
        {

        }

        public Cart(int userId, int discount)
        {
            UserId = userId;
            Discount = discount;
        }

        public int UserId { get; private set; }

        public int Discount { get; private set; }
        public DateTime? LastUpdate { get; private set; }

        public List<CartItem> Items { get; private set; }


        public void AddItem(CartItem item)
        {
            var oldItem = Items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (oldItem != null)
            {
                oldItem.IncreaseCount(item.Count);
                return;
            }
            Items.Add(item);
        }
        public void RemoveItem(int itemId)
        {
            var item = Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
                throw new NullOrEmptyDomainDataException();
            Items.Remove(item);
        }
        public void IncreaseCount(int count,int itemId)
        {
            var item = Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
                throw new NullOrEmptyDomainDataException();
            item.IncreaseCount(count);
        }
        public void DecreaseCount(int count,int itemId)
        {
            var item = Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
                throw new NullOrEmptyDomainDataException();
            item.DecreaseCount(count);
        }
    }
}
