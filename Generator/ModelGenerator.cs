using Microsoft.CodeAnalysis;

// Emits the model types into the consuming project's root namespace, read from the
// analyzer config (build_property.RootNamespace). Without that option it emits nothing.
[Generator]
public sealed class ModelGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var rootNamespace = context.AnalyzerConfigOptionsProvider.Select((options, _) =>
            options.GlobalOptions.TryGetValue("build_property.RootNamespace", out var value) ? value : null);

        context.RegisterSourceOutput(rootNamespace, (spc, ns) =>
        {
            if (string.IsNullOrEmpty(ns))
            {
                return;
            }

            spc.AddSource("Models.g.cs", $$"""
                #nullable enable
                namespace {{ns}};

                public sealed record Payload(System.Collections.Generic.IReadOnlyList<int>? Items);

                public sealed record Message(Payload Data);

                public static class Store
                {
                    public static System.Threading.Tasks.Task<Status> GetStatusAsync(int id) =>
                        System.Threading.Tasks.Task.FromResult(id == 0 ? Status.Done : Status.Pending);
                }
                """);
        });
    }
}
