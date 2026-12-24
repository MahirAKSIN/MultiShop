using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Comment.Context;
using MultiShop.Comment.Entities;

namespace MultiShop.Comment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class CommentController : ControllerBase
    {
        private readonly CommentContext _commentContext;

        public CommentController(CommentContext commentContext)
        {
            _commentContext = commentContext;
        }

        [HttpGet]
        public IActionResult Commentlist()
        {
            var values = _commentContext.UserComments.ToList();
            return Ok(values);
        }
        [HttpGet("{id}")]
        public IActionResult Commentlist(int id)
        {
            var values = _commentContext.UserComments.Find(id);
            return Ok(values);
        }
        [HttpGet("CommentlistByProductId")]
        public IActionResult CommentlistByProductId(string id)
        {
            var values = _commentContext.UserComments.Where(_id => _id.ProductId == id).ToList();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateCommnet(UserComment userComment)
        {
            _commentContext.Add(userComment);
            _commentContext.SaveChanges();
            return Ok("Comment Added");
        }
        [HttpPut]
        public IActionResult UpdateCommnet(UserComment userComment)
        {
            _commentContext.Update(userComment);
            _commentContext.SaveChanges();

            return Ok("Comment Updated");
        }


        [HttpDelete]
        public IActionResult DeleteCommnet(int id)
        {
            var values = _commentContext.UserComments.Find(id);
            if (values == null)
            {
                return NotFound();
            }

            _commentContext.Remove(values);
            _commentContext.SaveChanges();
            return Ok("Comment Deleted");
        }
    }
}
