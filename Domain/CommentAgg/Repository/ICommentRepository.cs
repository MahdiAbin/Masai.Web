using Common.Domain.Repository;
using Shop.Domain.CommentAgg;
using System.Collections.Generic;

namespace Shop.omain.CommentAgg.Repository
{
    public interface ICommentRepository:IBaseRepository<Comment>
    {
        Task<List<CommentResult>> GetByUserId(int userId);
    }

    public class CommentResult
    {
        public int Id { get; set; }
        public int ProductId { get;  set; }
        public int UserId { get;  set; }
        public string Text { get;  set; }
        public CommentStatus Status { get;  set; }
        public DateTime? LastUpdate { get;  set; }
    }
}
