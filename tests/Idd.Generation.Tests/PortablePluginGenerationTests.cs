using System.Text.Json;
using System.Text.RegularExpressions;
using Idd.Generation.Tests.Infrastructure;
using Xunit;
using YamlDotNet.RepresentationModel;

namespace Idd.Generation.Tests;

[Collection(GenerationCollection.Name)]
public sealed class PortablePluginGenerationTests(GenerationFixture fixture)
{
    [Theory]
    [InlineData("idd-intent", "IDD Intent", 21)]
    [InlineData("idd-factory", "IDD Factory", 5)]
    public void Package_MatchesPortableManifestAndCanonicalPayload(string pluginName, string displayName, int skillCount)
    {
        var root = Path.Combine(fixture.MarketplaceRoot, "plugins", "agent-plugins", pluginName);
        var codexRoot = Path.Combine(fixture.MarketplaceRoot, "plugins", "codex", pluginName);
        using var manifest = fixture.ReadJson(root, "plugin.json");
        var json = manifest.RootElement;
        Assert.Equal("https://agent-plugins.org/schemas/1.1.0/plugin.schema.json", json.GetProperty("$schema").GetString());
        Assert.Equal(pluginName, json.GetProperty("name").GetString());
        Assert.Equal(fixture.Version, json.GetProperty("version").GetString());
        Assert.Equal(displayName, json.GetProperty("displayName").GetString());
        Assert.Equal(new[] { "$schema", "author", "description", "displayName", "license", "name", "repository", "version" },
            json.EnumerateObject().Select(x => x.Name).Order(StringComparer.Ordinal).ToArray());
        fixture.AssertMissing(Path.Combine(root, ".codex-plugin"));
        fixture.AssertMissing(Path.Combine(root, ".claude-plugin"));
        fixture.AssertMissing(Path.Combine(root, "mcp.json"));
        fixture.AssertMissing(Path.Combine(root, "hooks.json"));

        var inventory = new SkillDescriptionReader().Read(
            Path.Combine(fixture.RepoRoot, "src", "canonical", "skills", "skill-descriptions.json"),
            new HashSet<string>(StringComparer.Ordinal) { "claude", "codex", "agent-plugins" });
        var skillsRoot = Path.Combine(root, "skills");
        Assert.Equal(skillCount, Directory.GetDirectories(skillsRoot).Length);

        // Skill content, binary assets and passive references must be identical across packages;
        // only host metadata may differ.
        string[] Payload(string directory) => Directory.GetFiles(directory, "*", SearchOption.AllDirectories)
            .Select(x => Path.GetRelativePath(directory, x).Replace('\\', '/'))
            .Where(x => !x.StartsWith(".codex-plugin/", StringComparison.Ordinal) &&
                        !x.EndsWith("/agents/openai.yaml", StringComparison.Ordinal) &&
                        x is not ("plugin.json" or "idd-plugin.json"))
            .Order(StringComparer.Ordinal).ToArray();
        var paths = Payload(root);
        Assert.Equal(Payload(codexRoot), paths);
        foreach (var path in paths)
        {
            var portable = Path.Combine(root, path);
            var codex = Path.Combine(codexRoot, path);
            if (!path.EndsWith("/SKILL.md", StringComparison.Ordinal))
            {
                Assert.Equal(File.ReadAllBytes(codex), File.ReadAllBytes(portable));
                continue;
            }

            var text = fixture.ReadText(portable);
            var codexText = fixture.ReadText(codex);
            var header = GenerationFixture.ReadFrontMatter(text);
            var codexHeader = GenerationFixture.ReadFrontMatter(codexText);
            Assert.Equal(GenerationFixture.NormalizeText(codexText)[codexHeader.Length..],
                GenerationFixture.NormalizeText(text)[header.Length..]);
            var yaml = new YamlStream();
            yaml.Load(new StringReader(header));
            var map = Assert.IsType<YamlMappingNode>(yaml.Documents[0].RootNode);
            var name = new DirectoryInfo(Path.GetDirectoryName(portable)!).Name;
            Assert.Matches(new Regex("^[a-z0-9]+(?:-[a-z0-9]+)*$"), name);
            Assert.InRange(name.Length, 1, 64);
            Assert.Equal(name, map.Children[new YamlScalarNode("name")].ToString());
            var description = map.Children[new YamlScalarNode("description")].ToString();
            Assert.Equal(inventory[name].Description, description);
            Assert.InRange(description.Length, 1, 1024);
            var metadata = Assert.IsType<YamlMappingNode>(map.Children[new YamlScalarNode("metadata")]);
            Assert.Equal(inventory[name].Invocation.ToString().ToLowerInvariant(), metadata.Children[new YamlScalarNode("idd.invocation")].ToString());
            Assert.Equal(inventory[name].Exposure.ToString().ToLowerInvariant(), metadata.Children[new YamlScalarNode("idd.exposure")].ToString());
            Assert.Equal(3, map.Children.Count);
        }

        using var iddMetadata = fixture.ReadJson(root, "idd-plugin.json");
        Assert.Equal("agent-plugins", iddMetadata.RootElement.GetProperty("platform").GetString());
        Assert.Equal(pluginName == "idd-factory" ? new[] { "idd-intent" } : [],
            iddMetadata.RootElement.GetProperty("dependencies").EnumerateArray().Select(x => x.GetString()).ToArray());
    }
}
