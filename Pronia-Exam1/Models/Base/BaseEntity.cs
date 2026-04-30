using Microsoft.AspNetCore.Mvc;

namespace Pronia_Exam1.Models.Base
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; }

    }
}
