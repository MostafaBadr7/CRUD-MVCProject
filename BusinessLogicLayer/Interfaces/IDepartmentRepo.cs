using Demo.DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogicLayer.Interfaces
{
    public interface IDepartmentRepo
    {
            public IEnumerable<Department> GetAll(bool WithTracking = false);
            public Department? Get(int id);
            public int Update(Department department);
            public int Remove(Department department);
            public int Add(Department department);
         

    }
}
