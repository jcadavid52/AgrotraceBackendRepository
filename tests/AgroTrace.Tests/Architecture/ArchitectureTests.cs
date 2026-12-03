using System.Reflection;
using AgroTrace.Api.Controllers;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Repositories;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using NetArchTest.Rules;
using Shouldly;

namespace AgroTrace.Tests.Architecture;

public sealed class ArchitectureTests
{
    private static readonly Assembly DomainAssembly = typeof(IClock).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(AgroTrace.Application.DependencyInjection).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(AgroTrace.Infrastructure.DependencyInjection).Assembly;
    private static readonly Assembly ApiAssembly = typeof(SamplesController).Assembly;

    [Fact]
    public void Domain_DoesNotDependOnOuterLayersOrFrameworks()
    {
        var result = Types.InAssembly(DomainAssembly)
            .Should()
            .NotHaveDependencyOnAny(
                "AgroTrace.Application",
                "AgroTrace.Infrastructure",
                "AgroTrace.Api",
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore",
                "MediatR")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FormatFailures(result));
    }

    [Fact]
    public void Application_DoesNotDependOnInfrastructureOrFrameworks()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .Should()
            .NotHaveDependencyOnAny(
                "AgroTrace.Infrastructure",
                "AgroTrace.Api",
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FormatFailures(result));
    }

    [Fact]
    public void Infrastructure_DoesNotDependOnApiOrAspNetCore()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .Should()
            .NotHaveDependencyOnAny("AgroTrace.Api", "Microsoft.AspNetCore")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FormatFailures(result));
    }

    [Fact]
    public void Repositories_AreDefinedAsInterfacesInDomain()
    {
        var result = Types.InAssembly(DomainAssembly)
            .That()
            .ResideInNamespace("AgroTrace.Domain.Repositories")
            .Should()
            .BeInterfaces()
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FormatFailures(result));
    }

    [Fact]
    public void RepositoryImplementations_ResideInInfrastructure()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .ImplementInterface(typeof(IUnitOfWork))
            .Should()
            .ResideInNamespace("AgroTrace.Infrastructure")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FormatFailures(result));
    }

    [Fact]
    public void Handlers_AreSealedAndNamedAsHandler()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ResideInNamespace("AgroTrace.Application.Features")
            .And()
            .ImplementInterface(typeof(IRequestHandler<,>))
            .Should()
            .HaveNameEndingWith("Handler")
            .And()
            .BeSealed()
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FormatFailures(result));
    }

    [Fact]
    public void Controllers_InheritControllerBaseAndAreNamedAsController()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace("AgroTrace.Api.Controllers")
            .Should()
            .Inherit(typeof(ControllerBase))
            .And()
            .HaveNameEndingWith("Controller")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FormatFailures(result));
    }

    [Fact]
    public void Controllers_DoNotDependOnInfrastructure()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace("AgroTrace.Api.Controllers")
            .Should()
            .NotHaveDependencyOn("AgroTrace.Infrastructure")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FormatFailures(result));
    }

    private static string FormatFailures(TestResult result) =>
        "Violaciones: " + string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>());
}
