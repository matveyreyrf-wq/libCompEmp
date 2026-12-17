using Xunit;
using libCompEmp;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_ByCompanyObject_AddsToCompany()
    {
        using var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Acme")!;
        var emp = repo.AddEmployee("John", company);

        Assert.NotNull(emp);
        Assert.Equal("John", emp!.Name);
        Assert.Equal(1, emp.Id);
        Assert.Single(company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_AddsToCompany()
    {
        using var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Acme")!;
        var emp = repo.AddEmployee("Jane", company.Id);

        Assert.NotNull(emp);
        Assert.Equal(company.Id, emp!.CompanyId);
    }

    [Fact]
    public void GetEmployee_ByInvalidIds_ReturnsNull()
    {
        using var ctx = new ApplicationContext();
        var repo = new Repository(ctx);

        Assert.Null(repo.GetEmployee(99, 99));
    }
}