using Microsoft.AspNetCore.Mvc;
using MockChaosAPI.Entities;

namespace MockChaosAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public async Task<IActionResult> GetAsync()
        {


            Random rnd = new Random();
            var milliSeconds = rnd.Next(100, 9001);
            await Task.Delay(milliSeconds);


            var result = rnd.Next(0, 2);

            if (result == 0)
            {
                return BadRequest();
            }

            return Ok();

        }


        //[Route("api/fetchAccountDetailsV2")]
        [HttpPost("fetchAccountDetailsV2")]
        [ProducesResponseType(typeof(ConvergeICTGetAccountDetailsResponseModel), 200)]
        public async Task<IActionResult> fetchAccountDetailsV2()
        {


            var response = new ConvergeICTGetAccountDetailsResponseModel
            {
                statusCode = "200",
                statusDesc = "Success",
                accountDetails = new AccountDetails
                {
                    buid = "BUID-99210",
                    accountid = "1234567890",
                    accountname = "MALVIN TEST ACCOUNT",
                    accountstatus = "Active",
                    customerid = "CUST-887766",
                    accounttype = "Residential",
                    opid = "OP-1002",
                    id = "ID-5544",
                    partyId = "PARTY-7788",
                    createdon = DateTime.Now.AddYears(-1),
                    packageName = "FiberX 1500",
                    subscriberstatus = "In-Service",
                    customercategory = "Standard",
                    contact = new List<Contact>
                {
                    new Contact
                    {
                        firstname = "Malvin",
                        lastname = "Test",
                        contactName = "Malvin Test",
                        mobilenumber = "09171234567",
                        email = "malvin.test@example.com",
                        stringifiedAddress = "123 Fiber St, Metro Manila, Philippines",
                        address1 = "123 Fiber St",
                        address2 = "Brgy. 123",
                        city = "Las Piñas",
                        state = "Metro Manila",
                        zipcode = "1740",
                        contactid = "CONT-001",
                        contacttype = "Primary",
                        contactdiscriminator = "Personal",
                        partytype = "Individual",
                        partyId = "P-9900"
                    }
                }
                },
                outageDetails = new OutageDetails
                {
                    outageStatus = "No known outage in your area"
                }
            };
            return Ok(response);

        }
    }
}
