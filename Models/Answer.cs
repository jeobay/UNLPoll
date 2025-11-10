using System.ComponentModel.DataAnnotations.Schema;

namespace UNLPoll.Models
{
    public class Answer
    {
        public int Year { get; set; }
        public int EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }
        public int QuestionId { get; set; }
        [ForeignKey("QuestionId")]
        public Question Question { get; set; }
        public int Rating { get; set; }
    }
}
