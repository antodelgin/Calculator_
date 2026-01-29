//using Microsoft.AspNetCore.Mvc;
//using System.Runtime.CompilerServices;


//namespace Demo.Controllers
//{

//    [ApiController]
//    [Route("[controller]")]
//    public class Login : ControllerBase
//    {

//        [HttpGet]
//        public ActionResult<bool> LoginValidate(string username, string password)
//        {

//            bool isValid = username == "anto" && password == "anto04";
//            return Ok(isValid);

//        }
//    }
//}

using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Demo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class Login : ControllerBase
    {

        private readonly HttpClient _httpClient;

        public Login (IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }



        [HttpPost]
        //public IActionResult LoginValidate(string username, string password)

        public async Task<IActionResult> LoginVa([FromBody] LoginRequest request)
        {
            //bool isValid = username == "anto" && password == "anto04";
            //return Ok(isValid);


            var response = await _httpClient.PostAsJsonAsync("https://dummyjson.com/users", new
            {
                email = request.Email,
                password = request.Password
            });

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<object>(content);
                return Ok(data);
            }

            return Unauthorized(new { message = "Invalid credentials" });
        }

    }
    }
}
