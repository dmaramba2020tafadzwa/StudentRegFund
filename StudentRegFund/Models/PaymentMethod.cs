namespace StudentRegFund.Models
{
    public class PaymentMethod : BaseEntity
    {
        public int PaymentCategoryId { get; set; }
        public bool Deleted { get; set; }     
        public bool IsActive { get; set; }
    }
}