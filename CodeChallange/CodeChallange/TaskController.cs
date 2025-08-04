using Microsoft.AspNetCore.Mvc;

namespace CodeChallange.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private static readonly List<My_Task> AllTask = new List<My_Task>
        {
            new My_Task { Id = 1, Name = "Task One", Description = "Description Task One"},
            new My_Task { Id = 2, Name = "Task Two", Description = "Description Task Two"},
            new My_Task { Id = 3, Name = "Task Three", Description = "Description Task Three"},
        };

        private readonly ILogger<TaskController> _logger;

        public TaskController(ILogger<TaskController> logger)
        {
            _logger = logger;
        }

        // GET: api/task
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(AllTask);
        }

        // POST: api/task/create
        [HttpPost("create")]
        public IActionResult CreateTask([FromBody] My_Task newTask)
        {
            AllTask.Add(newTask);
            return Ok(AllTask);
        }
    }

    public class My_Task
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
