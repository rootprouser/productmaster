using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProductMaster_Model;
using System.Net.Http;
using System.Text;
using System.Text.Json; // For System.Text.Json

public class WebApiClient
{
    private readonly HttpClient _httpClient;

    public WebApiClient(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
    }

    public async Task<ReturnValue> Login(string emailId, string password)
    {
        ReturnValue objRtnVal = new ReturnValue();
        var loginData = new
        {
            EmailId = emailId,
            Password = password
        };

        var json = JsonConvert.SerializeObject(loginData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var apiUrl = "http://localhost:5130/api/Login/VerifyLogin";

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