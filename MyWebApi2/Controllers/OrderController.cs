using Microsoft.AspNetCore.Mvc;
using FoodDeliveryAPI.Models;
using FoodDeliveryAPI.Data;

namespace FoodDeliveryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Order>> Get() => Ok(InMemoryData.Orders);

        [HttpGet("{id}")]
        public ActionResult<Order> Get(int id)
        {
            var order = InMemoryData.Orders.FirstOrDefault(o => o.Id == id);
            return order == null ? NotFound() : Ok(order);
        }

        [HttpPost]
        public ActionResult<Order> Post([FromBody] Order order)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            order.Id = InMemoryData.Orders.Any() ? InMemoryData.Orders.Max(o => o.Id) + 1 : 1;
            InMemoryData.Orders.Add(order);
            return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Order updated)
        {
            var order = InMemoryData.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            order.UserId = updated.UserId;
            order.RestaurantId = updated.RestaurantId;
            order.Items = updated.Items;
            order.Status = updated.Status;
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var order = InMemoryData.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();
            InMemoryData.Orders.Remove(order);
            return Ok();
        }
    }
}
