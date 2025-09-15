using System.Text.Json;
using EmployeeManagement.Models;

public class JsonFileHelper
{
    private readonly string _filePath;

    public JsonFileHelper(string filePath)
    {
        _filePath = filePath;
    }

    public List<EmployeeModel> ReadEmployees()
    {
        if (!System.IO.File.Exists(_filePath))
        {
            var emptyList = new List<EmployeeModel>();
            SaveEmployees(emptyList);
            return emptyList;
        }

        var json = System.IO.File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<EmployeeModel>>(json) ?? new List<EmployeeModel>();
    }

    public void SaveEmployees(List<EmployeeModel> employees)
    {
        var json = JsonSerializer.Serialize(employees, new JsonSerializerOptions { WriteIndented = true });
        System.IO.File.WriteAllText(_filePath, json);
    }
}
