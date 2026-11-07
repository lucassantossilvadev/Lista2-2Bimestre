using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private static List<Teacher> _teachers = new List<Teacher>();
        private static int _nextId = 1;

        public void AddTeacher(Teacher teacher)
        {
            teacher.Id = _nextId++;
            _teachers.Add(teacher);
        }

        public void UpdateTeacher(Teacher teacher)
        {
            var existing = GetTeacherById(teacher.Id);
            _teachers.Remove(existing);
            _teachers.Add(teacher);
        }

        public void DeleteTeacher(int id)
        {
            var existing = GetTeacherById(id);
            _teachers.Remove(existing);
        }

        public Teacher GetTeacherById(int id)
        {
            return _teachers.FirstOrDefault(t => t.Id == id);
        }

        public List<Teacher> GetAllTeachers()
        {
            return _teachers.OrderBy(t => t.Id).ToList();
        }
    }
}