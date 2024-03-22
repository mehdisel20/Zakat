using System.ComponentModel.DataAnnotations.Schema;

namespace Coopzakat.Data
{
    public class ArchiveDonations
    {
        public int Id { get; set; }
        //public DateTime DateDonation { get; set; }

        public DateTime DateArchive {  get; set; }

        public int DonationId { get; set; }
        public Donation Donation { get; set; }


    }
}
