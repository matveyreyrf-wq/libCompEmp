using Xunit;
using libCompEmp;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullScenario_CompanyAndEmployees_WorksEndToEnd()
    {
        using var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Integration Corp")!;
        var emp1 = repo.AddEmployee("Alice", company)!;
        var emp2 = repo.AddEmployee("Bob", company.Id)!;

        Assert.Equal(2, company.Employees.Count);
        Assert.Equal(1, emp1.Id);
        Assert.Equal(2, emp2.Id);

        var found = repo.GetEmployee(emp1.Id, company.Id);
        Assert.NotNull(found);
        Assert.Equal("Alice", found!.Name);

        repo.RemoveEmployee(emp1, company);
        Assert.Single(company.Employees);
    }

    [Fact]
    public void RemoveCompany_BreaksEmployeeLinks()
    {
        using var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("ToRemove")!;
        var emp = repo.AddEmployee("Temp", company)!;

        repo.RemoveCompany(company);

        Assert.Empty(ctx.Companies);
        Assert.Null(emp.Company);
        Assert.Equal(0, emp.CompanyId);
    }
}