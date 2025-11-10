using System.ComponentModel.DataAnnotations.Schema;

namespace UNLPoll.Models
{
    public class AnswerDTO
    {
        public int QuestionId { get; set; }
        public int Rating { get; set; }
    }
}
