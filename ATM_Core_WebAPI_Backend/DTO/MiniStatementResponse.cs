namespace ATM_Core_WebAPI_Backend.DTO
{
    public class MiniStatementResponse
    {
        public int TransactionId { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; }
    }
}