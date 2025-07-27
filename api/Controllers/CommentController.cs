using System;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Commemt;
using api.Dtos.Stock;
using api.Interface;
using api.Mappers;
using api.Models;
using api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace api.Controllers
{
    [Route("api/comment")]
    [ApiController]
    public class CommentCotroler : ControllerBase
    {
        private readonly IcommentRepository _CommentRepo;
        private readonly IStockRepository _StockRepo;

        public CommentCotroler(IcommentRepository CommentRepo, IStockRepository StockRepo)
        {
            _CommentRepo = CommentRepo;
            _StockRepo = StockRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var comments = await _CommentRepo.GetAllAsync();

            return Ok(comments.Select(x => x.FromCommentToSendComment()));
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int Id)
        {
            var comm = await _CommentRepo.GetByIdAsync(Id);

            if (comm == null)
            {
                return NotFound();
            }

            return Ok(comm.FromCommentToSendComment());
        }

        [HttpPost("{stockId}")]
        public async Task<IActionResult> Create([FromRoute] int stockId, CreateCommentDto createCommentDto)
        {
            if (!await _StockRepo.CheckExistsById(stockId))
            {
                return BadRequest($"A stock with {stockId} does not exists");
            }

            var comment = createCommentDto.FromCreateCommentToComment(stockId);

            comment = await _CommentRepo.CreateAsync(comment);

            return CreatedAtAction(nameof(GetById), new { id = comment.Id }, comment.FromCommentToSendComment());

        }

        [HttpPut("{CommentId}")]
        public async Task<IActionResult> Update([FromRoute] int CommentId, [FromBody] UpdateCommentDto UpdateDto)
        {
            var CommentModel = await _CommentRepo.UpdateAsync(CommentId, UpdateDto);

            if (CommentModel == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var commentModel = await _CommentRepo.DeleteAsync(id);

            if (commentModel == null)
            {
                return NotFound($"soory but there is no comment with {id} id");
            }

            return Ok(commentModel.FromCommentToSendComment());
        }


    }
}