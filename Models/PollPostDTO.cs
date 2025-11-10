namespace UNLPoll.Models
{
    public class PollPostDTO
    {
        public int Year { get; set; }
        public int EmployeeId { get; set; }
        public List<AnswerDTO> Answers { get; set; }
        public string Comment { get; set; }

    }
}
