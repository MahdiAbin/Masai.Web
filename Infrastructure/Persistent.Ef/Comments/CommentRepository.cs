using Dapper;
using Infrastructure.Persistent.Dapper;
using Infrastructure.Shared;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.CommentAgg;
using Shop.Domain.UserAgg;
using Shop.omain.CommentAgg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistent.Ef.Comments
{
    public class CommentRepository : BaseRepository<Comment>, ICommentRepository
    {
        private readonly AppDBContext _context;
        public CommentRepository(AppDBContext context, DapperContext dapperContext) : base(context)
        {
            _context = context;
        }

        public async Task<List<CommentResult>> GetByUserId(int userId)
        {
            return _context.Comments.Where(x => x.UserId == userId)
                  .Select(c => new CommentResult()
                  {
                      UserId = c.UserId,
                      Id = c.Id,
                      LastUpdate = c.LastUpdate,
                      ProductId = c.ProductId,
                      Status = c.Status,
                      Text = c.Text
                  }).ToList();
        }
    }
}
