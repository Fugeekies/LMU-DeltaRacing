using DeltaRacing.Application.Abstractions;
using DeltaRacing.Domain.Entities;
using DeltaRacing.Infrastructure.Parsing;
using DeltaRacing.Presentation.Models;
using FluentAssertions;

namespace DeltaRacing.Architecture.Tests;

/// <summary>
/// Keeps the dependencies between the projects of src/ in the direction described in docs/architecture.md.
/// </summary>
[TestClass]
public sealed class LayerDependencyTests
{
    private const string Prefix = "DeltaRacing.";

    [TestMethod]
    public void Domain_depends_on_no_other_project_nor_package()
    {
        typeof(Session).Assembly.GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .Should().OnlyContain(name => name!.StartsWith("System.", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Application_depends_on_the_domain_only() =>
        ProjectReferences(typeof(ISessionRepository)).Should().BeSubsetOf(["Domain"]);

    [TestMethod]
    public void Infrastructure_never_depends_on_the_views() =>
        ProjectReferences(typeof(XmlResultParser)).Should().BeSubsetOf(["Domain", "Application"]);

    [TestMethod]
    public void Presentation_never_depends_on_the_user_interface() =>
        ProjectReferences(typeof(DisplayFormat)).Should().BeSubsetOf(["Domain", "Application", "Infrastructure"]);

    private static string[] ProjectReferences(Type type) =>
        type.Assembly.GetReferencedAssemblies()
            .Select(reference => reference.Name!)
            .Where(name => name.Contains(Prefix, StringComparison.Ordinal))
            .Select(name => name[(name.IndexOf(Prefix, StringComparison.Ordinal) + Prefix.Length)..])
            .ToArray();
}
