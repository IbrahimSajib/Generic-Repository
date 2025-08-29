using GenericRepository.Models;
using GenericRepository.Repository;
using Microsoft.AspNetCore.Mvc;

namespace GenericRepository.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController(IGenericRepository<Supplier> repo) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await repo.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var supplier = await repo.GetByIdAsync(id);
            return supplier == null ? NotFound() : Ok(supplier);
        }

        [HttpPost]
        public async Task<IActionResult> Post(SupplierCreateDTO data)
        {
            var supplier = new Supplier
            {
                Name = data.Name,
                Mobile = data.Mobile
            };
            bool IsSuccess = await repo.AddAsync(supplier);
            return IsSuccess ? CreatedAtAction(nameof(Get), new { id = supplier.Id }, supplier) : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Supplier supplier)
        {
            if (id != supplier.Id) return BadRequest();
            var existing = await repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            existing.Name = supplier.Name;
            existing.Mobile = supplier.Mobile;
            bool IsSuccess = await repo.UpdateAsync(existing);
            return IsSuccess ? NoContent() : BadRequest();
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
