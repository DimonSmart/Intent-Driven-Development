using System.Text.Json;
using System.Text.Json.Nodes;

internal sealed class AgentPluginsPlatformAdapter : PlatformPluginBuilder
{
    public override string Platform => "agent-plugins";
    protected override string ManifestDirectory => "";
    protected override string ManifestFileName => "plugin.json";

    // Agent Plugins standardizes a package, not its marketplace.
    public override GeneratedFile? BuildMarketplaceFile(PluginManifest manifest, string version) => null;

    protected override string BuildPluginManifest(
        AdapterConfig adapter, string pluginName, PluginDefinition plugin, string version)
    {
        var manifest = new JsonObject
        {
            ["$schema"] = "https://agent-plugins.org/schemas/1.1.0/plugin.schema.json",
            ["name"] = pluginName,
            ["version"] = version,
            ["displayName"] = DisplayName(pluginName),
            ["description"] = plugin.Description,
            ["author"] = new JsonObject { ["name"] = AuthorName },
            ["repository"] = RepositoryUrl,
            ["license"] = "MIT"
        };
        return manifest.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + "\n";
    }

    protected override string BuildSkillFrontMatter(
        string skillName, SkillDescription skillDescription, AdapterConfig adapter,
        IReadOnlyList<RoleDefinition> roles) =>
        YamlFrontMatterWriter.BuildPortableSkillFrontMatter(skillName, skillDescription);
}
