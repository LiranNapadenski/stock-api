using System;
using api.Dtos.Commemt;
using api.Models;

namespace api.Mappers
{

    static class CommemtMapper
    {

        public static SendCommentDto FromCommentToSendComment(this Comment comment)
        {
            return new SendCommentDto
            {
                Id = comment.Id,
                Title = comment.Title,
                Content = comment.Content,
                CeatedOn = comment.CeatedOn,
                StockId = comment.StockId,
                createdBy = comment.AppUser.UserName
            };
        }

        public static Comment FromCreateCommentToComment(this CreateCommentDto commentDto, int stockId)
        {
            return new Comment
            {
                Title = commentDto.Title,
                Content = commentDto.Content,
                StockId = stockId
            };
        }


    }

}