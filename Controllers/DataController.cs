using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UNLPoll.Data;
using UNLPoll.Models;

namespace UNLControllers.Controllers
{
    [ApiController]
    [Route("api/data")]
    public class DataController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DataController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET employees
        [HttpGet("/employees")]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees(CancellationToken cancellationToken = default)
        {
            var employees = await _context.Employees
                                    .AsNoTracking()
                                    .Select(e => new
                                    {
                                        e.Id,
                                        e.Name,
                                        e.Email,
                                        e.DepartmentId,
                                        DepartmentName = e.Department.Name
                                    })
                                    .ToListAsync(cancellationToken);
            if (employees is null)
            {
                return NotFound();
            }

            return Ok(employees);
        }

        // GET questions
        [HttpGet("/questions")]
        public async Task<ActionResult<IEnumerable<Question>>> GetQuestions(CancellationToken cancellationToken = default)
        {
            var questions = await _context.Questions
                                    .AsNoTracking()
                                    .ToListAsync(cancellationToken);
            if (questions is null)
            {
                return NotFound();
            }

            return Ok(questions);
        }

        // GET polls
        [HttpGet("/polls")]
        public async Task<ActionResult<IEnumerable<Poll>>> GetPolls(CancellationToken cancellationToken = default)
        {
            var poll = await _context.Polls
                                    .AsNoTracking()
                                    .Select(p => new
                                    {
                                        p.Year,
                                        p.DepartmentId,
                                        DepartmentName = p.Department.Name,
                                        p.QuestionId,
                                        QuestionText = p.Question.Text
                                    })
                                    .ToListAsync(cancellationToken);
            if (poll is null)
            {
                return NotFound();
            }

            return Ok(poll);
        }

        // GET answers
        [HttpGet("/answers")]
        public async Task<ActionResult<IEnumerable<Answer>>> GetAnswers(CancellationToken cancellationToken = default)
        {
            var answers = await _context.Answers
                                    .AsNoTracking()
                                    .Select(p => new
                                    {
                                        p.Year,
                                        EmployeeName = p.Employee.Name,
                                        p.QuestionId,
                                        QuestionText = p.Question.Text,
                                        p.Rating
                                    })
                                    .ToListAsync(cancellationToken);

            if (answers is null)
            {
                return NotFound();
            }

            return Ok(answers);
        }

        // GET comments
        [HttpGet("/comments")]
        public async Task<ActionResult<IEnumerable<Comment>>> GetComments(CancellationToken cancellationToken = default)
        {
            var comments = await _context.Comments
                                    .AsNoTracking()
                                    .ToListAsync(cancellationToken);
            if (comments is null)
            {
                return NotFound();
            }

            return Ok(comments);
        }

        // GET guid
        [HttpGet("/link")]
        public async Task<ActionResult<PollLink>> GetLink(int year, int employeeId, CancellationToken cancellationToken = default)
        {
            var link = await _context.PollLinks
                                .AsNoTracking()
                                .FirstOrDefaultAsync(l => l.Year == year && l.EmployeeId == employeeId, cancellationToken);
            if (link is null)
            {
                return NotFound();
            }
            return Ok(link);
        }
    }
}
