using CRUD_API_Assignment8thoct.Models;

namespace CRUD_API_Assignment8thoct.Repository
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> GetAllEmployees();
        Employee GetEmployeeById(int id);
        Employee GetEmployeeByDep(string Department);
        void AddEmployee(Employee employee);
        void UpdateEmployee(Employee employee);
       void Patch(int id, string name, string ? email);
        void DeleteEmployee(int id);
       // bool Exists(int id);

    }
}
