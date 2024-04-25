using Coopzakat.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

namespace WebApplication1.Data
{
    public class User:IdentityUser
    {
    
        public string Name { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string SocialNumber { get; set; }
        public virtual ICollection<BankAccount> BankAccounts { get; set; }
        //public virtual ICollection<Request> Requests { get; set; }
        public DateTime DateCreated { get; set; }
        [DefaultValue(false)]
        public bool IsAdmin { get; set; }
        [Column(TypeName = "nvarchar(50)")]
        [DefaultValue(Status.Progress)]
        public Status Status { get; set; }
        public  string ImagePath { get; set; }
        public virtual ICollection<Donation> Donations { get; set; }

        public virtual ICollection<Notification> Notifications { get; set; }
        public String? FirstName { get; set; }
        public String? LastName { get; set; }
        public String? DataofBirth { get; set; }
        public String? Phone { get; set; }
        public String? Address { get; set; }
        public String? Locality { get; set; }
        public String? Country { get; set; }
        public String? Entity { get; set; }
        public String? IdFiscal { get; set; }
        public String? IdFiscalNiDi { get; set; }
    }
}
