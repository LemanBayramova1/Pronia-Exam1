using Pronia_Exam1.Models.Base;

namespace Pronia_Exam1.Models
{
    public class Slider : BaseEntity
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Desc { get; set; }
        public int Discount { get; set; }
    }
}
