using System.ComponentModel;

namespace Coopzakat.Model
{
    public class ProjectPost
    {
        public string Name { get; set; }
        public string Description { get; set; }
       
        public double Balance { get; set; }
      
        public double Amount { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public DateTime DateUpdateBalance { get; set; } = DateTime.Now;
    }
}
