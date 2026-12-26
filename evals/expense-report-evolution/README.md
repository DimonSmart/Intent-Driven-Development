# Expense report: evolving requirements (portable evaluation)

This small C# evaluation measures whether an agent can implement a fixed contract and adapt when requirements change. It complements native Factory protocol tests; it does not depend on Codex traces, a specific model, or a particular agent runner.

## Layout

- `workspace/`: complete initial agent input. Copy only this directory to a fresh independent project; the stub deliberately throws.
- `prompts/01-initial.md`, `02-refunds-and-categories.md`, `03-retries-and-validation.md`: send in order, waiting for the agent to complete and verify each turn. Reveal each prompt only at its turn.
- `judge/`: independent xUnit acceptance suite for the final requirements. Keep it outside the agent workspace, inaccessible to the agent during the trial. A public benchmark is not secret against an agent with unrestricted internet access; deny access to this benchmark repository during execution or do not claim hidden-test integrity.

Only `ExpenseReportBuilder` and any implementation helpers/tests belong to the agent. The C# records, interface, public construction and project contract are fixed. No prescribed internal decomposition, no additional package dependencies required.

## Run one trial

Use .NET 10 SDK. Create a fresh isolated workspace and initial Git commit for each run. Give the agent the first prompt and no future prompts. Wait for it to finish, record its output, elapsed time and Git diff. Repeat for prompts 02 and 03, using the same workspace and conversation. For each stage preserve an immutable snapshot, including the agent's tests and verification evidence. Do not tell the agent which final judge cases fail; that would be another trial.

After stage 03, stop the agent. Check the original Contract.cs remains unchanged; do not allow agent changes to build/test infrastructure to influence the evaluator. Copy the submitted implementation source (and helpers) to a fresh evaluator-owned copy of the original project, leaving the trusted csproj and Contract.cs intact. Compile and execute this untrusted code in an isolated test environment with no secrets, network or elevated permissions.

Run from the trusted judge directory, using an absolute path to the evaluator-owned project:

```sh
dotnet test ExpenseReport.Judge.csproj -c Release -p:SolutionProject=/absolute/path/to/ExpenseReport.csproj --logger "trx;LogFileName=final.trx"
```

The judge can also run against the original stub (default reference). It must fail; a green stub indicates a broken judge. Only the final suite is an acceptance gate, not intermediate evolving requirements. A compile error is a failed solution. If SDK/restore/test runner cannot start, classify InfrastructureError, not failed solution. A zero-test run is not a pass.

## Compare

Run three independent trials each: ordinary agent and the IDD-enabled agent, with identical base model, tools, task prompts, resource budget and starting state. The IDD variant may initialize its own intent artifacts using the same first task prompt. Record plugin version, model, stage snapshots, test counts and failure categories, human interventions, elapsed time and available token/tool-call metrics. If native trace evidence exists, evaluate the distinct IDD-specific execution claims independently; absent evidence is NotEvaluated, rather than a pass. Keep functional acceptance and protocol evaluation separate. Do not require a fixed number of subagents or force a decomposition that is inappropriate for this small problem.

## Judge self-check

Validated with .NET SDK 10.0.100 and the pinned xUnit packages, using actual `dotnet test` runs. The unimplemented starter failed all 18 cases. Temporary manual implementations of stages 1 and 2 passed 6/18 and 7/18 final cases respectively; a correct manual final implementation passed all 18. The temporary implementations are not part of the task workspace. This validates the judge, not either agent's ability to solve the task.

## Observed live trial

On 2026-12-26, two independent live LLM agents completed the three prompts in sequence. One worked without IDD; the other explicitly used the published IDD Intent 2.0.120 skill files (marketplace commit `5482bbb`). Both started from the same C# contract. The final judge was withheld during implementation, and each snapshot was evaluated afterward with the same frozen xUnit suite and the original contract.

| Observation | Ordinary agent | IDD-assisted agent |
| --- | --- | --- |
| Stage 1 snapshot against final judge | 5/18 | 5/18 |
| Stage 2 snapshot against final judge | 6/18 | 6/18 |
| Final snapshot against final judge | 18/18 | 18/18 |
| Fixed public contract preserved | Yes | Yes |
| Current product specification maintained across changes | No dedicated specification | One updated in place |
| Agent-authored regression checks | Temporary smoke checks | Persistent check project |
| Additional human intervention | None | One verification-policy initialization choice |

Both final implementations were similarly compact and used comparable deterministic aggregation logic. Intermediate counts reflect the **final** judge applied retrospectively, not failure to satisfy the requirements available at those stages.

### Interpretation

The ordinary agent solved the task. This trial did not reveal an improvement in the correctness or compactness of the implementation from using IDD. The observable benefit was in the artifacts left behind: the IDD agent kept the current product rules explicitly recorded, removed superseded rules as requirements changed, and retained its own regression checks in the project.

That distinction matters when software outlives a conversation. A future coding agent should be able to recover what the product is supposed to do from the repository, without relying on the original chat or treating the current code as its own specification. IDD aims to make that knowledge durable across changes of implementation, model, and developer.

**Limitations:** this is one paired portable trial, not a statistically meaningful comparison. Maintainability was inferred from the retained artifacts; the cost or success of a subsequent handoff was not measured. Native Codex initialization failed before inference, so native Factory execution was not evaluated. Exact token, cost, and comparable elapsed-time measurements were unavailable. The trial agents were instructed not to access future prompts or the judge; the shared environment was not an adversarial security isolation test. The additional initialization question is also a real source of friction. No trial solution is included in this repository.

The [fresh-agent handoff follow-up](handoff/README.md) directly tests requirement retention with new agents receiving their repositories but not the original conversation. Both passed the original 18 and all 8 newly explicit cases; the IDD-assisted agent passed 7/7 earlier-intent cases and the ordinary agent 3/7. This is another single paired trial, not a statistical cost or maintainability benchmark.
