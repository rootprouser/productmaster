namespace ProductMaster_Model
{
    public class LoginModel
    {
        public string emailId { get; set; }
        public string password { get; set; }
    }
    public class RegistrationModel
    {
        public string fullName { get; set; }
        public string emailId { get; set; }
        public string password { get; set; }
    }
    public class DeleteProductModel
    {
        public int productId { get; set; }
        public int userId { get; set; }
    }
    public class InsertUpdateProductMstModel
    {
        public int action { get; set; }
        public int productId { get; set; }
        public string productName { get; set; }
        public int groupId { get; set; }
        public bool isActive { get; set; }
        public int userId { get; set; }
    }
}
