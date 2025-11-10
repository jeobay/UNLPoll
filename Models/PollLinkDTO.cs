using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UNLPoll.Models
{
    public class PollLinkDTO
    {
        public int Year { get; set; }
        public int EmployeeId { get; set; }
        public string Guid { get; set; }
    }
}
