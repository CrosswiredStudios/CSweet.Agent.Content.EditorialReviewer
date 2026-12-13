using CSweet.Agent.SDK;
using CSweet.Agent.Content.EditorialReviewer;
using Microsoft.Extensions.Hosting;

if (args.Contains("--self-test", StringComparer.Ordinal))
{
    var manifest = await AgentManifestLoader.LoadAsync(Path.Combine(AppContext.BaseDirectory, "csweet-plugin.json"), default);
    var agent = new EditorialReviewer();
    if (manifest.Id != agent.AgentId || manifest.Version != agent.Version)
        throw new InvalidOperationException("Runtime and manifest disagree.");
    Console.WriteLine($"{manifest.Id} {manifest.Version} OK");
    return;
}
var builder = Host.CreateApplicationBuilder(args);
builder.AddCSweetAgent<EditorialReviewer>();
await builder.Build().RunAsync();
