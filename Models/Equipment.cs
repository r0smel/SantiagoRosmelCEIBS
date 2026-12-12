
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace InventoryMvcApp.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string AssetTag { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ItemName { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string Brand { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Range(0, 500000)]
        public decimal UnitCost { get; set; }

        [Range(1, 500)]
        public int TotalQuantity { get; set; }

        [Range(0, 500)]
        public int AvailableStock { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateAcquired { get; set; }

        public bool IsOperational { get; set; }

        [ValidateNever]
        public Category Category { get; set; } = null!;

        [ValidateNever]
        public List<BorrowRecord> BorrowRecords { get; set; } = new();
    }
}
