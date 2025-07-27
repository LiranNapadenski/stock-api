using System;
using api.Dtos.Commemt;
using api.Dtos.Stock;
using api.Models;

namespace api.Interface
{
    public interface IcommentRepository
    {
        public Task<List<Comment>> GetAllAsync();
        public Task<Comment?> GetByIdAsync(int id);

        public Task<Comment> CreateAsync(Comment comment);

        public Task<Comment?> UpdateAsync(int id, UpdateCommentDto commentDto);

        public Task<Comment?> DeleteAsync(int id);
    }
}