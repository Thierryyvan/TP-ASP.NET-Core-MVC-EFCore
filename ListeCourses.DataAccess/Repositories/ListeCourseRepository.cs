using ListeCourses.DataAccess.Contexts;
using ListeCourses.Models;
using Microsoft.EntityFrameworkCore;

namespace ListeCourses.DataAccess.Repositories
{
    public class ListeCourseRepository : IListeCourseRepository
    {
        private readonly ListeCourseDbContext _context;

        public ListeCourseRepository(ListeCourseDbContext context)
        {
            _context = context;
        }

        public IEnumerable<ListeCourse> GetAll()
        {
            return _context.ListeCourses.ToList();
        }
        
        public ListeCourse? GetById(int id)
        {
            return _context.ListeCourses.FirstOrDefault(l => l.IdObjet == id);
        }

        public void Add(ListeCourse listeCourse)
        {
            _context.ListeCourses.Add(listeCourse);
            _context.SaveChanges();
        }

        public void Update(ListeCourse listeCourse)
        {
            _context.ListeCourses.Update(listeCourse);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var listeCourse = GetById(id);
            if (listeCourse != null)
            {
                _context.ListeCourses.Remove(listeCourse);
                _context.SaveChanges();
            }
        }
    }
}
