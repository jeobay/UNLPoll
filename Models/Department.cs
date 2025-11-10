using System.ComponentModel.DataAnnotations;

namespace UNLPoll.Models
{
    public class Department
    {
        [Key]
        public DepartmentEnum.DEPT Id { get; set; }
        public string Name {
            get
            {
                return Id.ToString();
            }   
        }
    }
}
