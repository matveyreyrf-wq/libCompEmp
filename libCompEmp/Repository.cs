namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;
    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public Company? AddCompany(string companyName)
    {
        return _factory?.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companieslist)
    {
        if (companieslist is null)
            throw new ArgumentException("List cannot be null.", nameof(companieslist));

        Context.Companies.Clear();
        foreach (var c in companieslist)
            Context.Companies.Add(c);

        return Context.Companies.Count;
    }

    public Company? UpdateCompany(Company company)
    {
        if (company is null)
            throw new ArgumentException("Company cannot be null.", nameof(company));
        if (string.IsNullOrWhiteSpace(company.Name))
            throw new ArgumentException("Company name cannot be empty.", nameof(company));

        var existing = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (existing is null) return null;

        existing.Name = company.Name;
        return existing;
    }

    public void RemoveCompany(Company company)
    {
        if (company is null) return;

        foreach (var emp in company.Employees.ToList())
        {
            emp.Company = null;
            emp.CompanyId = 0;
        }
        company.Employees.Clear();
        Context.Companies.Remove(company);
    }

    public IEnumerable<Company> GetCompanies() => Context.Companies;
    public Company? GetCompany(int id) => Context.Companies.FirstOrDefault(c => c.Id == id);

    public Employee? AddEmployee(string employeeName, Company company)
    {
        return _factory?.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        return _factory?.CreateEmployee(employeeName, companyId);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (emplist is null)
            throw new ArgumentException("Employee list cannot be null.", nameof(emplist));
        if (company is null)
            throw new ArgumentException("Company cannot be null.", nameof(company));

        foreach (var emp in emplist)
        {
            emp.Company = company;
            emp.CompanyId = company.Id;
            company.Employees.Add(emp);
        }
        return emplist.Count;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (employee is null || company is null) return null;

        var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing is null) return null;

        existing.Name = employee.Name;
        return existing;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee is null || company is null) return;

        company.Employees.Remove(employee);
        employee.Company = null;
        employee.CompanyId = 0;
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        return company?.Employees ?? Enumerable.Empty<Employee>();
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        var company = GetCompany(companyId);
        return company?.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}