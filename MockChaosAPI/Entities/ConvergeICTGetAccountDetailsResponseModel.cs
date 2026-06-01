namespace MockChaosAPI.Entities
{
    public class ConvergeICTGetAccountDetailsResponseModel
    {
        public string statusCode { get; set; }
        public string statusDesc { get; set; }
        public AccountDetails accountDetails { get; set; }
        public OutageDetails outageDetails { get; set; }

    }
    public class AccountDetails
    {
        public string buid { get; set; }
        public string accountid { get; set; }
        public string accountname { get; set; }
        public string accountstatus { get; set; }
        public List<Contact> contact { get; set; }
        public string customerid { get; set; }
        public string accounttype { get; set; }
        public string opid { get; set; }
        public string id { get; set; }
        public string partyId { get; set; }
        public DateTime createdon { get; set; }
        public string packageName { get; set; }
        public string subscriberstatus { get; set; }
        public string customercategory { get; set; }
    }

    public class Contact
    {
        public string firstname { get; set; }
        public string mobilenumber { get; set; }
        public string stringifiedAddress { get; set; }
        public string contacttype { get; set; }
        public string address2 { get; set; }
        public string city { get; set; }
        public string contactid { get; set; }
        public string contactName { get; set; }
        public string address1 { get; set; }
        public string lastname { get; set; }
        public string zipcode { get; set; }
        public string contactdiscriminator { get; set; }
        public string partytype { get; set; }
        public string state { get; set; }
        public string partyId { get; set; }
        public string email { get; set; }
    }

    public class OutageDetails
    {
        public string outageStatus { get; set; }
    }
}
