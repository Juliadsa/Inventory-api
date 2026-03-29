using Microsoft.AspNetCore.Mvc;
using UserDataApi.Data;
using UserDataApi.Models;

namespace UserDataApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            return Ok(FakeProductRepository.Users);
        }

        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {
            var user = FakeProductRepository.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(user);
        }

        [HttpPost]
        public ActionResult<Product> Create(Product newUser)
        {
            int newId = FakeProductRepository.Users.Any()
                ? FakeProductRepository.Users.Max(u => u.Id) + 1
                : 1;

            newUser.Id = newId;
            FakeProductRepository.Users.Add(newUser);

            return CreatedAtAction(nameof(GetById), new { id = newUser.Id }, newUser);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Product updatedUser)
        {
            var existingUser = FakeProductRepository.Users.FirstOrDefault(u => u.Id == id);

            if (existingUser == null)
                return NotFound(new { message = "User not found" });

            existingUser.Name = updatedUser.Name;
            existingUser.Email = updatedUser.Email;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = FakeProductRepository.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound(new { message = "User not found" });

            FakeProductRepository.Users.Remove(user);

            return NoContent();
        }
    }
}