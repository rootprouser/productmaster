using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProductMaster.Models;
using ProductMaster_Model;
using System.Diagnostics;
using System.Net.Http;
using System.Text;

namespace ProductMaster.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;

        public HomeController(ILogger<HomeController> logger, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
        }

        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Registration()
        {
            return View();
        }
        [HttpPost]
        public async Task<ReturnValue> VerifyLogin(string emailId, string password)
        {
            ReturnValue objRtnVal = new ReturnValue();
            var loginData = new
            {
                emailId = emailId,
                password = password
            };

            var json = JsonConvert.SerializeObject(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var apiUrl = "http://localhost:5130/api/Login/VerifyLogin";

            var response = await _httpClient.PostAsync(apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                objRtnVal = JsonConvert.DeserializeObject<ReturnValue>(result);

                HttpContext.Session.SetString("JwtToken", objRtnVal.message);

            }
            else
            {
                objRtnVal.isSuccess = false;
                objRtnVal.message = response.RequestMessage.ToString();
            }
            return objRtnVal;
        }
        [HttpPost]
        public async Task<ReturnValue> UserRegistration(string fullname, string emailId, string password)
        {
            ReturnValue objRtnVal = new ReturnValue();
            var loginData = new
            {
                fullname = fullname,
                emailId = emailId,
                password = password
            };
            var json = JsonConvert.SerializeObject(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var apiUrl = "http://localhost:5130/api/Login/UserRegistration";
            var response = await _httpClient.PostAsync(apiUrl, content);
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                objRtnVal = JsonConvert.DeserializeObject<ReturnValue>(result);
            }
            else
            {
                objRtnVal.isSuccess = false;
                objRtnVal.message = response.RequestMessage.ToString();
            }
            return objRtnVal;
        }
    }
}
