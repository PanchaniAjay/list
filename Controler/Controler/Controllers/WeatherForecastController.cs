using Controler.Model;
using Microsoft.AspNetCore.Mvc;

namespace Controler.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
                "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
            };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }








        [HttpPost]
        [Route("SeticPost")]
        public IActionResult Create(UserCreateRequest request)
        {
            var user = new User
            {
                Id = StaticUserStore.NextId++, // auto-generate
                Name = request.Name,
                Age = request.Age,
                Email = request.Email,
                MobileNumber = request.MobileNumber
            };

            StaticUserStore.Users.Add(user);

            return Ok(new { message = "User created", data = user });
        }


      

        [HttpGet]
        [Route("SeticGet")]
        public IActionResult GetAll()
        {
            return Ok(StaticUserStore.Users);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, User updatedUser)
        {
            var existing = StaticUserStore.Users.FirstOrDefault(u => u.Id == id);
            if (existing == null)
                return NotFound("User not found");

            existing.Name = updatedUser.Name;
            existing.Age = updatedUser.Age;
            existing.Email = updatedUser.Email;
            existing.MobileNumber = updatedUser.MobileNumber;

            return Ok(new { message = "User updated", data = existing });
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = StaticUserStore.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found");

            StaticUserStore.Users.Remove(user);
            return Ok(new { message = "User deleted", id });
        }





    }
}
