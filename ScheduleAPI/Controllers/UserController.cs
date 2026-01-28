using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScheduleAPI.Data;
using ScheduleAPI.Modal;

namespace ScheduleAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ILogger<WeatherForecastController> _logger;

        public UserController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpPost(Name = "User")]
        public async Task<ActionResult<User>> CreateTask([FromServices] AppDbContext context, [FromBody] User user)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(user.email))
                    return BadRequest(new { erro = "O Email é obrigatório" });

                var existingUser = await context.User.Where(i => i.email == user.email).FirstOrDefaultAsync();
                if (existingUser != null)
                    return existingUser;

                if (string.IsNullOrWhiteSpace(user.name))
                    return BadRequest(new { erro = "O Nome é obrigatório" });

                context.User.Add(user);
                await context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetTaskById), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao criar tarefa: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetTaskById([FromServices] AppDbContext context, int id)
        {
            var user = await context.User.FindAsync(id);
            if (user == null)
                return NotFound();

            return user;
        }
    }
}
