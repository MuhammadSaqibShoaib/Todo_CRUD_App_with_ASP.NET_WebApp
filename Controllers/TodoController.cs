using CRUDAppUsingASPWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace CRUDAppUsingASPWebAPI.Controllers
{
    public class TodoController : Controller
    {
        private string url = "https://localhost:7046/api/todo/";
        private HttpClient httpClient = new HttpClient();

        [HttpGet]
        public IActionResult Index()
        {
            List<TodoModel> todos = new List<TodoModel>();
            HttpResponseMessage response = httpClient.GetAsync(url).Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<List<TodoModel>>(result);
                if(data != null)
                {
                    todos = data;
                }
            }            
            return View(todos);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(TodoModel todo)
        {
            string jsonTodo = JsonConvert.SerializeObject(todo);
            StringContent stringContent = new StringContent(jsonTodo, Encoding.UTF8, "application/json");
            HttpResponseMessage response = httpClient.PostAsync(url, stringContent).Result;
            if(response.IsSuccessStatusCode)
            {
                TempData["todo_created"] = "Todo Created!";
                return RedirectToAction("Index", TempData);
            }
            return View();
        }

        private TodoModel GetTodo(int id)
        {
            TodoModel todo = null;
            HttpResponseMessage response = httpClient.GetAsync(url + id).Result;
            if (response.IsSuccessStatusCode)
            {
                var resultString = response.Content.ReadAsStringAsync().Result;
                TodoModel data = JsonConvert.DeserializeObject<TodoModel>(resultString);
                if(data != null)
                {
                    todo = data;
                }
            }
            return todo;
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            TodoModel todo = GetTodo(id);
            if(todo != null)
            {
                return View(todo);
            }
            return View();
        }

        [HttpPost]
        public IActionResult Edit(TodoModel todo)
        {
            string dataJson = JsonConvert.SerializeObject(todo);
            StringContent content = new StringContent(dataJson, Encoding.UTF8, "application/json");
            HttpResponseMessage resopsne = httpClient.PutAsync(url + todo.id, content).Result;
            if (resopsne.IsSuccessStatusCode)
            {
                TempData["todo_updated"] = "Todo Updated...";
                return RedirectToAction("Index", TempData);
            }
            return View();
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            TodoModel todo = GetTodo(id);
            if(todo != null)
            {
                return View(todo);
            }
            return View();
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            TodoModel todo = GetTodo(id);
            if (todo != null)
                return View(todo);
            return View();
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult ConfirmDelete(int id)
        {
            HttpResponseMessage response = httpClient.DeleteAsync(url + id).Result;
            if (response.IsSuccessStatusCode)
            {
                TempData["todo_deleted"] = "Todo Deleted..";
                return RedirectToAction("Index", TempData);
            }
            return View();
        }
    }
}
