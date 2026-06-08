namespace ElectronicInvoiceV2_API.Models
{
    public class User
    {
        public int id { get; set; }
        public string userName { get; set; }
        public string userFirstname { get; set; }
        public string userLastname { get; set; }
        public string userEmail { get; set; }
        public string title { get; set; }
        public int company { get; set; }    
    }


    public class UserLoginDTO
    {
        public string token { get; set; }
        public User user { get; set; }
    }

}
