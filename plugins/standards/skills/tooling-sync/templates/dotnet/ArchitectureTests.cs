// Template: the reference rules of skills/dotnet/references/architecture.md as tests.
// Library: TngTech.ArchUnitNET 0.13.5 with TngTech.ArchUnitNET.xUnit 0.13.5 (xUnit v2) or
// TngTech.ArchUnitNET.xUnitV3 0.13.5 (xUnit v3), checked on the NuGet API on 2026-12-16.
// Chosen as the most used maintained library: NetArchTest.Rules has more downloads but its
// last release is 1.3.2 from 2021-05-23; ArchUnitNET released 0.13.5 on 2026-10-26.
// Copy to tests/<Product>.ArchitectureTests/, rename "Product", list every project's marker
// type, module and gateway (remove optional projects and their rules when absent), and Skip the rules a repo does not meet yet (architecture.md, step 2).
using ArchUnitNET.Domain;
using ArchUnitNET.Fluent.Syntax.Elements.Types;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace Product.ArchitectureTests;

public class ArchitectureTests
{
    private const string Hosts = @"^Product\.(WebAPI|Worker)(\..+)?$";

    // Modules stand alone (their own ports and DTOs); gateways implement a port Application declares.
    private const string Modules = @"^Product\.AI(\..+)?$";

    private const string Gateways = @"^Product\.Gateways\.[^.]+(\..+)?$";

    // The root namespaces of the repo's persistence packages (its database driver or mapper), e.g. @"^Vendor\.Driver(\..+)?$".
    // Matches nothing until set.
    private const string PersistencePackages = "^$";

    // Set to the root namespaces of the selected broker SDK(s); not transport-agnostic abstractions.
    private const string BrokerPackages = "^$";

    private static readonly Architecture s_architecture = new ArchLoader()
        .LoadAssemblies(
            typeof(Product.Domain.Models.Order).Assembly,
            typeof(Product.Application.ServiceCollectionExtensions).Assembly,
            typeof(Product.Persistence.ServiceCollectionExtensions).Assembly,
            typeof(Product.Messaging.ServiceCollectionExtensions).Assembly,
            typeof(Product.AI.ServiceCollectionExtensions).Assembly,
            typeof(Product.Gateways.Alpha.ServiceCollectionExtensions).Assembly,
            typeof(Product.WebAPI.Orders.OrderEndpoints).Assembly)
        .Build();

    private static readonly IObjectProvider<IType> s_domain = Layer(@"^Product\.Domain(\..+)?$", "Domain");

    private static readonly IObjectProvider<IType> s_application = Layer(@"^Product\.Application(\..+)?$", "Application");

    private static readonly IObjectProvider<IType> s_persistence = Layer(@"^Product\.Persistence(\..+)?$", "Persistence");

    private static readonly IObjectProvider<IType> s_messaging = Layer(@"^Product\.Messaging(\..+)?$", "Messaging");

    private static readonly IObjectProvider<IType> s_modules = Layer(Modules, "Modules");

    private static readonly IObjectProvider<IType> s_gateways = Layer(Gateways, "Gateways");

    private static readonly IObjectProvider<IType> s_hosts = Layer(Hosts, "Hosts");

    private static readonly IObjectProvider<IType> s_persistencePackages = Layer(PersistencePackages, "Persistence packages");

    private static readonly IObjectProvider<IType> s_brokerPackages = Layer(BrokerPackages, "Broker packages");

    public static TheoryData<string> ModuleNames { get; } = new("AI");

    public static TheoryData<string> GatewayNames { get; } = new("Gateways.Alpha");

    [Fact]
    public void Domain_AnyType_DependsOnNothingOfTheSolutionNorPersistence()
    {
        var rule = Types().That().Are(s_domain).Should().NotDependOnAny(s_application)
            .AndShould().NotDependOnAny(s_persistence)
            .AndShould().NotDependOnAny(s_messaging)
            .AndShould().NotDependOnAny(s_modules)
            .AndShould().NotDependOnAny(s_gateways)
            .AndShould().NotDependOnAny(s_hosts)
            .AndShould().NotDependOnAny(s_persistencePackages);

        rule.Check(s_architecture);
    }

    [Fact]
    public void Application_AnyType_DependsOnlyOnDomain()
    {
        var rule = Types().That().Are(s_application).Should().NotDependOnAny(s_persistence)
            .AndShould().NotDependOnAny(s_messaging)
            .AndShould().NotDependOnAny(s_modules)
            .AndShould().NotDependOnAny(s_gateways)
            .AndShould().NotDependOnAny(s_hosts)
            .AndShould().NotDependOnAny(s_persistencePackages);

        rule.Check(s_architecture);
    }

    [Fact]
    public void Modules_AnyType_DependOnlyOnDomain()
    {
        var rule = Types().That().Are(s_modules).Should().NotDependOnAny(s_application)
            .AndShould().NotDependOnAny(s_persistence)
            .AndShould().NotDependOnAny(s_messaging)
            .AndShould().NotDependOnAny(s_gateways)
            .AndShould().NotDependOnAny(s_hosts);

        rule.Check(s_architecture);
    }

    [Fact]
    public void Gateways_AnyType_DependOnlyOnApplicationAndDomain()
    {
        var rule = Types().That().Are(s_gateways).Should().NotDependOnAny(s_persistence)
            .AndShould().NotDependOnAny(s_messaging)
            .AndShould().NotDependOnAny(s_modules)
            .AndShould().NotDependOnAny(s_hosts)
            .AndShould().NotDependOnAny(s_persistencePackages);

        rule.Check(s_architecture);
    }

    [Fact]
    public void Persistence_AnyType_DependsOnlyOnApplicationAndDomain()
    {
        var rule = Types().That().Are(s_persistence).Should().NotDependOnAny(s_messaging)
            .AndShould().NotDependOnAny(s_modules)
            .AndShould().NotDependOnAny(s_gateways)
            .AndShould().NotDependOnAny(s_hosts);

        rule.Check(s_architecture);
    }

    [Fact]
    public void Messaging_AnyType_DependsOnlyOnApplicationAndDomain()
    {
        var rule = Types().That().Are(s_messaging).Should().NotDependOnAny(s_persistence)
            .AndShould().NotDependOnAny(s_modules)
            .AndShould().NotDependOnAny(s_gateways)
            .AndShould().NotDependOnAny(s_hosts)
            .AndShould().NotDependOnAny(s_persistencePackages);

        rule.Check(s_architecture);
    }

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Module_AnyType_DoesNotDependOnAnotherModule(string module)
    {
        var own = $@"^Product\.{module.Replace(".", @"\.", StringComparison.Ordinal)}(\..+)?$";
        var others = Types().That().Are(s_modules).And().DoNotResideInNamespaceMatching(own).As("Other modules");
        var rule = Types().That().ResideInNamespaceMatching(own).Should().NotDependOnAny(others);

        rule.Check(s_architecture);
    }

    [Theory]
    [MemberData(nameof(GatewayNames))]
    public void Gateway_AnyType_DoesNotDependOnAnotherGateway(string gateway)
    {
        var own = $@"^Product\.{gateway.Replace(".", @"\.", StringComparison.Ordinal)}(\..+)?$";
        var others = Types().That().Are(s_gateways).And().DoNotResideInNamespaceMatching(own).As("Other gateways");
        var rule = Types().That().ResideInNamespaceMatching(own).Should().NotDependOnAny(others);

        rule.Check(s_architecture);
    }

    [Fact]
    public void Core_AnyType_DoesNotDependOnBrokerPackages()
    {
        var rule = Types().That().Are(s_domain).Or().Are(s_application).Or().Are(s_persistence)
            .Should().NotDependOnAny(s_brokerPackages);

        rule.Check(s_architecture);
    }

    [Fact]
    public void MessagingContracts_AnyType_NameSaysCommandOrEvent()
    {
        // A command goes point-to-point to one consumer, an event to every subscriber: the name says which.
        var commands = Types().That().ResideInNamespaceMatching(@"^Product\.Messaging\.Contracts\.Commands$")
            .Should().HaveNameEndingWith("Command").AndShould().NotHaveNameEndingWith("Event");
        var events = Types().That().ResideInNamespaceMatching(@"^Product\.Messaging\.Contracts\.Events$")
            .Should().HaveNameEndingWith("Event").AndShould().NotHaveNameEndingWith("Command");

        commands.Check(s_architecture);
        events.Check(s_architecture);
    }

    [Fact]
    public void TransportTypes_InCore_DoNotExist()
    {
        // Messaging, modules and gateways keep their own types (a module's *Input, the provider's *Request in a gateway are fine);
        // the rule covers the core projects.
        var rule = Types().That().Are(s_domain).Or().Are(s_application).Or().Are(s_persistence)
            .Should().NotHaveNameEndingWith("Request")
            .AndShould().NotHaveNameEndingWith("Response")
            .AndShould().NotHaveNameEndingWith("Input")
            .AndShould().NotHaveNameEndingWith("Payload");

        rule.Check(s_architecture);
    }

    private static GivenTypesConjunctionWithDescription Layer(string pattern, string name)
    {
        return Types(true).That().ResideInNamespaceMatching(pattern).As(name);
    }
}
