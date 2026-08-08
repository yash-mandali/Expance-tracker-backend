namespace Expance_tracker.DTOs
{
    public class UpdateTransactionDTO
    {
        public int TransactionId { get; set; }
        public int UserId { get; set; }
        public int CategoryId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
    }

    public class TransactionSummaryDTO
    {
        public int Total_Transactions { get; set; }
        public decimal Total_Income { get; set; }
        public decimal Total_Expense { get; set; }
        public decimal Balance { get; set; }
    }

    public class ExportTransactionRequest
    {
        public int UserId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
    }

    public class ExportTransactionDTO
    {
        public int TransactionId { get; set; }
        public string CategoryName { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public string TransactionType { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
