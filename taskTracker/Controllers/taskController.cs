using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using taskTracker.Data;
using taskTracker.Models;

namespace taskTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class taskController : ControllerBase
    {
        private readonly AppDbContext _context;

        public taskController(AppDbContext context)
        {
            _context = context;
        }

        // https://localhost:7285/api/task/createtask

        //  List all tasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<dataModel>>> getAllTasks()
        {
            return await _context.TaskTracker.ToListAsync();
        }

        //  Add, Update, and Delete tasks
        [HttpPost("createtask")]
        public async Task<IActionResult> createTask(dataModel data)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.TaskTracker.Add(data);
            await _context.SaveChangesAsync();

            return Ok(data);
        }

        //  Mark a task as in progress or done
        [HttpPut("{id}")]
        public async Task<IActionResult> updateTask(int id)
        {
            var task = await _context.TaskTracker
                .Where(taskTracker => taskTracker.Id == id)
                .FirstOrDefaultAsync();

            if (task == null)
                return BadRequest(ModelState);

            await _context.SaveChangesAsync();

            return Ok();
        }

        //  List all tasks that are done
        [HttpGet("done")]
        public async Task<IActionResult> GetTasksByStatus()
        {
            var tasks = await _context.TaskTracker
                .Where(t => t.Status == taskStatusEnum.Done)
                .ToListAsync();

            return Ok(tasks);
        }

        //  List all tasks that are not done
        [HttpGet("notdone")]
        public async Task<IActionResult> GetTasksBynotdone()
        {
            var tasks = await _context.TaskTracker
                .Where(t => t.Status == taskStatusEnum.Notstarted || 
                t.Status == taskStatusEnum.Pending)
                .ToListAsync();

            return Ok(tasks);
        }

        //  List all tasks that are in progress
        [HttpGet("inprogress")]
        public async Task<IActionResult> GetTasksiInProgress()
        {
            var tasks = await _context.TaskTracker
                .Where(t => t.Status == taskStatusEnum.InProgress)
                .ToListAsync();

            return Ok(tasks);
        }
    }
}
