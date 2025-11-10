using System.ComponentModel.DataAnnotations.Schema;

namespace UNLPoll.Models
{
    public class Poll
    {
        public int Year { get; set; }
        public DepartmentEnum.DEPT DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }
        public int QuestionId { get; set; }
        [ForeignKey("QuestionId")]
        public Question Question { get; set; }
    }
}
