using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Domain
{
    public class BaseEntity
    {
        public int Id { get; private set; }
        public DateTime CreationDate { get; }

        public BaseEntity()
        {
            CreationDate = new DateTime();
        }
    }
}