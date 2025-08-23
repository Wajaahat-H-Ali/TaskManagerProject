using Microsoft.AspNetCore.Mvc;
using TaskManagerProject.Models;
using TaskManagerProject.Data;




namespace TaskmanagerProject.Controllers
{

    public class TasksController : Controller
    {

        private readonly AppDbContext _context;


        public TasksController(AppDbContext context)

        {
            _context = context;
        }


        public IActionResult Index()
        {
            var tasks = _context.Tasks.ToList();
            return View(tasks);
        }



    }







}
