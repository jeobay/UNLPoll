using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UNLPoll.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public DepartmentEnum.DEPT DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
