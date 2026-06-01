using Microsoft.AspNetCore.Mvc;

namespace MockChaosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillsController : ControllerBase
    {
        ///http://10.2.2.66/validatorapi/api/Bills/ValidateBill


        [HttpPost("ValidateBill")]
        public async Task<IActionResult> ValidateBill()
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();



            var response = new
            {
                Message = string.Empty,
                IsValid = true,
            };

            var errorResp = new
            {
                Status = 0,
                InnerMessage = "",
                ErrorMsg = "",
                IsValid = false
            };

            return Ok(response);

        }


        [HttpGet("ValidateBill")]
        public async Task<IActionResult> GetValidateBill()
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();



            var response = new
            {
                Description = "success"
            };

            var errorResp = new
            {
                Status = 0,
                InnerMessage = "",
                ErrorMsg = "",
                IsValid = false
            };

            return Ok(response);

        }



    }
}
