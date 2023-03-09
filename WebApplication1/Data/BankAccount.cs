using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplication1.Data;

namespace Coopzakat.Data
{
    public class BankAccount
    {


        public int Id { get; set; }

        [ForeignKey("User")]
        public String UserId { get; set; }

        public User User { get; set; }
        public string AccountNumber { get; set; }
        public double Balance { get; set; }
        public DateTime DateCreated { get; set; }
        public virtual ICollection<Transaction> TransactionsSent { get; set; }
        public virtual ICollection<Transaction> TransactionsReceived { get; set; }
        [Column(TypeName = "nvarchar(50)")]
        [DefaultValue(Status.Progress)]
        public Status Status { get; set; }


    }
}
