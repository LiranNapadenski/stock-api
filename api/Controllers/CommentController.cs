using System;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Commemt;
using api.Dtos.Stock;
using api.Extenstions;
using api.Interface;
using api.Mappers;
using api.Models;
using api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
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
        private readonly UserManager<AppUser> _userManager;

        public CommentCotroler(IcommentRepository CommentRepo, IStockRepository StockRepo, UserManager<AppUser> userManager)
        {
            _CommentRepo = CommentRepo;
            _StockRepo = StockRepo;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var comments = await _CommentRepo.GetAllAsync();

            return Ok(comments.Select(x => x.FromCommentToSendComment()));
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int Id)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var comm = await _CommentRepo.GetByIdAsync(Id);

            if (comm == null)
            {
                return NotFound();
            }

            return Ok(comm.FromCommentToSendComment());
        }

        [HttpPost("{stockId:int}")]
        [Authorize]
        public async Task<IActionResult> Create([FromRoute] int stockId, CreateCommentDto createCommentDto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _StockRepo.CheckExistsById(stockId))
            {
                return BadRequest($"A stock with {stockId} does not exists");
            }
            var username =  User.GetUsername();

            var appUser = await _userManager.FindByNameAsync(username);

            if (appUser == null)
            {
                return StatusCode(500, "Could find user");
            }
            var comment = createCommentDto.FromCreateCommentToComment(stockId);

            comment.AppUserId = appUser.Id;

            comment = await _CommentRepo.CreateAsync(comment);

            return CreatedAtAction(nameof(GetById), new { id = comment.Id }, comment.FromCommentToSendComment());

        }

        [HttpPut("{CommentId:int}")]
        [Authorize]
        public async Task<IActionResult> Update([FromRoute] int CommentId, [FromBody] UpdateCommentDto UpdateDto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userName = User.GetUsername();

            var appUser = await _userManager.FindByNameAsync(userName);

            if (appUser == null)
            {
                return StatusCode(500, "Coulnd not find user");
            }

            var commentCheck = await _CommentRepo.GetByIdAsync(CommentId);

            if (commentCheck == null)
            {
                return NotFound();
            }

            if (!(commentCheck.AppUserId == appUser.Id))
            {
                return Unauthorized();
            }

            var CommentModel = await _CommentRepo.UpdateAsync(CommentId, UpdateDto);

            if (CommentModel == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var commentModel = await _CommentRepo.DeleteAsync(id);

            if (commentModel == null)
            {
                return NotFound($"soory but there is no comment with {id} id");
            }

            return Ok(commentModel.FromCommentToSendComment());
        }


    }
}