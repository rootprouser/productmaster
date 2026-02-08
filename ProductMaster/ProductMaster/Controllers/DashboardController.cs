using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using ProductMaster_Model;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace ProductMaster.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ILogger<DashboardController> _logger;
        private readonly HttpClient _httpClient;

        public DashboardController(ILogger<DashboardController> logger, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
        }
        public IActionResult ProductMaster()
        {
            return View();
        }
        [HttpPost]
        public async Task<ReturnValue> getProductList()
        {
            ReturnValue objRtnVal = new ReturnValue();
            var loginData = new { };

            var json = JsonConvert.SerializeObject(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var apiUrl = "http://localhost:5130/api/ProductMst/getProductList";

            var token = HttpContext.Session.GetString("JwtToken");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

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
        [HttpPost]
        public async Task<ReturnValue> DeleteProduct(int productId, int userId)
        {
            ReturnValue objRtnVal = new ReturnValue();
            var loginData = new
            {
                productId = productId,
                userId = userId
            };

            var json = JsonConvert.SerializeObject(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var apiUrl = "http://localhost:5130/api/ProductMst/DeleteProductMst";

            var token = HttpContext.Session.GetString("JwtToken");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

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
        [HttpPost]
        public async Task<ReturnValue> InsUpdProductMaster(int action, int productId, string productName, int groupId, bool isActive, int userId)
        {
            ReturnValue objRtnVal = new ReturnValue();
            var loginData = new
            {
                action = action,
                productId = productId,
                productName = productName,
                groupId = groupId,
                isActive = isActive,
                userId = userId
            };

            var json = JsonConvert.SerializeObject(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var apiUrl = "http://localhost:5130/api/ProductMst/InsertUpdateProductMst";

            var token = HttpContext.Session.GetString("JwtToken");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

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
    
