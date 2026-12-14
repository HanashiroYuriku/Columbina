using System.Reflection;
using Columbina.Application;
using Columbina.Domain.Common;
using NetArchTest.Rules;

namespace Columbina.ArchitectureTests;

// Dependency direction: API -> Application + Infrastructure, Infrastructure -> Application, Application -> Domain
public class LayerDependencyTests
{
    private const string DomainNamespace = "Columbina.Domain";
    private const string ApplicationNamespace = "Columbina.Application";
    private const string InfrastructureNamespace = "Columbina.Infrastructure";
    private const string ApiNamespace = "Columbina.Api";

    private static readonly Assembly _domain = typeof(BaseEntity).Assembly;
    private static readonly Assembly _application = typeof(DependencyInjection).Assembly;
    private static readonly Assembly _infrastructure = typeof(Infrastructure.DependencyInjection).Assembly;
    private static readonly Assembly _api = typeof(Program).Assembly;

    [Fact]
    public void Domain_DependsOnNoOtherLayerOrFramework()
    {
        var result = Types.InAssembly(_domain)
            .ShouldNot()
            .HaveDependencyOnAny(
                ApplicationNamespace,
                InfrastructureNamespace,
                ApiNamespace,
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore")
            .GetResult();

        AssertSuccessful(result);
    }

    [Fact]
    public void Application_DoesNotDependOnInfrastructureOrApi()
    {
        var result = Types.InAssembly(_application)
            .ShouldNot()
            .HaveDependencyOnAny(
                InfrastructureNamespace,
                ApiNamespace,
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore")
            .GetResult();

        AssertSuccessful(result);
    }

    [Fact]
    public void Infrastructure_DoesNotDependOnApi()
    {
        var result = Types.InAssembly(_infrastructure)
            .ShouldNot()
            .HaveDependencyOn(ApiNamespace)
            .GetResult();

        AssertSuccessful(result);
    }

    public static TheoryData<string, string> LayerNamespaces => new()
    {
        { DomainNamespace, _domain.GetName().Name! },
        { ApplicationNamespace, _application.GetName().Name! },
        { InfrastructureNamespace, _infrastructure.GetName().Name! },
        { ApiNamespace, _api.GetName().Name! },
    };

    // The rules above match on namespaces: if a constant drifts from the real namespace they would pass silently
    [Theory]
    [MemberData(nameof(LayerNamespaces))]
    public void LayerNamespace_MatchesItsAssembly(string expectedNamespace, string assemblyName)
    {
        var namespaces = Assembly.Load(assemblyName).GetTypes()
            .Where(t => t.IsPublic && t.Namespace is not null)
            .Select(t => t.Namespace!)
            .Distinct()
            .ToList();

        Assert.NotEmpty(namespaces);
        Assert.All(namespaces, ns => Assert.StartsWith(expectedNamespace, ns, StringComparison.Ordinal));
    }

    private static void AssertSuccessful(NetArchTest.Rules.TestResult result)
    {
        Assert.True(result.IsSuccessful,
            "Types breaking the rule: " + string.Join(", ", result.FailingTypeNames ?? []));
    }
}
