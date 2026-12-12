
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace InventoryMvcApp.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }

        [Required]
        public int BorrowerId { get; set; }

        [Required]
        public int EquipmentId { get; set; }

        [Range(1, 500)]
        public int Quantity { get; set; }

        [DataType(DataType.Date)]
        public DateTime BorrowDate { get; set; } = DateTime.Today;

        public bool IsReturned { get; set; }

        [ValidateNever]
        public Borrower Borrower { get; set; } = null!;

        [ValidateNever]
        public Equipment Equipment { get; set; } = null!;
    }
}
