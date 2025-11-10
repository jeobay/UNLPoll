using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UNLPoll.Data;
using UNLPoll.Models;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace UNLControllers.Controllers
{
    [ApiController]
    [Route("api/polls")]
    public class PollController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PollController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET employees
        [HttpGet("employees")]
        public async Task<ActionResult<List<Employee>>> GetEmployees(CancellationToken cancellationToken = default)
        {
            var employees = await _context.Employees
                                          .AsNoTracking()
                                          .ToListAsync(cancellationToken);
            return Ok(employees);
        }

        // GET employee
        [HttpGet("employee")]
        public async Task<ActionResult<Employee>> GetEmployee(int empId, CancellationToken cancellationToken = default)
        {
            var emp = await _context.Employees
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(e => e.Id == empId, cancellationToken);
            if (emp is null)
            {
                return NotFound();
            }
            return Ok(emp);
        }

        // GET years with polls available
        [HttpGet("years")]
        public async Task<ActionResult<List<int>>> GetPollYears(CancellationToken cancellationToken = default)
        {
            var years = await _context.Polls
                                      .AsNoTracking()
                                      .Select(p => p.Year)
                                      .Distinct()
                                      .OrderDescending()
                                      .ToListAsync(cancellationToken);
            return Ok(years);
        }

        // GET /polls
        [HttpGet]
        public async Task<ActionResult<PollDTO>> GetPoll(int year, int empId, CancellationToken cancellationToken = default)
        {
            var emp = await _context.Employees
                                     .AsNoTracking()
                                     .Include(e => e.Department)
                                     .FirstOrDefaultAsync(e => e.Id == empId, cancellationToken);
            if (emp is null)
            {
                return NotFound();
            }


            // Load poll rows for the employee's department and year (include question and department nav props)
            var polls = await _context.Polls
                                      .AsNoTracking()
                                      .Include(p => p.Department)
                                      .Include(p => p.Question)
                                      .Where(p => p.Year == year && (p.DepartmentId == DepartmentEnum.DEPT.Admin
                                                                || p.DepartmentId == emp.DepartmentId))
                                      .OrderBy(p => p.Question.Id)
                                      .OrderBy(p => p.Department.Id)
                                      .ToListAsync(cancellationToken);

            if (!polls.Any())
            {
                return NotFound();
            }

            var questions = polls.Select(p => p.Question).Where(q => q != null).ToList();

            var dto = new PollDTO
            {
                Year = year,
                Employee = emp,
                Questions = questions
            };

            return Ok(dto);
        }

        // GET has submitted answers/comment for an employee/year
        [HttpGet("submitted")]
        public async Task<ActionResult<bool>> HasSubmittedPoll(int year, int empId, CancellationToken cancellationToken = default)
        {
            var hasAnswers = await _context.Answers
                                           .AsNoTracking()
                                           .AnyAsync(a => a.Year == year && a.EmployeeId == empId, cancellationToken);
            if (hasAnswers)
            {
                return Ok(true);
            }
            else
            {
                return Ok(false);
            }
        }

        // GET saved answers + comment for an employee/year
        [HttpGet("answers")]
        public async Task<ActionResult<PollDTO>> GetPollAnswers(int year, int empId, CancellationToken cancellationToken = default)
        {
            var emp = await _context.Employees
                                    .AsNoTracking()
                                    .Include(e => e.Department)
                                    .FirstOrDefaultAsync(e => e.Id == empId, cancellationToken);
            if (emp is null)
            {
                return NotFound();
            }

            // Load answers for the employee/year and include the Question navigation property
            var answers = await _context.Answers
                                        .AsNoTracking()
                                        .Include(a => a.Question)
                                        .Where(a => a.Year == year && a.EmployeeId == empId)
                                        .ToListAsync(cancellationToken);

            var comment = await _context.Comments
                                        .AsNoTracking()
                                        .FirstOrDefaultAsync(c => c.Year == year && c.EmployeeId == empId, cancellationToken);

            // If nothing saved (no answers and no comment) return NotFound so client can handle "no saved poll"
            if (!answers.Any() && comment is null)
            {
                return NotFound();
            }

            // Map to DTOs
            var answerDtos = answers
                .Select(a => new AnswerDTO { QuestionId = a.QuestionId, Rating = a.Rating })
                .ToList();

            var questions = answers
                .Where(a => a.Question != null)
                .Select(a => a.Question)
                .GroupBy(q => q.Id)
                .Select(g => g.First())
                .ToList();

            var dto = new PollDTO
            {
                Year = year,
                Employee = emp,
                Answers = answerDtos,
                Comment = comment?.Text ?? "",
                Questions = questions
            };

            return Ok(dto);
        }

        // GET /api/polls/link
        // Returns or creates a PollLink for the given EmployeeId and Year.
        [HttpGet("guid")]
        public async Task<ActionResult<PollLinkDTO>> GetGuid(string guid, CancellationToken cancellationToken = default)
        {
            var pollLink = await _context.PollLinks
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(pl => pl.Guid == guid, cancellationToken);

            if (pollLink == null)
            {
                return NotFound();
            }

            // Return new or existing link GUID
            var pollLinkDTO = new PollLinkDTO()
            {
                EmployeeId = pollLink.EmployeeId,
                Year = pollLink.Year,
                Guid = pollLink.Guid
            };

            return Ok(pollLinkDTO);
        }

        // GET /api/polls/link
        // Returns or creates a PollLink for the given EmployeeId and Year.
        [HttpGet("link")]
        public async Task<ActionResult<PollLinkDTO>> PollLink(int year, int empId, CancellationToken cancellationToken = default)
        {
            var pollLink = await _context.PollLinks
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(pl => pl.EmployeeId == empId && pl.Year == year, cancellationToken);

            if (pollLink == null)
            {
                // Generate a new GUID for the link
                var pollGuid = Guid.NewGuid().ToString();
                pollLink = new PollLink
                {
                    Year = year,
                    EmployeeId = empId,
                    Guid = pollGuid
                };
                _context.PollLinks.Add(pollLink);
                await _context.SaveChangesAsync(cancellationToken);
            }

            // Return new or existing link GUID
            var pollLinkDTO = new PollLinkDTO()
            {
                EmployeeId = pollLink.EmployeeId,
                Year = pollLink.Year,
                Guid = pollLink.Guid
            };

            return Ok(pollLinkDTO);
        }

        // POST /api/polls
        // Accepts a PollDTO containing Employee (Id), Year, Answers and optional Comment.
        // - Inserts or updates Answer rows for the employee/year/question.
        // - Inserts or updates Comment for the employee/year.
        // - Validates that each answered question is allowed for the employee's department/year (based on Polls table).
        [HttpPost("save")]
        public async Task<IActionResult> SubmitPoll([FromBody] PollPostDTO dto, CancellationToken cancellationToken = default)
        {
            if (dto is null)
                return BadRequest("Request body is required.");

            if (dto.EmployeeId == 0)
                return BadRequest("Employee with valid Id is required.");

            if (dto.Year == 0)
                return BadRequest("Year is required.");

            var emp = await _context.Employees
                                    .Include(e => e.Department)
                                    .FirstOrDefaultAsync(e => e.Id == dto.EmployeeId, cancellationToken);
            if (emp is null)
                return NotFound($"Employee with Id {dto.EmployeeId} not found.");

            var hasAnswers = dto.Answers != null && dto.Answers.Any();
            var hasComment = !string.IsNullOrWhiteSpace(dto.Comment);
            if (!hasAnswers && !hasComment)
                return BadRequest("At least one answer or a comment must be provided.");

            // Validate allowed questions for this department/year BEFORE opening a transaction
            if (hasAnswers)
            {
                var allowedQuestionIds = await _context.Polls
                    .AsNoTracking()
                    .Where(p => p.Year == dto.Year && (p.DepartmentId == DepartmentEnum.DEPT.Admin || p.DepartmentId == emp.DepartmentId))
                    .Select(p => p.QuestionId)
                    .Distinct()
                    .ToListAsync(cancellationToken);

                var invalidQuestions = dto.Answers.Where(a => a != null && !allowedQuestionIds.Contains(a.QuestionId)).ToList();
                if (invalidQuestions.Any())
                {
                    return BadRequest($"One or more answered question IDs are not allowed for the employee's department/year: [{string.Join(", ", invalidQuestions.Select(i => i.QuestionId))}]");
                }
            }

            // Use a transaction because we are writing multiple tables.
            await using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                // Process answers (insert or update) - dto.Answers is List<AnswerDTO>
                if (hasAnswers)
                {
                    foreach (var incoming in dto.Answers.Where(a => a != null))
                    {
                        var existing = await _context.Answers
                            .FirstOrDefaultAsync(a => a.Year == dto.Year && a.EmployeeId == emp.Id && a.QuestionId == incoming.QuestionId, cancellationToken);

                        if (existing is null)
                        {
                            var newAnswer = new Answer
                            {
                                Year = dto.Year,
                                EmployeeId = emp.Id,
                                QuestionId = incoming.QuestionId,
                                Rating = incoming.Rating
                            };
                            _context.Answers.Add(newAnswer);
                        }
                        else
                        {
                            existing.Rating = incoming.Rating;
                            _context.Answers.Update(existing);
                        }
                    }
                }

                // Process comment (insert or update) - dto.Comment is a string
                if (hasComment)
                {
                    var existingComment = await _context.Comments
                        .FirstOrDefaultAsync(c => c.Year == dto.Year && c.EmployeeId == emp.Id, cancellationToken);

                    if (existingComment is null)
                    {
                        var newComment = new Comment
                        {
                            Year = dto.Year,
                            EmployeeId = emp.Id,
                            Text = dto.Comment
                        };
                        _context.Comments.Add(newComment);
                    }
                    else
                    {
                        existingComment.Text = dto.Comment;
                        _context.Comments.Update(existingComment);
                    }
                }

                await _context.SaveChangesAsync(cancellationToken);
                await tx.CommitAsync(cancellationToken);

                // Return the GET endpoint for the saved poll (client can call to retrieve current poll/questions)
                return CreatedAtAction(nameof(GetPoll), new { year = dto.Year, empId = emp.Id }, null);
            }
            catch (Exception)
            {
                await tx.RollbackAsync(cancellationToken);
                return StatusCode(500, "An error occurred while saving the poll.");
            }
        }
    }
}
