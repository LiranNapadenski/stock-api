using System;
using api.Data;
using api.Dtos.Commemt;
using api.Dtos.Stock;
using api.Interface;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories
{

    public class CommentRespository : IcommentRepository
    {

        private readonly ApplicationDBContext _contex;

        public CommentRespository(ApplicationDBContext contex)
        {
            _contex = contex;
        }

        public async Task<List<Comment>> GetAllAsync()
        {
            return await _contex.comments.Include(x => x.AppUser).ToListAsync();
        }

        public async Task<Comment?> GetByIdAsync(int Id)
        {
            return await _contex.comments.Include(x => x.AppUser).FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<Comment> CreateAsync(Comment comment)
        {
            await _contex.comments.AddAsync(comment);
            await _contex.SaveChangesAsync();
            return comment;
        }

        public async Task<Comment?> UpdateAsync(int id, UpdateCommentDto UpdateDto)
        {
            var CommentModel = await _contex.comments.FirstOrDefaultAsync(x => x.Id == id);

            if (CommentModel == null)
            {
                return null;
            }

            CommentModel.Title = UpdateDto.Title;
            CommentModel.Content = UpdateDto.Content;

            await _contex.SaveChangesAsync();

            return CommentModel;
        }

        public async Task<Comment?> DeleteAsync(int id)
        {
            var commentModel = await _contex.comments.FirstOrDefaultAsync(x => x.Id == id);

            if (commentModel == null)
            {
                return null;
            }

            _contex.comments.Remove(commentModel);
            await _contex.SaveChangesAsync();

            return commentModel;
        }


    }

}