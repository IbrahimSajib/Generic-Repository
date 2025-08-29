using GenericRepository.Models;
using GenericRepository.Repository;
using Microsoft.AspNetCore.Mvc;

namespace GenericRepository.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController(IGenericRepository<Customer> repo) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await repo.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var customer = await repo.GetByIdAsync(id);
            return customer == null ? NotFound() : Ok(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CustomerCreateDTO data)
        {
            var customer = new Customer
            {
                Name = data.Name,
                Mobile = data.Mobile
            };
            bool IsSuccess = await repo.AddAsync(customer);
            return IsSuccess ? CreatedAtAction(nameof(Get), new { id = customer.Id }, customer) : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Customer customer)
        {
            if (id != customer.Id) return BadRequest();
            var existing = await repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            existing.Name = customer.Name;
            existing.Mobile = customer.Mobile;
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
