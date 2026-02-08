using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class ToDoController : Controller
    {
        static List<ToDo> todos = new List<ToDo>()
        {
           new ToDo { Id = 1, TenCongViec = "Đi chợ", HoanThanh = true },
           new ToDo { Id = 2, TenCongViec = "Chơi thể thao", HoanThanh = false },
           new ToDo { Id = 3, TenCongViec = "Chơi game", HoanThanh = false },
           new ToDo { Id = 4, TenCongViec = "Học bài", HoanThanh = true }
        };
        public IActionResult todo()
        {
            return View(todos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ToDo todo)
        {
            todo.Id = todos.Max(t => t.Id) + 1;
            todos.Add(todo);
            return RedirectToAction("todo");
        }

        public IActionResult Edit(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            return View(todo);
        }

        [HttpPost]
        public IActionResult Edit(ToDo todo)
        {
            var old = todos.FirstOrDefault(t => t.Id == todo.Id);
            old.TenCongViec = todo.TenCongViec;
            old.HoanThanh = todo.HoanThanh;
            return RedirectToAction("todo");
        }

        public IActionResult Details(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            return View(todo);
        }

        public IActionResult Delete(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            return View(todo);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            if (todo != null)
            {
                todos.Remove(todo);
            }
            return RedirectToAction("todo");
        }







    }
}
