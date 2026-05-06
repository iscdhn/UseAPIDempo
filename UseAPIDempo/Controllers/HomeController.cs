using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;
using UseAPIDempo.Models;
using static System.Net.WebRequestMethods;

namespace UseAPIDempo.Controllers
{
    public class HomeController : Controller
    {
        string url = "https://localhost:44310/api/Student/";
        HttpClient client = new HttpClient();

       

        public IActionResult Index()
        {
            List<Student> students = new List<Student>();
            var result=client.GetAsync(url).Result;
            if (result.IsSuccessStatusCode)
            {
                var data=result.Content.ReadAsStringAsync().Result;
                students=JsonConvert.DeserializeObject<List<Student>>(data);
                return View(students);
            }
            return NotFound();
            
        }
      
        public IActionResult Details(int? id)
        {
            if(id!=null)
            {
                Student student = new Student();
                var result = client.GetAsync(url+id).Result;
                if(result.IsSuccessStatusCode)
                {
                    var st=result.Content.ReadAsStringAsync().Result;
                    student=JsonConvert.DeserializeObject<Student>(st);
                    return View(student);
                }
                
            }
            return RedirectToAction("Index");
        }
        public IActionResult Create()
        {
            
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (student != null)
            {
                var data = JsonConvert.SerializeObject(student);
                StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
                var result = client.PostAsync(url, content).Result;
                if (result.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
            }
            return View(student);
        }
     
        public IActionResult Delete(int? id)
        {
            if(id!=null)
            {
                Student student = new Student();
                var result = client.GetAsync(url + id).Result;
                if (result.IsSuccessStatusCode)
                {
                    var st = result.Content.ReadAsStringAsync().Result;
                    student = JsonConvert.DeserializeObject<Student>(st);
                    return View(student);
                }
            }
            return RedirectToAction("Index");
        }
        [HttpPost,ActionName("Delete")]
        public IActionResult DeleteConfirm(int? id)
        {
            if(id!=null)
            {
                var response = client.DeleteAsync(url + id).Result;
                if(response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
            }
            return NotFound();
        }
        public IActionResult Edit(int? id)
        {
            if (id != null)
            {
                Student student = new Student();
                var result = client.GetAsync(url + id).Result;
                if (result.IsSuccessStatusCode)
                {
                    var st = result.Content.ReadAsStringAsync().Result;
                    student = JsonConvert.DeserializeObject<Student>(st);
                    return View(student);
                }

            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if(student!=null)
            {
                var data = JsonConvert.SerializeObject(student);
                StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
                var result = client.PutAsync(url+student.roll, content).Result;
                if (result.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
            }
            return View(student);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
