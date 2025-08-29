using GenericRepository.Models;
using GenericRepository.Repository;
using Microsoft.AspNetCore.Mvc;

namespace GenericRepository.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController(IGenericRepository<Item> repo) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await repo.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await repo.GetByIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Post(ItemCreateDTO data)
        {
                var item = new Item
                {
                    Name = data.Name,
                    Price = data.Price
                };
                bool IsSuccess = await repo.AddAsync(item);
                return IsSuccess ? CreatedAtAction(nameof(Get), new { id = item.Id }, item) : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Item item)
        {
            if (id != item.Id) return BadRequest();
            var existing = await repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            existing.Name = item.Name;
            existing.Price = item.Price;
            bool IsSuccess = await repo.UpdateAsync(existing);
            return IsSuccess? NoContent() : BadRequest();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            bool IsSuccess = await repo.DeleteAsync(existing);
            return IsSuccess ? NoContent() : BadRequest();
        }

    }
}
