using Klimovich.API.Data;
using Klimovich.Domain.Entities;
using Klimovich.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Klimovich.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseData<IEnumerable<Category>>>> GetCategories()
        {
            var response = new ResponseData<IEnumerable<Category>>
            {
                Data = await _context.Categories.ToListAsync()
            };
            return response;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseData<Category>>> GetCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return new ResponseData<Category> { Success = false, ErrorMessage = "Not found" };

            return new ResponseData<Category> { Data = category };
        }
    }
}