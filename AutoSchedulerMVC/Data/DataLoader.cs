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
            return new GenerationData
            {
                Specialties = await _context.Specialties.AsNoTracking().ToListAsync(ct),
                Courses = await _context.Courses.AsNoTracking().ToListAsync(ct),
                Subjects = await _context.Subjects.AsNoTracking().ToListAsync(ct),
                Curriculums = await _context.Curriculums.AsNoTracking().Include(c => c.Subject).Include(c=>c.Specialty).Include(c=>c.Course).ToListAsync(ct),
                Groups = await _context.Groups.AsNoTracking().ToListAsync(ct),
                Teachers = await _context.Teachers.AsNoTracking().ToListAsync(ct),
                TeacherSubjects = await _context.TeacherSubjects.AsNoTracking().ToListAsync(ct)
            };
        }
    }
}
