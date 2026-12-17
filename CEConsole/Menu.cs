using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly ApplicationContext _context;
    private readonly Repository _repo;
    private readonly CEFactory _factory;

    public Menu(ApplicationContext context, Repository repo, CEFactory factory)
    {
        _context = context;
        _repo = repo;
        _factory = factory;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== Главное меню ===");
            Console.WriteLine("1. Компании");
            Console.WriteLine("2. Сотрудники");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистить все данные");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": CompaniesSubMenu(); break;
                case "2": EmployeesSubMenu(); break;
                case "3": ViewUtils.PrintCompanies(_repo.GetCompanies()); break;
                case "4":
                    _context.Companies.Clear();
                    Console.WriteLine("Все данные очищены.");
                    break;
                case "0": return;
                default: Console.WriteLine("Неверный выбор."); break;
            }
        }
    }

    private void CompaniesSubMenu()
    {
        Console.WriteLine("\n--- Компании ---");
        Console.WriteLine("1. Добавить компанию");
        Console.WriteLine("2. Показать все компании");
        Console.WriteLine("3. Удалить компанию");
        Console.WriteLine("0. Назад");
        Console.Write("Выбор: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                var name = ConsoleInput.ReadNonEmptyString("Название компании: ");
                _repo.AddCompany(name);
                Console.WriteLine("Компания добавлена.");
                break;
            case "2":
                ViewUtils.PrintCompanies(_repo.GetCompanies());
                break;
            case "3":
                var id = ConsoleInput.ReadInt("ID компании для удаления: ");
                var company = _repo.GetCompany(id);
                if (company is null) Console.WriteLine("Компания не найдена.");
                else { _repo.RemoveCompany(company); Console.WriteLine("Компания удалена."); }
                break;
            case "0": return;
        }
    }

    private void EmployeesSubMenu()
    {
        Console.WriteLine("\n--- Сотрудники ---");
        Console.WriteLine("1. Добавить сотрудника в компанию");
        Console.WriteLine("2. Показать сотрудников компании");
        Console.WriteLine("0. Назад");
        Console.Write("Выбор: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                var companyId = ConsoleInput.ReadInt("ID компании: ");
                var company = _repo.GetCompany(companyId);
                if (company is null) { Console.WriteLine("Компания не найдена."); break; }
                var empName = ConsoleInput.ReadNonEmptyString("Имя сотрудника: ");
                _repo.AddEmployee(empName, company);
                Console.WriteLine("Сотрудник добавлен.");
                break;
            case "2":
                var cid = ConsoleInput.ReadInt("ID компании: ");
                var c = _repo.GetCompany(cid);
                if (c is null) Console.WriteLine("Компания не найдена.");
                else ViewUtils.PrintEmployees(c);
                break;
            case "0": return;
        }
    }
}