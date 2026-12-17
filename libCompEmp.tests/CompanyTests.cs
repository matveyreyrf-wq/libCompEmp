using Xunit;
using libCompEmp;

public class CompanyTests
{
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        using var ctx = new ApplicationContext();
        var repo = new Repository(ctx);

        var result = repo.AddCompany("Test");

        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesAndAddsToContext()
    {
        using var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Acme");

        Assert.NotNull(company);
        Assert.Equal("Acme", company!.Name);
        Assert.Single(ctx.Companies);
        Assert.Equal(1, company.Id);
    }

    [Fact]
    public void GetCompany_ByInvalidId_ReturnsNull()
    {
        using var ctx = new ApplicationContext();
        var repo = new Repository(ctx);

        Assert.Null(repo.GetCompany(999));
    }

    [Fact]
    public void RemoveCompany_RemovesFromContext()
    {
        using var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("ToDelete")!;
        repo.RemoveCompany(company);

        Assert.Empty(ctx.Companies);
    }
}