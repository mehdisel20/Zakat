using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

namespace Coopzakat.Data
{
    public class Donation
    {
        public int Id { get; set; }
        public double Amount { get; set; }

        public int TransactionId { get; set; }
       
       
        public String DonationInfo { get; set; }



        public Transaction Transaction { get; set; }

       

        [Column(TypeName = "nvarchar(50)")]
        [DefaultValue(Status.Progress)]
        public Status Status { get; set; }

        public DateTime dateTransaction { get; set; }
    }
}
