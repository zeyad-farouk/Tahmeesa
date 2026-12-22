using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tahmeesa.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المنتج مطلوب")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "اختار التصنيف")]
        public string Category { get; set; } = string.Empty; // "Coffee Beans" أو "Drinks"

        [Required(ErrorMessage = "اكتب درجة التحميص أو وصف المشروب")]
        [StringLength(250)]
        public string Details { get; set; } = string.Empty;

        [Required]
        [Range(1, 10000, ErrorMessage = "السعر لازم يكون أكبر من 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, 1000, ErrorMessage = "الكمية لازم تكون 0 أو أكتر")]
        public int StockQuantity { get; set; }
    }
}