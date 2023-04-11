namespace Coopzakat.Model
{
    public class PasswordUpdateModel
    {
        public string Uid { get; set; }
   
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmedPassword { get; set; }
    }
}
