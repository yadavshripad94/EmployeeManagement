using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Models
{
    [Table("designationTbl")]
    public class Designation
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int designationId { get; set; }

        public int departmentId { get; set; }

        [Required, MaxLength(50)]
        public string designationName { get; set; } = string.Empty;

        [ForeignKey(nameof(departmentId))]
        public Department? Department { get; set; }
    }
}
