namespace MockChaosAPI.Entities
{
    public class WaProcessRequestParam
    {
        public Config Config { get; set; }
        public string AppTellerId { get; set; }
        public string BranchName { get; set; }
        public string AccountNumber { get; set; }
        public int Amount { get; set; }
        public string ClientReference { get; set; }
        public string Identifier { get; set; }
        public string Platform { get; set; }
        public int UserId { get; set; }
        public string EcpayRefNo { get; set; }
    }
    public class Config
    {
        public int MaximumAmount { get; set; }
        public int MinimumAmount { get; set; }
        public string TransactUrl { get; set; }
        public string ValidateUrl { get; set; }
    }
}
