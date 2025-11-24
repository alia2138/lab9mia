using Microsoft.AspNetCore.Mvc;
using FoodDeliveryAPI.Models;
using FoodDeliveryAPI.Data;

namespace FoodDeliveryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<User>> Get() => Ok(InMemoryData.Users);

        [HttpGet("{id}")]
        public ActionResult<User> Get(int id)
        {
            var user = InMemoryData.Users.FirstOrDefault(u => u.Id == id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public ActionResult<User> Post([FromBody] User user)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            user.Id = InMemoryData.Users.Any() ? InMemoryData.Users.Max(u => u.Id) + 1 : 1;
            InMemoryData.Users.Add(user);
            return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] User updated)
        {
            var user = InMemoryData.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            user.Name = updated.Name;
            user.Email = updated.Email;
            user.Phone = updated.Phone;
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var user = InMemoryData.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            InMemoryData.Users.Remove(user);
            return Ok();
        }
    }
}
