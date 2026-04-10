namespace TrackerApi.Dto
{
    public class TransactionDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public required string Type { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
