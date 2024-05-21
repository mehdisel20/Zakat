using Coopzakat.Data;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;
using System.Globalization;

namespace Coopzakat.Model
{
    public class DonationModel
    {
        public String UserId { get; set; }
        public double Amount { get; set; }

        public int id { get; set; }
        public String DonationInfo { get; set; }

        public String? ProjectInfo { get; set; }
        public Status Status { get; set; }

        public DateTime dateDonation { get; set; }

        public String ArchiveDonationsId { get; set; }
        
        //public string title { get; set; }
    }
}
