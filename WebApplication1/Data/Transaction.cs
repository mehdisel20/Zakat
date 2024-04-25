using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

namespace Coopzakat.Data
{
    public class Transaction
    {
        public int Id { get; set; }
        public double Amount { get; set; }

        
        //public int? SenderBankAccountId { get; set; }
        //public int? ReceiverBankAccountId { get; set; }
        //public String SenderBankAccountString { get; set; }
        //public String ReceiverBankAccountString { get; set; }
        //public string title { get; set; }

        // public virtual BankAccount SenderBankAccount { get; set; }
        // public virtual BankAccount ReceiverBankAccount { get; set; }
        // public virtual Donation Donation { get; set; }


        [Column(TypeName = "nvarchar(50)")]
        [DefaultValue(Status.Progress)]
        public Status Status { get; set; }

        public DateTime dateTransaction { get; set; }
    }
}
