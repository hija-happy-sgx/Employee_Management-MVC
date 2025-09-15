using EmployeeManagement.Models;
using System.Text.Json;

namespace EmployeeManagement.Services
{
    public class EmployeeService
    {
        private readonly string _filePath = "employees.json";

        public List<EmployeeModel> GetAll()
        {
            if (!File.Exists(_filePath)) return new List<EmployeeModel>();
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<EmployeeModel>>(json) ?? new List<EmployeeModel>();
        }

        public void SaveAll(List<EmployeeModel> employees)
        {
            var json = JsonSerializer.Serialize(employees, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public void Add(EmployeeModel employee)
        {
            var employees = GetAll();
            employee.Id = employees.Count == 0 ? 1 : employees.Max(e => e.Id) + 1;
            employees.Add(employee);
            SaveAll(employees);
        }

        public void Update(EmployeeModel updated)
        {
            var employees = GetAll();
            var index = employees.FindIndex(e => e.Id == updated.Id);
            if (index != -1)
            {
                employees[index] = updated;
                SaveAll(employees);
            }
        }

        public void Delete(int id)
        {
            var employees = GetAll();
            var employee = employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                employees.Remove(employee);
                SaveAll(employees);
            }
        }

        public EmployeeModel? GetById(int id)
        {
            return GetAll().FirstOrDefault(e => e.Id == id);
        }
    }
}
