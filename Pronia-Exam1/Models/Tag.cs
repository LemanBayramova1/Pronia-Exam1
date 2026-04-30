using Pronia_Exam1.Models.Base;

namespace Pronia_Exam1.Models
{
    public class Tag : BaseEntity
    {
        public string Name { get; set; }
        public List<Product> Products { get; set; }
    }
}
