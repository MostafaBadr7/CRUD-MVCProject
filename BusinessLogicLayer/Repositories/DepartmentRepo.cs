using Demo.BusinessLogicLayer.Interfaces;
using Demo.DataAccessLayer.Data.Contexts;
using Demo.DataAccessLayer.Models;
using IDepartmentRepo = Demo.BusinessLogicLayer.Interfaces.IDepartmentRepo;

namespace Demo.BusinessLogicLayer.Repositories
{
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly ApplicationDbContext _Context;
        public DepartmentRepo(ApplicationDbContext Context)
        {
            _Context = Context;
        }

        public IEnumerable<Department> GetAll(bool WithTracking = false)
        {
           return _Context.Departments.ToList();
        }
        public Department? Get(int id)
        {
            return _Context.Departments.Find(id);
        }

        public int Add(Department department)
        {
            _Context.Departments.Add(department);
            return _Context.SaveChanges();
        }

        public int Update(Department department)
        {
            var existing = _Context.Departments.Find(department.Id);
            if (existing == null) return 0;
            existing.Code = department.Code;
            existing.Name = department.Name;
            existing.Description = department.Description;
            return _Context.SaveChanges();
        }

        public int Remove(Department department)
        {
            _Context.Departments.Remove(department);
            return _Context.SaveChanges();
        }
    }
}
