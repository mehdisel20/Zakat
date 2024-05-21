namespace Coopzakat.Model
{
    public class TransactionModel
    {
        public double Amount { get; set; }
        public string Currency { get; set; }
    
        public DateTime DateTransaction { get; set; }
        public string? reference { get; set; }
        //public string SenderBankAccountNumber { get; set; }
        //public string ReceiverBankAccountNumber { get; set; }
        //public string title { get; set; }
    }
}
