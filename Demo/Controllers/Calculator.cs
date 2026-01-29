using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace Demo.Controllers
{

    //delegate int MathOperations();

    [ApiController]
    [Route("[controller]")]
    public class Calculator : ControllerBase
    {

        private List<string> history = new List<string>();
        [HttpGet("add")]
        public ActionResult<decimal> Calculate(decimal a, string op, decimal b)
        {
            //string[] history = new string[];


            decimal result;
            switch (op)
            {
                case "+":
                    result = a + b;
                    break;
                case "-":
                    result = a - b;
                    break;
                case "*":
                    result = a * b;
                    break;
                case "/":
                    //result = a / b;
                    //break;
                    if (b == 0) return BadRequest("Division by zero");
                    result = a / b;
                    break;
                default:
                    return BadRequest("Invalid operator"); ;

            }
            history.Add($"{a}{op}{b}");
            return result;

            //static decimal Add(decimal a, decimal b) => {  return a + b; };
            //static decimal Subtract(decimal a, decimal b) => { return a - b};
            //static decimal Multiply(decimal a, decimal b) => a * b;
        }

        [HttpGet("history")]
        public ActionResult<List<String>> HistoryList(int a, string op, int b)
        {
            return history;
        }


        //[HttpGet("add")]
        //public ActionResult<int> Add(int a, string op, int b)
        //{
        //    return op switch
        //    {
        //        "+" => a + b,
        //        "-" => a - b,
        //        "*" => a * b,
        //        "/" => b == 0
        //                ? BadRequest("Division by zero")
        //                : a / b,
        //        _ => BadRequest("Invalid operator")
        //    };
        //}

    }
}
