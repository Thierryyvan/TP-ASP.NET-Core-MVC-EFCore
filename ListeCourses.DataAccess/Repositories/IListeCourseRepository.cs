using System;
using System.Collections.Generic;
using System.Text;
using ListeCourses.Models;

namespace ListeCourses.DataAccess.Repositories
{
    public interface IListeCourseRepository
    {
        IEnumerable<ListeCourse> GetAll();
        ListeCourse? GetById(int id);
        void Add(ListeCourse listeCourse);
        void Update(ListeCourse listeCourse);
        void Delete(int id);
    }
}
