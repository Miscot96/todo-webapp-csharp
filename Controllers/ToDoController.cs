using Microsoft.AspNetCore.Mvc;
using ToDoWebApp.Models;
using System.IO;
using System.Text.Json;

namespace ToDoWebApp.Controllers
{
    public class ToDoController : Controller
    {
        private static List<TaskItem> tasks = new List<TaskItem>();
        private static int nextId = 1;
        private static readonly string filePath = "tasks.json";

        static ToDoController()
        {
            LoadTasks();
        }
        public IActionResult Index()
        {
            return View(tasks);
        }

        [HttpPost]
        public IActionResult Add(string description)
        {
            if (!string.IsNullOrWhiteSpace(description))
            {
                tasks.Add(new TaskItem
                {
                    Id = nextId++,
                    Description = description,
                    IsComplete = false,
                    CreatedAt = DateTime.Now
                });
                SaveTasks();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Complete(int id)
        {
            var task = tasks.FirstOrDefault(task => task.Id == id);

            if (task != null)
            {
                task.IsComplete = true;
                task.CompletedAt = DateTime.Now;
                SaveTasks();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var task = tasks.FirstOrDefault(task => task.Id == id);

            if (task != null)
            {
                tasks.Remove(task);
                SaveTasks();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Edit(int id, string description)
        {
            var task = tasks.FirstOrDefault(task => task.Id == id);

            if (task != null && !task.IsComplete && !string.IsNullOrWhiteSpace(description))
            {
                task.Description = description;
                task.UpdatedAt = DateTime.Now;
                SaveTasks();
            }
            return RedirectToAction("Index");
        }
        private static void SaveTasks()
        {
            var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            System.IO.File.WriteAllText(filePath, json);
        }

        private static void LoadTasks()
        {
            if (System.IO.File.Exists(filePath))
            {
                var json = System.IO.File.ReadAllText(filePath);
                tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();

                if (tasks.Count > 0)
                {
                    nextId = tasks.Max(t => t.Id) + 1;
                }
            }
        }
    }
}