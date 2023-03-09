namespace Coopzakat.Model
{
    public class TransactionModel
    {
        public double Amount { get; set; }
        public string Motif { get; set; }
        public DateTime dateTransaction { get; set; }
        public string SenderBankAccountNumber { get; set; }
        public string ReceiverBankAccountNumber { get; set; }
        public string OriginBankAccountNumber { get; set; }
        public string Token { get; set; }
      

    }
}
