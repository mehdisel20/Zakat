namespace Coopzakat.Model
{
    public class DonationPost
    {
        public TransactionModel transaction { get; set; }
        public string? ProjectInfo { get; set; }
        public String? FirstName { get; set; }
        public String? LastName { get; set; }
        public String? DataofBirth { get; set; }
        public String? Phone { get; set; }
        public String? Email { get; set; }
        public String? Address { get; set; }
        public String? Locality { get; set; }
        public String? Country { get; set; }
        public String? Entity { get; set; }
        public String? IdFiscal { get; set; }
        public String? IdFiscalNiDi { get; set; }
        public String? SocialNumber { get; set; }
    }
}
