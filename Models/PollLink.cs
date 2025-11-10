using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UNLPoll.Models
{
    public class PollLink
    {
        [Key]
        public int Id { get; set; }
        public int Year { get; set; }
        public int EmployeeId { get; set; }
        public string Guid { get; set; }
    }
}
