using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintCompanies(IEnumerable<Company> companies)
    {
        var list = companies.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("Компании отсутствуют.");
            return;
        }

        Console.WriteLine("=== Компании ===");
        foreach (var c in list)
        {
            Console.WriteLine($"ID: {c.Id} | Название: {c.Name} | Сотрудников: {c.Employees.Count}");
        }
    }

    public static void PrintEmployees(Company company)
    {
        if (company.Employees.Count == 0)
        {
            Console.WriteLine($"В компании \"{company.Name}\" нет сотрудников.");
            return;
        }

        Console.WriteLine($"=== Сотрудники компании \"{company.Name}\" ===");
        foreach (var e in company.Employees)
            Console.WriteLine($"ID: {e.Id} | Имя: {e.Name} | CompanyId: {e.CompanyId}");
    }
}