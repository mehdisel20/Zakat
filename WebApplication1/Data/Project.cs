using System.ComponentModel;

namespace Coopzakat.Data
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        [DefaultValue(0)]
        public double Balance { get; set; }
        [DefaultValue(0)]
        public double Amount { get; set; }
    }
}
