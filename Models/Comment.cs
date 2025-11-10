using System.ComponentModel.DataAnnotations.Schema;

namespace UNLPoll.Models
{
    public class Comment
    {
        public int Year { get; set; }
        public int EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }
        public string Text { get; set; }
    }
}
