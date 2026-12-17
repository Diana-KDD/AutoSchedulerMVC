using AutoSchedulerMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoSchedulerMVC.Data
{
    public class GenerationData
    {
        public List<Specialty> Specialties { get; set; } = new List<Specialty>();
        public List<Course> Courses { get; set; } = new List<Course>();
        public List<Subject> Subjects { get; set; } = new List<Subject>();
        public List<Curriculum> Curriculums { get; set; } = new List<Curriculum>();
        public List<Group> Groups { get; set; } = new List<Group>();
        public List<Teacher> Teachers { get; set; } = new List<Teacher>();
        public List<TeacherSubject> TeacherSubjects { get; set; } = new List<TeacherSubject>();
    }

    public interface IDataLoader
    {
        Task<GenerationData> LoadAsync(CancellationToken ct);
        bool TablesNoEmpty(GenerationData data);
    }

    public class DataLoader : IDataLoader
    {
        private readonly DbContextScheduler _context;

        public DataLoader(DbContextScheduler context)
        {
            _context = context;
        }

        public async Task<GenerationData> LoadAsync(CancellationToken ct)
        {
            List<Teacher> teachers = new()
            {
                new Teacher()
                {
                    Id = 0,
                    LastName = "Не назначен",
                    FirstName = "",
                    MiddleName = "",
                    HoursAkademMinInWeek = 0,
                    HoursAkademMaxInWeek = 0
                }
            };
            teachers.AddRange(await _context.Teachers.AsNoTracking().ToListAsync(ct));
            return new GenerationData
            {
                Specialties = await _context.Specialties.AsNoTracking().ToListAsync(ct),
                Courses = await _context.Courses.AsNoTracking().ToListAsync(ct),
                Subjects = await _context.Subjects.AsNoTracking().ToListAsync(ct),
                Curriculums = await _context.Curriculums.AsNoTracking().Include(c => c.Subject).Include(c => c.Specialty).Include(c => c.Course).ToListAsync(ct),
                Groups = await _context.Groups.AsNoTracking().ToListAsync(ct),
                Teachers = teachers,
                TeacherSubjects = await _context.TeacherSubjects.AsNoTracking().ToListAsync(ct)
            };
        }

        public bool TablesNoEmpty(GenerationData data)
        {
            if (data.Specialties.Any() && data.Courses.Any() && data.Subjects.Any()
                && data.Curriculums.Any() && data.Groups.Any() && data.Teachers.Count > 1
                && data.TeacherSubjects.Any())
            {
                return true;
            }
            else
                return false;
        }
    }
}
