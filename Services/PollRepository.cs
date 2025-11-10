using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UNLPoll.Data;
using UNLPoll.Models;
using Microsoft.EntityFrameworkCore;

namespace UNLPoll.Services
{
    public class PollRepository
    {
        private readonly ApplicationDbContext _db;

        public PollRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        // Upsert-style save for the PollDTO
        public async Task SavePollAsync(PollDTO poll, CancellationToken cancellationToken = default)
        {
            if (poll == null) throw new ArgumentNullException(nameof(poll));

            // Ensure Employee exists / update basic info (and ensure Department if provided on Employee)
            if (poll.Employee != null)
            {
                // If the caller supplied a Department object on the Employee, ensure the department exists/updated.
                if (poll.Employee.Department != null)
                {
                    var deptKey = poll.Employee.Department.Id;
                    var existingDept = await _db.Departments.FindAsync(new object[] { deptKey }, cancellationToken);
                    if (existingDept == null)
                    {
                        _db.Departments.Add(poll.Employee.Department);
                    }
                    // Department.Name is read-only in the model (no setter), so we don't attempt an update here.
                }

                var empKeyObj = new object[] { poll.Employee.Id };
                var emp = await _db.Employees.FindAsync(empKeyObj, cancellationToken);
                if (emp == null)
                {
                    _db.Employees.Add(poll.Employee);
                }
                else
                {
                    emp.Name = poll.Employee.Name;
                    emp.Email = poll.Employee.Email;
                    emp.DepartmentId = poll.Employee.DepartmentId;
                    _db.Employees.Update(emp);
                }
            }

            // Ensure Questions exist (by Id or create new)
            if (poll.Questions != null)
            {
                foreach (var q in poll.Questions)
                {
                    if (q == null) continue;
                    if (q.Id != 0)
                    {
                        var existingQ = await _db.Questions.FindAsync(new object[] { q.Id }, cancellationToken);
                        if (existingQ == null)
                        {
                            _db.Questions.Add(q);
                        }
                        else
                        {
                            existingQ.Text = q.Text;
                            _db.Questions.Update(existingQ);
                        }
                    }
                    else
                    {
                        // No Id, try to find by text to avoid duplicates
                        if (!string.IsNullOrWhiteSpace(q.Text))
                        {
                            var existingByText = await _db.Questions.FirstOrDefaultAsync(x => x.Text == q.Text, cancellationToken);
                            if (existingByText == null)
                                _db.Questions.Add(q);
                        }
                    }
                }
            }

            // Upsert Answers (PollDTO.Answers is List<AnswerDTO>; Year and EmployeeId come from PollDTO)
            if (poll.Answers != null && poll.Answers.Any())
            {
                if (poll.Year == 0)
                    throw new InvalidOperationException("Poll Year must be provided when saving answers.");

                if (poll.Employee == null || poll.Employee.Id == 0)
                    throw new InvalidOperationException("Poll Employee (with valid Id) must be provided when saving answers.");

                foreach (var aDto in poll.Answers)
                {
                    if (aDto == null) continue;

                    if (aDto.QuestionId == 0)
                        throw new InvalidOperationException("Each AnswerDTO must include a valid QuestionId.");

                    var year = poll.Year;
                    var employeeId = poll.Employee.Id;
                    var questionId = aDto.QuestionId;

                    var existing = await _db.Answers.FindAsync(new object[] { year, employeeId, questionId }, cancellationToken);
                    if (existing == null)
                    {
                        var newAnswer = new Answer
                        {
                            Year = year,
                            EmployeeId = employeeId,
                            QuestionId = questionId,
                            Rating = aDto.Rating
                        };
                        _db.Answers.Add(newAnswer);
                    }
                    else
                    {
                        existing.Rating = aDto.Rating;
                        _db.Answers.Update(existing);
                    }
                }
            }

            // Upsert Comment (PollDTO.Comment is a string)
            if (!string.IsNullOrWhiteSpace(poll.Comment))
            {
                if (poll.Year == 0)
                    throw new InvalidOperationException("Poll Year must be provided when saving a comment.");

                if (poll.Employee == null || poll.Employee.Id == 0)
                    throw new InvalidOperationException("Poll Employee (with valid Id) must be provided when saving a comment.");

                var year = poll.Year;
                var employeeId = poll.Employee.Id;

                var existingC = await _db.Comments.FindAsync(new object[] { year, employeeId }, cancellationToken);
                if (existingC == null)
                {
                    var newComment = new Comment
                    {
                        Year = year,
                        EmployeeId = employeeId,
                        Text = poll.Comment
                    };
                    _db.Comments.Add(newComment);
                }
                else
                {
                    existingC.Text = poll.Comment;
                    _db.Comments.Update(existingC);
                }
            }

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}