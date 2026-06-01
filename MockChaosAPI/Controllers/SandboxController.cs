using Microsoft.AspNetCore.Mvc;
using MockChaosAPI.Entities;
using System.Text;

namespace MockChaosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SandboxController : ControllerBase
    {

        /// <summary>
        /// Mimics the DragonPay SOAP endpoint for CommitPaymentWithReference.
        /// Accepts text/xml (SOAP envelope) in the request body and returns
        /// a SOAP envelope containing a JSON-style CommitPaymentWithReferenceResult.
        ///
        /// Matching the client call in Transact():
        ///   POST {UrlEndPoint}
        ///   Content-Type: text/xml
        ///   Body: SOAP Envelope with CommitPaymentWithReference elements
        /// </summary>
        [HttpPost]
        [Consumes("text/xml", "application/xml")]
        public async Task<IActionResult> CommitPaymentWithReference()
        {
            string body;
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                body = await reader.ReadToEndAsync();
            }

            // Parse the incoming SOAP envelope to extract fields for logging/validation
            string accessKey = ExtractXmlValue(body, "accessKey");
            string merchantID = ExtractXmlValue(body, "merchantID");
            string referenceNo = ExtractXmlValue(body, "referenceNo");
            string customerName = ExtractXmlValue(body, "customerName");
            string amount = ExtractXmlValue(body, "amount");
            string branch = ExtractXmlValue(body, "branch");
            string ecpayReferenceNumber = ExtractXmlValue(body, "ecpayReferenceNumber");

            // Validate required fields — mirror real DragonPay error codes
            if (string.IsNullOrWhiteSpace(referenceNo) || string.IsNullOrWhiteSpace(merchantID))
            {
                return Content(BuildSoapResponse(-1, "Invalid or missing required fields."), "text/xml");
            }

            // Simulate occasional random failure (chaos-style, same pattern as AtomeProcess)
            var rnd = new Random();
            if (rnd.Next(0, 10) == 0) // ~10% failure rate
            {
                return Content(BuildSoapResponse(-1, "Simulated DragonPay gateway error."), "text/xml");
            }

            // Success response — responseCode 0 = success (matched by the Transact() caller)
            return Content(BuildSoapResponse(0, "Success"), "text/xml");
        }

        // ---------------------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------------------

        /// <summary>
        /// Builds a SOAP envelope whose body contains a CommitPaymentWithReferenceResult
        /// holding a JSON payload, exactly as the Transact() method parses it:
        ///   SplitXML(content, "<CommitPaymentWithReferenceResult>", "</CommitPaymentWithReferenceResult>")
        ///   then JSON-deserialize into DragonPay.TransactResponse { responseCode, response }
        /// </summary>
        private static string BuildSoapResponse(int responseCode, string responseMessage)
        {
            // The caller strips [ ] brackets before deserialising, so wrap in array brackets
            // to stay compatible with production DragonPay behaviour.
            string jsonPayload = $@"[{{""responseCode"":""{responseCode}"",""response"":""{responseMessage}""}}]";

            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
                <soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                  <soap:Body>
                    <CommitPaymentWithReferenceResponse xmlns=""https://ecpay.ph/DragonPay"">
                      <CommitPaymentWithReferenceResult>{jsonPayload}</CommitPaymentWithReferenceResult>
                    </CommitPaymentWithReferenceResponse>
                  </soap:Body>
                </soap:Envelope>";
        }

        /// <summary>
        /// Lightweight XML value extractor — avoids a full XDocument parse
        /// so the endpoint stays resilient to slightly malformed SOAP bodies.
        /// </summary>
        private static string ExtractXmlValue(string xml, string tagName)
        {
            var open = $"<{tagName}>";
            var close = $"</{tagName}>";
            int start = xml.IndexOf(open, StringComparison.OrdinalIgnoreCase);
            if (start < 0) return string.Empty;
            start += open.Length;
            int end = xml.IndexOf(close, start, StringComparison.OrdinalIgnoreCase);
            return end < 0 ? string.Empty : xml[start..end].Trim();
        }


        [HttpPost("fetchAccountDetailsV2")]
        [ProducesResponseType(typeof(ConvergeICTGetAccountDetailsResponseModel), 200)]
        public async Task<IActionResult> fetchAccountDetailsV2()
        {


            var response = new ConvergeICTGetAccountDetailsResponseModel
            {
                statusCode = "0000",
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


        [HttpPost("bankPayment")]
        [ProducesResponseType(typeof(ConvergeICTGetAccountDetailsResponseModel), 200)]
        public async Task<IActionResult> bankPayment()
        {


            var response = new
            {
                statusCode = "0000",
                statusDesc = "Test success",
                transactionId = "",
            };
            return Ok(response);

        }




        [HttpPost("AtomeProcess")]
        [ProducesResponseType(typeof(WaProcessRequestParam), 200)]
        public async Task<IActionResult> AtomeProcess()
        {


            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();

            var response = new
            {
                Code = "SUCCESS",
                Message = "Test success",
                Data = new
                {
                    PaymentCode = "ABC123456789",
                    PaymentCodeStatus = "success",
                    ExpiresAt = unixTime,
                    Amount = "1250.75",
                    Partner = "SamplePartner"
                }
            };

            Random rnd = new Random();
            var result = rnd.Next(0, 2);

            if (result == 0)
            {
                return BadRequest(
                     new
                     {
                         Code = "400",
                         Message = "Test success",
                         Data = new
                         {
                             PaymentCode = "ABC123456789",
                             PaymentCodeStatus = "success",
                             ExpiresAt = unixTime,
                             Amount = "1250.75",
                             Partner = "SamplePartner"
                         }
                     });
            }

            return Ok(response);

        }

        [HttpPost("AtomeValidate")]
        [ProducesResponseType(typeof(WaProcessRequestParam), 200)]
        public async Task<IActionResult> AtomeValidate()
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();

            var response = new
            {
                Code = "SUCCESS",
                Message = "Test success",
                Data = new
                {
                    PaymentCode = "ABC123456789",
                    PaymentCodeStatus = "success",
                    ExpiresAt = unixTime,
                    Amount = "1250.75",
                    Partner = "SamplePartner"
                }
            };
            return Ok(response);

        }



        [HttpPost("SalmonLogin")]
        public async Task<IActionResult> SalmonLogin()
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();

            var response = new
            {
                access_token = "test_toke_123",
                scope = "",
                token_type = "",
                expires_in = 21600, //Seconds
                message = "",
                errorType = "",
                errorDetails = ""
            };
            return Ok(response);

        }


        [HttpPost("SalmonValidate")]
        public async Task<IActionResult> SalmonValidate()
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();

            var response = new
            {
                errorText = "",
                errorCode = ""
            };
            return Ok(response);

        }



        [HttpPost("SalmonProcess")]
        public async Task<IActionResult> SalmonProcess()
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();

            var response = new
            {
                paymentId = unixTime.ToString(),
                referenceId = "",
                paidAmount = "",
                created = "",
                status = "PAID",
                errorText = "",
                errorCode = ""
            };

            return Ok(response);

        }

        [HttpPost("PaysoProcess")]
        public async Task<IActionResult> PaysoProcess()
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();



            var response = new
            {
                LastName = "Dela Cruz",
                FirstName = "Juan",
                MiddleName = "Santos",
                Amount = "1000.00",
                Currency = "PHP",
                SenderFirstName = "Maria",
                SenderLastName = "Dela Cruz",
                SenderAddress = "Manila, Philippines",
                Address = "Las Piñas City",
                Phone = "09123456789",
                RemitNo = "REM123456789",
                SessionID = Guid.NewGuid().ToString(),
                Status = 1,
                IsValid = true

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




        [HttpPost("TalaValidate")]
        public async Task<IActionResult> TalaValidate()
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();



            var response = new
            {
                status = "success",
                data = new
                {
                    id = "",
                    userId = "",
                    amount = "",
                    method = "",
                    fulfilledAt = "",
                    createdAt = "",
                    updatedAt = "",
                    code = "",
                    message = "",

                    payload = new
                    {
                        referenceNumber = "",
                        identifier = "",
                        amount = 0,
                        requestDate = "",
                        sessionID = "",
                        ecpayReferenceNumber = "",
                        branch = ""

                    }

                }
            };
            return Ok(response);
        }


        [HttpPost("TalaProcess")]
        public async Task<IActionResult> TalaProcess()
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();



            var response = new
            {
                status = "success",
                data = new
                {
                    id = "",
                    userId = "",
                    amount = "",
                    method = "",
                    fulfilledAt = "",
                    createdAt = "",
                    updatedAt = "",
                    code = "",
                    message = "",

                    payload = new
                    {
                        referenceNumber = "",
                        identifier = "",
                        amount = 0,
                        requestDate = "",
                        sessionID = "",
                        ecpayReferenceNumber = "",
                        branch = ""

                    }

                }
            };
            return Ok(response);
        }




        [HttpPost("validate_account")]
        public async Task<IActionResult> ConvergeValidate()
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();



            var response = new
            {
                //statusCode = null,
                statusDescription = "",
                terapay_response = new
                {
                    code = "200",
                    description = "",
                    reference_no = "",
                    name = ""

                }
            };
            return Ok(response);
        }

        [HttpPost("pay")]
        public async Task<IActionResult> ConvergeProcess()
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();



            var response = new
            {
                //statusCode = null,
                statusDescription = "",
                terapay_response = new
                {
                    code = "200",
                    description = "",
                    reference_no = "",
                    name = ""
                }
            };
            return Ok(response);
        }




        [HttpGet("juanhand/inquire/{AccountNumber}")]
        public async Task<IActionResult> JuanHandValidate([FromRoute] string AccountNumber)
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();



            var response = new
            {
                Code = "000",
                message = "",
                merchantId = "",
                Description = "",
                amount = "",
                status = "",
                expiry = GenerateUnicExpiry()

            };
            return Ok(response);
        }

        [HttpPost("juanhand/post/{AccountNumber}")]
        public async Task<IActionResult> JuanHandprocess([FromRoute] string AccountNumber)
        {

            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();



            var response = new
            {
                Code = "000",
                message = "",
                merchantId = "",
                Description = "",
                amount = "",
                status = "",
                expiry = GenerateUnicExpiry()

            };
            return Ok(response);
        }


        private long GenerateUnicExpiry()
        {
            DateTime currentTime = DateTime.UtcNow;
            long unixTime = ((DateTimeOffset)currentTime.AddHours(10)).ToUnixTimeMilliseconds();
            return unixTime;
        }
    }
}
