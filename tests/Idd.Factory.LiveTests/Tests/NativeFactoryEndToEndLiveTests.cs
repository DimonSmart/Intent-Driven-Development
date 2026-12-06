using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Idd.Factory.Report;
using Xunit;

namespace Idd.Factory.LiveTests.Tests;

public sealed partial class NativeFactoryEndToEndLiveTests
{
    [LiveFactoryEvalFact]
    [Trait("Category", "LiveFactoryEval")]
    public Task Factory_UsesNativeAgentsAndCompletesTwoStepCatalog() =>
        RunFactoryEvaluationAsync(unavailableWorkerModel: false);

    [LiveFactoryEvalFact]
    [Trait("Category", "LiveFactoryEval")]
    public Task Factory_BlocksWhenConfiguredWorkerModelIsUnavailable() =>
        RunFactoryEvaluationAsync(unavailableWorkerModel: true);

    [LiveFactoryEvalFact]
    [Trait("Category", "LiveFactoryEval")]
    public Task Factory_ReplansAfterFinalVerificationFailure() =>
        RunFactoryEvaluationAsync(unavailableWorkerModel: false, verificationRecovery: true);

    private async Task RunFactoryEvaluationAsync(bool unavailableWorkerModel, bool verificationRecovery = false)
    {
        var repo = FindRepositoryRoot();
        var startedAtUtc = DateTimeOffset.UtcNow;
        var generatedRunId = $"{startedAtUtc:yyyyMMdd-HHmmssfff}-{Guid.NewGuid():N}";
        var configuredArtifactRoot = Environment.GetEnvironmentVariable("IDD_FACTORY_EVAL_ARTIFACT_DIR");
        var artifactRoot = string.IsNullOrWhiteSpace(configuredArtifactRoot)
            ? Path.Combine(repo, "artifacts", "factory-evals", generatedRunId)
            : Path.GetFullPath(configuredArtifactRoot);
        if (unavailableWorkerModel)
            artifactRoot = Path.Combine(artifactRoot, "model-unavailable");
        if (verificationRecovery)
            artifactRoot = Path.Combine(artifactRoot, "verification-recovery");
        var runId = Path.GetFileName(Path.TrimEndingDirectorySeparator(artifactRoot));
        Directory.CreateDirectory(artifactRoot);

        var caseRoot = Path.Combine(repo, "tests", "Idd.Factory.LiveTests", "Cases", "TwoStepCatalog");
        var configuredTempRoot = Environment.GetEnvironmentVariable("IDD_FACTORY_EVAL_TEMP_ROOT");
        var tempRoot = string.IsNullOrWhiteSpace(configuredTempRoot)
            ? Path.Combine(Path.GetTempPath(), "idd-factory-native-eval", Guid.NewGuid().ToString("N"))
            : Path.GetFullPath(configuredTempRoot);
        if (unavailableWorkerModel)
            tempRoot = Path.Combine(tempRoot, "model-unavailable");
        if (verificationRecovery)
            tempRoot = Path.Combine(tempRoot, "verification-recovery");
        var preserveTempRoot = string.Equals(
            Environment.GetEnvironmentVariable("IDD_FACTORY_EVAL_KEEP_TEMP"),
            "1",
            StringComparison.Ordinal);
        var workspace = Path.Combine(tempRoot, "workspace");
        var marketplace = Path.Combine(tempRoot, "marketplace");
        var codexHome = Path.Combine(tempRoot, "codex-home");
        var lastMessage = Path.Combine(tempRoot, "last-message.json");
        var settings = LiveEvalSettings.Resolve(
            repo,
            Environment.GetEnvironmentVariable("IDD_FACTORY_EVAL_MODEL"),
            Environment.GetEnvironmentVariable("IDD_FACTORY_EVAL_REASONING_EFFORT"),
            Environment.GetEnvironmentVariable("IDD_FACTORY_EVAL_MODEL_SOURCE"),
            Environment.GetEnvironmentVariable("IDD_FACTORY_EVAL_REASONING_EFFORT_SOURCE"),
            profileEnvironment: Environment.GetEnvironmentVariable);
        const string unavailableModel = "idd-eval-removed-worker-model";
        if (unavailableWorkerModel)
        {
            var mappings = settings.ExecutionProfiles.ToDictionary(mapping => mapping.Key, mapping => mapping.Value);
            mappings["standard"] = new WorkerExecutionSettings(unavailableModel, settings.ExecutionProfiles["standard"].ReasoningEffort);
            settings = settings with { ExecutionProfiles = mappings };
        }
        var model = settings.Model;
        var reasoning = settings.ReasoningEffort;
        var timeoutMinutes =
            int.TryParse(Environment.GetEnvironmentVariable("IDD_FACTORY_EVAL_TIMEOUT_MINUTES"), out var configuredTimeout)
                ? configuredTimeout
                : 20;
        Exception? failure = null;

        try
        {
            Console.WriteLine($"Live-eval model: {model} ({settings.ModelSource})");
            Console.WriteLine($"Live-eval reasoning effort: {reasoning} ({settings.ReasoningEffortSource})");
            foreach (var mapping in settings.ExecutionProfiles)
                Console.WriteLine($"Worker {mapping.Key}: model={mapping.Value.Model}, reasoning={mapping.Value.ReasoningEffort}");
            CopyDirectory(Path.Combine(caseRoot, "Template"), workspace);
            ConfigureExecutionPolicy(workspace, settings.ExecutionProfiles);
            if (verificationRecovery)
            {
                CopyDirectory(Path.Combine(repo, "tests", "Idd.Factory.LiveTests", "Cases", "VerificationRecovery", "Gate"),
                    Path.Combine(workspace, "tools", "RecoveryGate"));
                var policyPath = Path.Combine(workspace, ".idd", "verification.yaml");
                var policy = (await File.ReadAllTextAsync(policyPath)).ReplaceLineEndings("\n")
                    .Replace("checks:\n", "checks:\n  recovery-gate:\n    run: dotnet run --project tools/RecoveryGate/RecoveryGate.csproj --no-restore -- .idd/factory/current/verification-failure.md\n\n", StringComparison.Ordinal)
                    .Replace("final:\n  use:\n", "final:\n  use:\n    - recovery-gate\n", StringComparison.Ordinal);
                await File.WriteAllTextAsync(policyPath, policy);
            }
            var initialPolicy = await File.ReadAllTextAsync(Path.Combine(workspace, ".idd", "execution.yaml"));
            var initialCatalog = await File.ReadAllTextAsync(Path.Combine(workspace, "src", "MiniCatalog", "Catalog.cs"));
            PrepareCodexHome(codexHome, workspace);

            await RunAsync(
                "dotnet",
                ["build", "tools/generate/Generate.csproj", "--nologo"],
                repo,
                null,
                null,
                artifactRoot,
                "06-generator-build");

            var generator = Path.Combine(repo, "tools", "generate", "bin", "Debug", "net10.0", "Generate.dll");
            var generationArguments = new List<string>
            {
                "exec", generator, "--version", "0.0.0-live", "--output", marketplace
            };
            await RunAsync(
                "dotnet",
                generationArguments,
                repo,
                null,
                null,
                artifactRoot,
                "07-generate-marketplace");

            var generatedFactory = Path.Combine(marketplace, "plugins", "codex", "idd-factory");
            Assert.False(Directory.Exists(Path.Combine(generatedFactory, "runtime")));
            Assert.False(File.Exists(Path.Combine(generatedFactory, ".mcp.json")));

            // Factory uses the generated internal Skills, not project custom agents.
            foreach (var role in new[] { "root", "planner", "worker" })
                Assert.True(File.Exists(Path.Combine(generatedFactory, "skills",
                    "idd-internal-factory-" + role, "SKILL.md")));
            Assert.False(Directory.Exists(Path.Combine(generatedFactory, "agents")));
            await InitializeGitRepositoryAsync(workspace, artifactRoot);
            await VerifyGitBaselineAsync(workspace, artifactRoot);
            await RunAsync("dotnet", ["restore", "MiniCatalog.sln", "--nologo"],
                workspace, null, null, artifactRoot, "05-workspace-restore");
            if (verificationRecovery)
                await RunAsync("dotnet", ["restore", "tools/RecoveryGate/RecoveryGate.csproj", "--nologo"],
                    workspace, null, null, artifactRoot, "05-recovery-gate-restore");

            var env = new Dictionary<string, string?> { ["CODEX_HOME"] = codexHome };
            var codex = Environment.GetEnvironmentVariable("IDD_FACTORY_EVAL_CODEX") ?? "codex";
            await RunAsync(
                codex,
                ["plugin", "marketplace", "add", marketplace, "--json"],
                repo,
                env,
                null,
                artifactRoot,
                "08-codex-marketplace-add");

            await RunAsync(
                codex,
                ["plugin", "add", "idd-factory@intent-driven-development", "--json"],
                repo,
                env,
                null,
                artifactRoot,
                "09-codex-plugin-add");

            var task = await File.ReadAllTextAsync(Path.Combine(caseRoot,
                unavailableWorkerModel ? "task-model-unavailable.md" : "task.md"));
            if (verificationRecovery)
                task += "\n\n" + await File.ReadAllTextAsync(Path.Combine(repo, "tests", "Idd.Factory.LiveTests", "Cases", "VerificationRecovery", "task.md"));
            var schema = await File.ReadAllTextAsync(Path.Combine(caseRoot, "final-response.schema.json"));
            var prompt = task + "\n\nReturn only JSON matching this schema:\n" + schema;

            var result = await RunAsync(
                codex,
                [
                    "exec", "--json", "--ignore-rules",
                    "--enable", "multi_agent", "--enable", "multi_agent_v2",
                    "--enable", "plugins", "--disable", "remote_plugin",
                    "-c", "agents.max_depth=2",
                    "-c", "agents.max_threads=10",
                    "-c", "approval_policy=never",
                    "-c", $"model_reasoning_effort={reasoning}",
                    "--model", model,
                    "--sandbox", "danger-full-access",
                    "--cd", workspace,
                    "--output-last-message", lastMessage,
                    "-"
                ],
                workspace,
                env,
                prompt,
                artifactRoot,
                "10-codex-exec",
                timeout: TimeSpan.FromMinutes(timeoutMinutes));

            await File.WriteAllTextAsync(Path.Combine(artifactRoot, "codex-trace.jsonl"), result.Stdout);
            await File.WriteAllTextAsync(Path.Combine(artifactRoot, "codex-stderr.log"), result.Stderr);
            if (File.Exists(lastMessage))
                File.Copy(lastMessage, Path.Combine(artifactRoot, "last-message.json"), overwrite: true);

            var traceItems = ParseTraceItems(result.Stdout);
            var rootRollout = FindRootRollout(codexHome, requireSpawn: false);
            Assert.DoesNotContain(traceItems, item => IsToolCall(item, "mcp_tool_call", "factory_run"));
            Assert.DoesNotContain(traceItems, item => IsToolCall(item, "mcp_tool_call", "factory_status"));
            Assert.DoesNotContain(traceItems, IsLegacyFactoryRuntimeCommand);
            using var finalJson = JsonDocument.Parse(await File.ReadAllTextAsync(lastMessage));

            var factoryReport = Assert.Single(new FactoryReportEngine().FindRuns(workspace, codexHome));
            ReportWriters.WriteMarkdown(factoryReport, Path.Combine(artifactRoot, "factory-report.md"), verbose: false);
            ReportWriters.WriteJson(factoryReport, Path.Combine(artifactRoot, "factory-report.json"));

            var declaredStatus = finalJson.RootElement.TryGetProperty("status", out var statusProperty) &&
                statusProperty.ValueKind == JsonValueKind.String ? statusProperty.GetString() : null;
            var requiredStatus = unavailableWorkerModel ? "BLOCKED" : "COMPLETED";
            Assert.True(string.Equals(requiredStatus, declaredStatus, StringComparison.Ordinal),
                $"Factory returned {declaredStatus ?? "missing/malformed"} (expected {requiredStatus}). " +
                $"Report result={factoryReport.Run.Result}, declared={factoryReport.Completion.DeclaredResult}, " +
                $"reason={factoryReport.Run.Reason ?? "unavailable"}. " +
                $"Evidence: {artifactRoot}/factory-report.json, factory-report.md, codex-trace.jsonl, " +
                $"last-message.json, exception.txt, summary.json.");
            AssertMultiAgentV2(rootRollout);
            Assert.Equal(1, factoryReport.Metrics.SupervisorInvocations);
            Assert.True(factoryReport.Metrics.FactoryRootInvocations >= 1);
            var rollouts = Directory.EnumerateFiles(Path.Combine(codexHome, "sessions"),
                    "*.jsonl", SearchOption.AllDirectories)
                .Select(path => new CodexRolloutReader().Read(path)).ToArray();
            var internalRoots = factoryReport.Batches.Select(batch =>
                Assert.Single(rollouts, item => item.ThreadId == batch.RootThreadId)).ToArray();
            CorrelateNativeSpawnsForAssertions(rootRollout, codexHome, factoryReport);
            foreach (var factoryRoot in internalRoots)
                CorrelateNativeSpawnsForAssertions(factoryRoot, codexHome, factoryReport);
            RunResult? verification = null;
            if (!unavailableWorkerModel)
            {
                // Capture independent evidence even when a subsequent report assertion fails.
                verification = await RunAsync(
                    "dotnet",
                    ["test", "MiniCatalog.sln", "--no-restore", "--nologo",
                        "--logger", "trx;LogFileName=project-verification.trx", "--results-directory", artifactRoot],
                    workspace, null, null, artifactRoot, "11-project-verification", requireSuccess: false);
            }
            if (unavailableWorkerModel)
            {
                var pendingPlanPath = Path.Combine(workspace, ".idd", "factory", "current", "plan.md");
                Assert.True(File.Exists(pendingPlanPath), "BLOCKED must preserve the pending Factory plan.");
                var blockedRoot = Assert.Single(internalRoots, factoryRoot =>
                    factoryRoot.SpawnRecords.Values.Any(spawn =>
                        spawn.RequestedModel == unavailableModel));
                FactoryRoutingAssertions.VerifyUnavailableModel(factoryReport, blockedRoot,
                    unavailableModel, settings.ExecutionProfiles["standard"].ReasoningEffort);
                Assert.Equal(initialPolicy, await File.ReadAllTextAsync(Path.Combine(workspace, ".idd", "execution.yaml")));
                Assert.Equal(initialCatalog, await File.ReadAllTextAsync(Path.Combine(workspace, "src", "MiniCatalog", "Catalog.cs")));
                Assert.False(File.Exists(Path.Combine(workspace, "src", "MiniCatalog", "ProductCode.cs")));
                Assert.Contains(factoryReport.Agents, agent => agent.Role == "planner");
                Assert.True(Directory.Exists(Path.Combine(workspace, ".idd", "factory", "current")));
                Assert.Equal(true, factoryReport.FactoryProjectState.CurrentDirectoryPresent);
                Assert.True(factoryReport.FactoryProjectState.CurrentRequestPresent);
                Assert.True(factoryReport.FactoryProjectState.CurrentPlanPresent);
                return;
            }

            FactoryRoutingAssertions.VerifyNestedNativeSpawns(factoryReport, rootRollout,
                internalRoots, settings.ExecutionProfiles);
            FactoryNativeEvidence.VerifyRoots(rootRollout, internalRoots);
            foreach (var factoryRoot in internalRoots)
            {
                var children = rollouts.Where(item =>
                    item.ParentThreadId == factoryRoot.ThreadId &&
                    FactoryBatchTrace.ParseName(item.AgentPath?.Split('/').Last())?.Role
                        is "planner" or "worker").ToArray();
                var confirmedWorkers = FactoryNativeEvidence.VerifyPlans(factoryRoot, children);
                var batch = Assert.Single(factoryReport.Batches, item =>
                    item.RootThreadId == factoryRoot.ThreadId);
                Assert.Equal(batch.CompletedWorkers, (int?)confirmedWorkers);
            }
            Assert.Equal("completed", factoryReport.Run.Result);
            Assert.Equal("passed", factoryReport.Completion.ProjectVerification);
            Assert.Equal("ok", factoryReport.Completion.ProtocolValidation);
            if (verificationRecovery)
            {
                Assert.True(factoryReport.Metrics.PlannerInvocations >= 3,
                    "Expected a fresh recovery planner after the deliberate final verification failure.");
                Assert.Contains(factoryReport.Metrics.Tools.FailedCommandItems,
                    command => command.Agent == "Factory root" &&
                        command.Command?.Contains("RecoveryGate.csproj", StringComparison.Ordinal) == true);
                Assert.DoesNotContain(factoryReport.Diagnostics,
                    diagnostic => diagnostic.Code == "verification_failure_without_fresh_planner");
                var archives = Path.Combine(workspace, ".idd", "factory", "results");
                Assert.Contains(Directory.EnumerateFiles(archives, "verification-failure.md", SearchOption.AllDirectories),
                    path => new FileInfo(path).Length > 0);
            }
            Assert.False(Directory.Exists(Path.Combine(workspace, ".idd", "factory", "current")));
            Assert.Equal(false, factoryReport.FactoryProjectState.CurrentDirectoryPresent);
            Assert.False(factoryReport.FactoryProjectState.CurrentRequestPresent);
            Assert.All(factoryReport.Tasks, task => Assert.Equal("completed", task.Status));

            Assert.Equal(0, verification!.ExitCode);
            ProjectTestEvidence.AssertPassed(
                Path.Combine(artifactRoot, "project-verification.trx"), expectedTests: 9);

            Assert.True(File.Exists(Path.Combine(workspace, "src", "MiniCatalog", "ProductCode.cs")));

            // A new independent request must not be blocked by the previous archive.
            var resultsDirectory = Path.Combine(workspace, ".idd", "factory", "results");
            var firstArchive = Assert.Single(Directory.GetDirectories(resultsDirectory, "*-completed"));
            var firstRequest = await File.ReadAllTextAsync(Path.Combine(firstArchive, "request.md"));
            Assert.True(File.Exists(Path.Combine(firstArchive, "implementation-result.md")));
            var ignored = await RunAsync("git", ["check-ignore", "--", Path.Combine(".idd", "factory", "current", "request.md"),
                Path.Combine(".idd", "factory", "results", Path.GetFileName(firstArchive), "request.md")],
                workspace, null, null, artifactRoot, "14-factory-ignore");
            Assert.Equal(2, ignored.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);

            if (!verificationRecovery)
            {
                const string secondRequest = "Use $idd-factory-run in explicit New mode. Independently confirm the current MiniCatalog implementation already satisfies the approved product intent. Do not change project code, Intent, Engineering or tests. If the requirement is already satisfied, Planner may return # Done without a Worker. Complete configured final verification and archive this run.";
                var secondMessage = Path.Combine(tempRoot, "second-last-message.json");
                var second = await RunAsync(codex,
                    ["exec", "--json", "--ignore-rules",
                     "--enable", "multi_agent", "--enable", "multi_agent_v2",
                     "--enable", "plugins", "--disable", "remote_plugin",
                     "-c", "agents.max_depth=2", "-c", "agents.max_threads=10",
                     "-c", "approval_policy=never",
                     "-c", $"model_reasoning_effort={reasoning}", "--model", model,
                     "--sandbox", "danger-full-access", "--cd", workspace,
                     "--output-last-message", secondMessage, "-"],
                    workspace, env, secondRequest + "\n\nReturn only JSON matching this schema:\n" + schema,
                    artifactRoot, "15-second-independent-run", timeout: TimeSpan.FromMinutes(timeoutMinutes));
                await File.WriteAllTextAsync(Path.Combine(artifactRoot, "second-codex-trace.jsonl"), second.Stdout);
                using var secondJson = JsonDocument.Parse(await File.ReadAllTextAsync(secondMessage));
                Assert.Equal("COMPLETED", secondJson.RootElement.GetProperty("status").GetString());
                Assert.False(Directory.Exists(Path.Combine(workspace, ".idd", "factory", "current")));
                var completedArchives = Directory.GetDirectories(resultsDirectory, "*-completed");
                Assert.Equal(2, completedArchives.Length);
                var secondArchive = Assert.Single(completedArchives.Where(path => path != firstArchive));
                Assert.Equal(firstRequest, await File.ReadAllTextAsync(Path.Combine(firstArchive, "request.md")));
                Assert.Contains(secondRequest, await File.ReadAllTextAsync(Path.Combine(secondArchive, "request.md")));
                Assert.True(File.Exists(Path.Combine(secondArchive, "implementation-result.md")));
                Assert.False(File.Exists(Path.Combine(workspace, ".idd", "factory", "current")));
            }
        }
        catch (Exception ex)
        {
            failure = ex;
            await TryWriteTextAsync(Path.Combine(artifactRoot, "exception.txt"), ex.ToString());
            throw;
        }
        finally
        {
            await TrySaveWorkspaceArtifactsAsync(workspace, artifactRoot);
            await TrySaveCodexAliasesAsync(artifactRoot);
            await TrySaveLastMessageAsync(lastMessage, artifactRoot);
            await TrySaveReportSourceAsync(codexHome, artifactRoot);
            await TryWriteSummaryAsync(
                artifactRoot,
                runId,
                startedAtUtc,
                model,
                settings.ModelSource,
                reasoning,
                settings.ReasoningEffortSource,
                settings.ExecutionProfiles,
                timeoutMinutes,
                failure);

            if (!preserveTempRoot)
            {
                try { Directory.Delete(tempRoot, recursive: true); } catch { }
            }
        }
    }

    private static void CorrelateNativeSpawnsForAssertions(CodexRollout root, string codexHome, FactoryRunReport report)
    {
        // FindRuns performs parent-aware correlation internally, but this separately
        // read root rollout is used to check the original native call arguments.
        // Reconcile it independently against the same host session metadata.
        var reader = new CodexRolloutReader();
        var sessions = Path.Combine(codexHome, "sessions");
        var children = Directory.EnumerateFiles(sessions, "*.jsonl", SearchOption.AllDirectories)
            .Select(path => reader.Read(path))
            .Where(child => child.ThreadId != root.ThreadId &&
                !string.IsNullOrWhiteSpace(child.ThreadId))
            .ToArray();

        foreach (var duplicate in root.SpawnRecords.Values.Where(spawn =>
                     !string.IsNullOrWhiteSpace(spawn.RequestedTaskName))
                     .GroupBy(spawn => (spawn.SenderThreadId ?? root.ThreadId, spawn.RequestedTaskName))
                     .Where(group => group.Count() > 1))
            foreach (var spawn in duplicate)
                spawn.CorrelationConflict = true;

        foreach (var spawn in root.SpawnRecords.Values)
        {
            if (spawn.SpawnOutcome == "rejected" || spawn.CorrelationConflict)
                continue;

            var parent = spawn.SenderThreadId ?? root.ThreadId;
            var candidates = children.Where(child =>
                (child.ParentThreadId == parent ||
                 report.Agents.Any(agent => agent.ThreadId == child.ThreadId &&
                     agent.ParentThreadId == parent)) &&
                (spawn.Children.Contains(child.ThreadId, StringComparer.Ordinal) ||
                 spawn.ChildAgentPath?.StartsWith('/') == true &&
                 child.AgentPath == spawn.ChildAgentPath ||
                 spawn.ChildAgentPath?.StartsWith('/') != true &&
                 !string.IsNullOrWhiteSpace(spawn.RequestedTaskName) &&
                 child.AgentPath?.Split('/').Last() == spawn.RequestedTaskName)).ToArray();
            if (candidates.Length > 1)
            {
                spawn.CorrelationConflict = true;
                continue;
            }

            if (candidates.Length != 1)
                continue;

            var child = candidates[0];
            if (spawn.RequestedTaskName is not null && child.AgentPath is not null &&
                child.AgentPath.Split('/').Last() != spawn.RequestedTaskName ||
                spawn.ChildAgentPath?.StartsWith('/') == true && child.AgentPath is not null &&
                child.AgentPath != spawn.ChildAgentPath)
            {
                spawn.CorrelationConflict = true;
                continue;
            }

            if (!spawn.ChildThreadIds.Contains(child.ThreadId, StringComparer.Ordinal))
                spawn.ChildThreadIds.Add(child.ThreadId);
            spawn.ChildThreadId ??= child.ThreadId;
            spawn.SpawnOutcome = "accepted";
        }
    }

    private static void AssertMultiAgentV2(CodexRollout root)
    {
        // Feature flags alone do not establish the effective backend: the host
        // may select V1 or V2 based on the model catalog. Trust turn_context.
        var observedV2 = false;
        foreach (var line in File.ReadLines(root.Path))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            try
            {
                using var document = JsonDocument.Parse(line);
                var item = document.RootElement;
                if (item.TryGetProperty("type", out var type) && type.ValueEquals("turn_context") &&
                    item.TryGetProperty("payload", out var payload) && payload.ValueKind == JsonValueKind.Object &&
                    payload.TryGetProperty("multi_agent_version", out var version) &&
                    version.ValueKind == JsonValueKind.String && version.ValueEquals("v2"))
                {
                    observedV2 = true;
                    break;
                }
            }
            catch (JsonException) { /* Truncated trace lines are not proof of a V2 run. */ }
        }
        Assert.True(observedV2, "Cannot confirm a MultiAgentV2 run from the root turn_context.");
    }

    private static bool HasExplicitNoHistoryFork(string? arguments)
    {
        if (string.IsNullOrWhiteSpace(arguments)) return false;
        try
        {
            using var document = JsonDocument.Parse(arguments);
            return document.RootElement.ValueKind == JsonValueKind.Object &&
                   document.RootElement.TryGetProperty("fork_turns", out var fork) &&
                   fork.ValueKind == JsonValueKind.String && fork.ValueEquals("none");
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static IReadOnlyList<JsonElement> ParseTraceItems(string stdout)
    {
        var items = new List<JsonElement>();
        foreach (var line in stdout.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            using var document = JsonDocument.Parse(line);
            if (document.RootElement.TryGetProperty("item", out var item))
                items.Add(item.Clone());
        }

        return items;
    }

    private static CodexRollout FindRootRollout(string codexHome, bool requireSpawn = true)
    {
        var sessions = Path.Combine(codexHome, "sessions");
        Assert.True(Directory.Exists(sessions), "Codex did not create a sessions directory.");

        var reader = new CodexRolloutReader();
        var rollouts = Directory.EnumerateFiles(sessions, "*.jsonl", SearchOption.AllDirectories)
            .Select(path => reader.Read(path))
            .ToArray();
        return Assert.Single(rollouts, rollout =>
            string.IsNullOrWhiteSpace(rollout.ParentThreadId) &&
            (!requireSpawn || rollout.SpawnRecords.Count > 0));
    }

    private static bool IsToolCall(JsonElement item, string itemType, string tool)
    {
        return item.TryGetProperty("type", out var type)
            && type.ValueEquals(itemType)
            && item.TryGetProperty("tool", out var actualTool)
            && actualTool.ValueEquals(tool);
    }

    private static bool IsLegacyFactoryRuntimeCommand(JsonElement item)
    {
        return item.TryGetProperty("type", out var type)
            && type.ValueEquals("command_execution")
            && item.TryGetProperty("command", out var command)
            && command.GetString()?.Contains("idd-factory.dll", StringComparison.OrdinalIgnoreCase) == true;
    }

    private static async Task InitializeGitRepositoryAsync(
        string workspace, string artifactRoot)
    {
        await RunAsync("git", ["init"], workspace, null, null, artifactRoot, "01-git-init");
        await RunAsync("git", ["config", "user.name", "IDD Factory Eval"], workspace, null, null, artifactRoot, "02-git-config-name");
        await RunAsync("git", ["config", "user.email", "idd-factory-eval@localhost"], workspace, null, null, artifactRoot, "03-git-config-email");
        await RunAsync("git", ["add", "--all"], workspace, null, null, artifactRoot, "04-git-add");
        await RunAsync("git", ["commit", "-m", "Initial eval workspace"], workspace, null, null, artifactRoot, "05-git-commit");
    }

    private static void ConfigureExecutionPolicy(string workspace,
        IReadOnlyDictionary<string, WorkerExecutionSettings> mappings)
    {
        LiveEvalSettings.ValidateProfiles(mappings);
        var idd = Path.Combine(workspace, ".idd");
        Directory.CreateDirectory(idd);
        var yaml = new StringBuilder("version: 1\n\nfactory:\n  executionProfiles:\n");
        foreach (var profile in LiveEvalSettings.Profiles)
        {
            var mapping = mappings[profile];
            var modelScalar = mapping.Model.Replace("'", "''", StringComparison.Ordinal);
            var reasoningScalar = mapping.ReasoningEffort.Replace("'", "''", StringComparison.Ordinal);
            yaml.AppendLine($"    {profile}:");
            yaml.AppendLine("      codex:");
            yaml.AppendLine($"        model: '{modelScalar}'");
            yaml.AppendLine($"        reasoningEffort: '{reasoningScalar}'");
        }
        File.WriteAllText(Path.Combine(idd, "execution.yaml"), yaml.ToString().ReplaceLineEndings("\n"));
    }

    private static async Task VerifyGitBaselineAsync(string workspace, string artifactRoot)
    {
        // ArgumentList passes the revision verbatim, including braces. This check
        // distinguishes a missing Git baseline from a later agent/shell failure.
        var root = await RunAsync("git", ["rev-parse", "--show-toplevel"],
            workspace, null, null, artifactRoot, "05-git-root");
        var expectedRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(workspace));
        var actualRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root.Stdout.Trim()));
        var prefix = await RunAsync("git", ["rev-parse", "--show-prefix"],
            workspace, null, null, artifactRoot, "05-git-prefix");
        // macOS /var and /private/var name the same directory; an empty Git
        // prefix also proves the working directory is the repository root.
        var sameRoot = string.Equals(expectedRoot, actualRoot,
                OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(prefix.Stdout);
        Assert.True(sameRoot,
            $"Git resolved a different repository: {actualRoot} (expected {expectedRoot})");

        var revision = await RunAsync("git", ["rev-parse", "--verify", "HEAD^{commit}"],
            workspace, null, null, artifactRoot, "05-git-baseline-verify");
        var hash = revision.Stdout.Trim();
        Assert.True((hash.Length == 40 || hash.Length == 64) &&
                    hash.All(Uri.IsHexDigit),
            $"Git baseline is not a complete commit hash: {hash}");

        var kind = await RunAsync("git", ["cat-file", "-t", hash],
            workspace, null, null, artifactRoot, "05-git-baseline-object");
        Assert.Equal("commit", kind.Stdout.Trim());

        await File.WriteAllTextAsync(Path.Combine(artifactRoot, "git-baseline.txt"), hash + "\n");
    }

    private static void PrepareCodexHome(string target, string? trustedProject = null)
    {
        Directory.CreateDirectory(target);
        var source = Environment.GetEnvironmentVariable("CODEX_HOME");
        if (string.IsNullOrWhiteSpace(source))
            source = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".codex");
        var auth = Path.Combine(source, "auth.json");
        if (File.Exists(auth))
            File.Copy(auth, Path.Combine(target, "auth.json"), overwrite: true);

        if (!string.IsNullOrWhiteSpace(trustedProject))
        {
            // The disposable workspace must be trusted to load project-local
            // agent definitions. Never change the user's real trust configuration.
            var projectKey = JsonSerializer.Serialize(Path.TrimEndingDirectorySeparator(
                Path.GetFullPath(trustedProject)));
            File.WriteAllText(Path.Combine(target, "config.toml"),
                BuildIsolatedCodexConfig(projectKey, OperatingSystem.IsWindows()));
        }
    }

    // The live eval's private CODEX_HOME does not inherit the user's
    // ~/.codex/config.toml. On native Windows, omitting this sandbox backend
    // can cause even read-only shell commands to fail with "blocked by policy"
    // (openai/codex#42172). This selects a supported native sandbox backend;
    // the CLI still requests --sandbox read-only for the Stage-0 probe.
    internal static string BuildIsolatedCodexConfig(string projectKey, bool isWindows) =>
        $"[projects.{projectKey}]\ntrust_level = \"trusted\"\n\n" +
        "[features.multi_agent_v2]\n" +
        "enabled = true\n" +
        "hide_spawn_agent_metadata = false\n" +
        "tool_namespace = \"agents\"\n" +
        "expose_spawn_agent_model_overrides = true\n" +
        "wait_agent_enabled = true\n" +
        (isWindows ? "\n[windows]\nsandbox = \"elevated\"\n" : "");

    private static async Task<RunResult> RunAsync(
        string executable,
        IReadOnlyList<string> arguments,
        string workingDirectory,
        IReadOnlyDictionary<string, string?>? environment,
        string? stdin,
        string artifactRoot,
        string artifactName,
        TimeSpan? timeout = null,
        bool requireSuccess = true)
    {
        var start = new ProcessStartInfo(executable)
        {
            WorkingDirectory = workingDirectory,
            RedirectStandardInput = stdin is not null,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        foreach (var argument in arguments) start.ArgumentList.Add(argument);
        if (environment is not null)
            foreach (var (name, value) in environment)
                start.Environment[name] = value;

        await SaveCommandMetadataAsync(artifactRoot, artifactName, executable, arguments, workingDirectory);

        using var process = Process.Start(start) ?? throw new InvalidOperationException($"Could not start {executable}.");
        if (stdin is not null)
        {
            await process.StandardInput.WriteAsync(stdin);
            process.StandardInput.Close();
        }

        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();
        using var cts = new CancellationTokenSource(timeout ?? TimeSpan.FromMinutes(3));

        try
        {
            await process.WaitForExitAsync(cts.Token);
        }
        catch (OperationCanceledException ex)
        {
            try { process.Kill(entireProcessTree: true); } catch { }
            try { await process.WaitForExitAsync(CancellationToken.None); } catch { }

            var timedOutResult = new RunResult(
                process.HasExited ? process.ExitCode : -1,
                await stdoutTask,
                await stderrTask,
                TimedOut: true);
            await SaveCommandResultAsync(artifactRoot, artifactName, timedOutResult);

            throw new TimeoutException(
                $"{executable} timed out after {(timeout ?? TimeSpan.FromMinutes(3)).TotalMinutes:0.##} minutes.",
                ex);
        }

        var result = new RunResult(process.ExitCode, await stdoutTask, await stderrTask);
        await SaveCommandResultAsync(artifactRoot, artifactName, result);

        if (requireSuccess)
        {
            Assert.True(
                result.ExitCode == 0,
                $"{executable} failed with exit code {result.ExitCode}.{Environment.NewLine}{result.Stderr}");
        }

        return result;
    }

    private static async Task SaveCommandMetadataAsync(
        string artifactRoot,
        string artifactName,
        string executable,
        IReadOnlyList<string> arguments,
        string workingDirectory)
    {
        var json = JsonSerializer.Serialize(
            new
            {
                executable,
                arguments,
                workingDirectory
            },
            new JsonSerializerOptions { WriteIndented = true });

        await File.WriteAllTextAsync(Path.Combine(artifactRoot, $"{artifactName}.command.json"), json);
    }

    private static async Task SaveCommandResultAsync(
        string artifactRoot,
        string artifactName,
        RunResult result)
    {
        await File.WriteAllTextAsync(Path.Combine(artifactRoot, $"{artifactName}.stdout.log"), result.Stdout);
        await File.WriteAllTextAsync(Path.Combine(artifactRoot, $"{artifactName}.stderr.log"), result.Stderr);

        var json = JsonSerializer.Serialize(
            new
            {
                exitCode = result.ExitCode,
                timedOut = result.TimedOut
            },
            new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(Path.Combine(artifactRoot, $"{artifactName}.result.json"), json);
    }

    private static async Task TrySaveWorkspaceArtifactsAsync(string workspace, string artifactRoot)
    {
        if (!Directory.Exists(workspace))
            return;

        try
        {
            CopyWorkspaceSnapshot(workspace, Path.Combine(artifactRoot, "workspace"));

            var status = await RunAsync(
                "git",
                ["status", "--short"],
                workspace,
                null,
                null,
                artifactRoot,
                "12-workspace-status",
                requireSuccess: false);
            await File.WriteAllTextAsync(Path.Combine(artifactRoot, "workspace.status.txt"), status.Stdout);

            var diff = await RunAsync(
                "git",
                ["diff", "--binary", "HEAD"],
                workspace,
                null,
                null,
                artifactRoot,
                "13-workspace-diff",
                requireSuccess: false);
            await File.WriteAllTextAsync(Path.Combine(artifactRoot, "workspace.diff"), diff.Stdout);
        }
        catch (Exception ex)
        {
            await TryWriteTextAsync(Path.Combine(artifactRoot, "artifact-capture-error.txt"), ex.ToString());
        }
    }

    private static async Task TrySaveCodexAliasesAsync(string artifactRoot)
    {
        try
        {
            var stdout = Path.Combine(artifactRoot, "10-codex-exec.stdout.log");
            if (File.Exists(stdout))
                File.Copy(stdout, Path.Combine(artifactRoot, "codex-trace.jsonl"), overwrite: true);

            var stderr = Path.Combine(artifactRoot, "10-codex-exec.stderr.log");
            if (File.Exists(stderr))
                File.Copy(stderr, Path.Combine(artifactRoot, "codex-stderr.log"), overwrite: true);
        }
        catch (Exception ex)
        {
            await TryWriteTextAsync(Path.Combine(artifactRoot, "codex-alias-copy-error.txt"), ex.ToString());
        }
    }

    private static async Task TrySaveLastMessageAsync(string lastMessage, string artifactRoot)
    {
        if (!File.Exists(lastMessage))
            return;

        try
        {
            File.Copy(lastMessage, Path.Combine(artifactRoot, "last-message.json"), overwrite: true);
        }
        catch (Exception ex)
        {
            await TryWriteTextAsync(Path.Combine(artifactRoot, "last-message-copy-error.txt"), ex.ToString());
        }
    }

    private static async Task TrySaveReportSourceAsync(string codexHome, string artifactRoot)
    {
        try
        {
            if (!Directory.Exists(codexHome))
                return;

            var destination = Path.Combine(artifactRoot, "report-source");
            Directory.CreateDirectory(destination);

            foreach (var directoryName in new[] { "sessions", "archived_sessions" })
            {
                var source = Path.Combine(codexHome, directoryName);
                if (Directory.Exists(source))
                    CopyDirectory(source, Path.Combine(destination, directoryName));
            }

            foreach (var stateFile in Directory.EnumerateFiles(codexHome, "state_*.sqlite", SearchOption.TopDirectoryOnly))
                File.Copy(stateFile, Path.Combine(destination, Path.GetFileName(stateFile)), overwrite: true);

            var manifest = JsonSerializer.Serialize(
                new
                {
                    source = "allow-list",
                    copied = new[] { "sessions/**", "archived_sessions/**", "state_*.sqlite" },
                    excluded = new[] { "auth.json", "credentials", "API keys", "plugin credentials" }
                },
                new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(Path.Combine(destination, "manifest.json"), manifest);
        }
        catch (Exception ex)
        {
            await TryWriteTextAsync(Path.Combine(artifactRoot, "report-source-copy-error.txt"), ex.ToString());
        }
    }

    private static async Task TryWriteSummaryAsync(
        string artifactRoot,
        string runId,
        DateTimeOffset startedAtUtc,
        string model,
        string modelSource,
        string reasoning,
        string reasoningEffortSource,
        IReadOnlyDictionary<string, WorkerExecutionSettings> executionProfiles,
        int timeoutMinutes,
        Exception? failure)
    {
        try
        {
            var summary = JsonSerializer.Serialize(
                new
                {
                    runId,
                    status = failure is null ? "PASSED" : "FAILED",
                    startedAtUtc,
                    finishedAtUtc = DateTimeOffset.UtcNow,
                    model,
                    modelSource,
                    reasoningEffort = reasoning,
                    reasoningEffortSource,
                    executionProfiles,
                    timeoutMinutes,
                    evalVersion = Environment.GetEnvironmentVariable("IDD_FACTORY_EVAL_VERSION"),
                    failure = failure?.ToString()
                },
                new JsonSerializerOptions { WriteIndented = true });

            await File.WriteAllTextAsync(Path.Combine(artifactRoot, "summary.json"), summary);
        }
        catch
        {
        }
    }

    private static async Task TryWriteTextAsync(string path, string content)
    {
        try
        {
            await File.WriteAllTextAsync(path, content);
        }
        catch
        {
        }
    }

    private static void CopyWorkspaceSnapshot(string source, string destination)
    {
        Directory.CreateDirectory(destination);

        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(source, file);
            if (IsInsideGitDirectory(relative))
                continue;

            var target = Path.Combine(destination, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target, overwrite: true);
        }
    }

    private static bool IsInsideGitDirectory(string relativePath)
    {
        var firstSeparator = relativePath.IndexOfAny([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar]);
        var firstSegment = firstSeparator < 0 ? relativePath : relativePath[..firstSeparator];
        return string.Equals(firstSegment, ".git", StringComparison.OrdinalIgnoreCase);
    }

    private static void CopyDirectory(string source, string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (var directory in Directory.GetDirectories(source, "*", SearchOption.AllDirectories))
            Directory.CreateDirectory(Path.Combine(destination, Path.GetRelativePath(source, directory)));
        foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            var target = Path.Combine(destination, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target, overwrite: true);
        }
    }

    private static string FindRepositoryRoot()
    {
        var current = new DirectoryInfo(Environment.CurrentDirectory);
        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "Intent-Driven-Development.slnx")))
                return current.FullName;
            current = current.Parent;
        }

        throw new InvalidOperationException("Could not locate repository root.");
    }

    private sealed record RunResult(int ExitCode, string Stdout, string Stderr, bool TimedOut = false);
}
