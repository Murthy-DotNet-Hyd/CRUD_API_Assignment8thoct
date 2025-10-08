using CRUD_API_Assignment8thoct.Models;

namespace CRUD_API_Assignment8thoct.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private static List<Employee> _employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Ravi", Department = "HR", MobileNumber = "1111111111", Email = "ravi@gmail.com" },
            new Employee { Id = 2, Name = "Priya", Department = "IT", MobileNumber = "2222222222", Email = "priya@gmail.com" },
            new Employee { Id = 3, Name = "Anil", Department = "Finance", MobileNumber = "3333333333", Email = "anil@gmail.com" }
        };

        public IEnumerable<Employee> GetAllEmployees() => _employees;

        public Employee GetEmployeeById(int id) =>
            _employees.FirstOrDefault(e => e.Id == id);

        public Employee GetEmployeeByDep(string department) =>
            _employees.FirstOrDefault(e => e.Department.Equals(department, StringComparison.OrdinalIgnoreCase));

        public void AddEmployee(Employee employee)
        {
            employee.Id = _employees.Max(e => e.Id) + 1;
            _employees.Add(employee);
        }

        public void UpdateEmployee(Employee employee)
        {
            var existing = GetEmployeeById(employee.Id);
            if (existing != null)
            {
                existing.Name = employee.Name;
                existing.Department = employee.Department;
                existing.MobileNumber = employee.MobileNumber;
                existing.Email = employee.Email;
            }
        }

        public void Patch(int id, string name, string? email)
        {
            var existing = GetEmployeeById(id);
            if (existing != null)
            {
                if (!string.IsNullOrEmpty(name))
                    existing.Name = name;
                if (!string.IsNullOrEmpty(email))
                    existing.Email = email;
            }
        }

        public void DeleteEmployee(int id)
        {
            var emp = GetEmployeeById(id);
            if (emp != null)
                _employees.Remove(emp);
        }
    }

}
