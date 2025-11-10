namespace UNLPoll.Models
{
    public class PollDTO
    {
        public int Year { get; set; }
        public Employee? Employee { get; set; }
        public List<Question>? Questions { get; set; }
        public List<AnswerDTO>? Answers { get; set; }
        public string? Comment { get; set; }

    }
}
