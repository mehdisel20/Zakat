using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;
using Coopzakat.Model;
using WebApplication1.Data;

namespace Coopzakat.Data
{
    public class Donation
    {

        public int Id { get; set; }
        public double Amount { get; set; }
        public String? UserId { get; set; }
        public int? userInfoId { get; set; }
        public String DonationInfo { get; set; }
        public String? ProjectInfo { get; set; }
        //public String? SenderAccount { get; set; }
        //public String? ReceiverAccount { get; set; }
        //public String? title { get; set; }
        public User? user { get; set; }
        public UserInfo? userInfo { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        [DefaultValue(Status.Progress)]
        public Status Status { get; set; }


        public DateTime dateTransaction { get; set; }

        [DefaultValue(false)]
        public bool isArchived { get; set; }
       
        //public String? ArchiveDonationsId {  get; set; }
        public ArchiveDonations? ArchiveDonations { get; set; }
        
    }
}
