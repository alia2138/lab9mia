using Microsoft.AspNetCore.Mvc;
using FoodDeliveryAPI.Models;
using FoodDeliveryAPI.Data;

namespace FoodDeliveryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RestaurantController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Restaurant>> Get() => Ok(InMemoryData.Restaurants);

        [HttpGet("{id}")]
        public ActionResult<Restaurant> Get(int id)
        {
            var restaurant = InMemoryData.Restaurants.FirstOrDefault(r => r.Id == id);
            return restaurant == null ? NotFound() : Ok(restaurant);
        }

        [HttpPost]
        public ActionResult<Restaurant> Post([FromBody] Restaurant restaurant)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            restaurant.Id = InMemoryData.Restaurants.Any() ? InMemoryData.Restaurants.Max(r => r.Id) + 1 : 1;
            InMemoryData.Restaurants.Add(restaurant);
            return CreatedAtAction(nameof(Get), new { id = restaurant.Id }, restaurant);
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Restaurant updated)
        {
            var restaurant = InMemoryData.Restaurants.FirstOrDefault(r => r.Id == id);
            if (restaurant == null) return NotFound();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            restaurant.Name = updated.Name;
            restaurant.Address = updated.Address;
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var restaurant = InMemoryData.Restaurants.FirstOrDefault(r => r.Id == id);
            if (restaurant == null) return NotFound();
            InMemoryData.Restaurants.Remove(restaurant);
            return Ok();
        }
    }
}