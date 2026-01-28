using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScheduleAPI.Data;
using ScheduleAPI.Modal;

namespace ScheduleAPI.Controllers
{
    public class CreateTaskRequest
    {
        public string title { get; set; }
        public float dateCreate { get; set; }
        public float? dateCheck { get; set; }
        public int idUser { get; set; }
    }

    [ApiController]
    [Route("[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly ILogger<TaskController> _logger;

        public TaskController(ILogger<TaskController> logger)
        {
            _logger = logger;
        }

        [HttpGet("user/{idUser}")]

        public async Task<ActionResult<IEnumerable<TaskItem>>> Get([FromServices] AppDbContext context, int idUser)
        {
            try
            {
                var tasks = await context.UsersTasks
                                   .Where(ut => ut.IdUser == idUser)
                                   .Include(ut => ut.Task)
                                   .Select(ut => ut.Task)
                                   .OrderBy(t => t.Id)
                                   .AsNoTracking()
                                   .ToListAsync();

                if (tasks == null || tasks.Count == 0)
                    return Ok(new List<TaskItem>());
                return Ok(tasks);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao buscar tarefas: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<TaskItem>> CreateTask([FromServices] AppDbContext context, [FromBody] CreateTaskRequest request)
        {
            try
            {
                if (request.dateCreate <= 0)
                    return BadRequest(new { erro = "A data de criação deve ser um valor válido maior que 0" });

                if (string.IsNullOrWhiteSpace(request.title))
                    return BadRequest(new { erro = "O título é obrigatório" });

                var userExists = await context.User.FindAsync(request.idUser);
                if (userExists == null)
                    return BadRequest(new { erro = "O usuário informado não existe" });

                var newTask = new TaskItem
                {
                    title = request.title,
                    dateCheck = request.dateCheck,
                    dateCreate = request.dateCreate
                };

                context.TaskItem.Add(newTask);
                await context.SaveChangesAsync();

                context.UsersTasks.Add(new UsersTasks { IdTask = newTask.Id, IdUser = request.idUser });
                await context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetTaskById), new { id = newTask.Id }, request);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao criar tarefa: {ex.Message}");
            }
        }

        [HttpPut("check/{id}")]
        public async Task<ActionResult<TaskItem>> CheckTask([FromServices] AppDbContext context, int id)
        {
            try
            {
                var existingTask = await context.TaskItem.FindAsync(id);
                if (existingTask == null)
                    return NotFound(new { erro = "Tarefa não encontrada" });

                existingTask.dateCheck = (float)DateTimeOffset.Now.ToUnixTimeMilliseconds();

                context.TaskItem.Update(existingTask);
                await context.SaveChangesAsync();
                return Ok(existingTask);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao marcar tarefa como concluída: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskItem>> EditTask([FromServices] AppDbContext context, int id, [FromBody] TaskItem task)
        {
            try
            {
                if (task.dateCreate <= 0)
                    return BadRequest(new { erro = "A data de criação deve ser um valor válido maior que 0" });

                if (string.IsNullOrWhiteSpace(task.title))
                    return BadRequest(new { erro = "O título é obrigatório" });

                var existingTask = await context.TaskItem.FindAsync(id);
                if (existingTask == null)
                    return NotFound(new { erro = "Tarefa não encontrada" });

                existingTask.title = task.title;
                existingTask.dateCreate = task.dateCreate;
                existingTask.dateCheck = task.dateCheck;

                context.TaskItem.Update(existingTask);
                await context.SaveChangesAsync();
                return Ok(existingTask);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao atualizar tarefa: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItem>> GetTaskById([FromServices] AppDbContext context, int id)
        {
            var task = await context.TaskItem.FindAsync(id);
            if (task == null)
                return NotFound();
            return task;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTask([FromServices] AppDbContext context, int id)
        {
            var task = await context.TaskItem.FindAsync(id);
            if (task == null)
                return NotFound();

            context.TaskItem.Remove(task);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}