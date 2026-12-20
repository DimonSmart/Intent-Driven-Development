# Factory Workflow

Factory is lightweight two-level native-agent orchestration for implementation
work that benefits from decomposition and fresh contexts. The public
`idd-factory-run` Supervisor dispatches fresh internal Roots sequentially.
Each Root owns required durable preparation, Planner/Worker orchestration and
final verification. Planner and Workers preserve the approved product contract;
only Factory Worker may add monotonic Intent refinements.

## Entry preflight and initial planning

Supervisor selects the public entry mode and dispatches a fresh Root; Root
resolves the authoritative saved phase. New performs durable Preflight;
Continue resumes current state; Answer must match a saved question;
Restart is explicit replacement (and cannot bypass the active Engineering
guard); Cancel affects temporary state only with no known ongoing operation.
Root, not Supervisor, owns all corresponding state changes.

For New, first perform read-only request/scope, host and managed Git baseline checks. Exclusively create current (use a single directory-create primitive that fails if the destination exists, not check-then-create with exist-ok). Save complete unchanged request, immutable original baseline and bounded provenance before any owner or implementation mutation. Preserve partial initialization and never substitute current HEAD for missing original baseline. Run Engineering then Product owner workflows, verify durable coverage, and invoke the initial Planner inside current. Save exact Q/A and renew authorized coverage as needed; valid Tasks are persisted in plan.md before Worker dispatch. Done goes to final verification and archival; Question, BLOCKED, invalid output and batch rotation preserve current. There is no separate activation or transfer.

Preflight uses the complete materialized request, not summaries, plans or host
attachment paths. Product Intent changes are owned by normal Intent workflows;
Engineering decisions are owned by `idd-engineering-change`, which also owns
ENG mapping, semantic equivalence and allocator edits. When both are needed,
Engineering changes precede Product changes. Known request-level blockers stop
before durable mutations; failed owners do not trigger rollback of earlier
completed owner writes.

`route-only` has no Planner or writes, `intent-only` stops after authorized
durable preparation, and `intent-preserving` forbids new approved Product decisions and Engineering
mutations. Factory Workers may only refine existing Intent monotonically absent
explicit user prohibition.
No response silently expands requested scope. A missing Engineering layer is
normal and is not bootstrapped merely by entering Factory.


## Immutable baseline and review

New independent Factory runs require clean managed IDD files, not clean code.
Before mutating preflight they save the original full Git HEAD, verbatim
request, and bounded owner provenance. Interrupted preparation or active runs
continue without a clean-tree gate or a new baseline; partially applied owner
actions are reconciled, not replayed blindly. The original SHA never changes.

Factory Workers may enrich existing Intent owners with confirmed semantic-
preserving knowledge. Final review separates authorized owner decisions,
Worker refinements and changes of unknown provenance. User approval,
selective rejection, correction or deferral uses ordinary Git tools without
blindly reverting entire files. Deferred evidence under ignored
`.idd/factory/results/` is worktree-local, and never leaves Factory active.
Third-party originals are allowed unchanged under `doc/` or `docs/` with
original names when possible; no parallel normative specs.

## Autonomous choices and genuine questions

Request-level `MissingIntentDecision` or `EngineeringDecisionMissing`
blocks **before durable writes and current initialization**. An initial Planner
can separately return `# Question` *after* successful preflight; this
uses current/question.md and current/answers.md; the run remains unfinished.

An unchosen library, internal algorithm or new-app identifier normally
needs only a compatible technical choice, not a project-wide Engineering
policy or an approval phrase. Unverified platform facts may warrant a
bounded research Task followed by a fresh Planner. Missing product
behavior, incompatible mandatory rules and externally binding identity,
signing or commercial decisions still require actual authority.

If Worker is free to choose storage technology and a Conditional Rule
applies to local-database secrets, Planner must send that ID before
delegation or narrow the approach first. Worker must stop and report
missing Rule coverage rather than silently ignoring it; it never
updates Engineering during the active run.

## Replacement and active-run safety

Continuation of the current run does not repeat preflight. A new unrelated
request with current state first asks the user to
choose Continue, Restart or Cancel. Continue may finish work to a normal
full-plan checkpoint before switching, but never happens implicitly.
Completed-plan checkpoints are natural opportunities for optional external
commits/reviews, not automatic Factory actions.

Restart performs read-only replacement preflight and resolves blockers before archiving the old run, then exclusively creates current with inherited baseline/provenance before Product mutation and coverage. Engineering-changing replacement is blocked before archival; complete or cancel then New.

## Planning

The planner creates only implementation/research tasks whose contracts are
reliable now. It never creates tasks to update Product Intent, create/modify
Engineering Rules, or run durable-management workflows.

Planner output is Markdown:

```text
# Task
...

# ExecutionProfile
standard

# TaskRelatedIntent
IDD-0012

# TaskRelatedEngineering
ENG-0004

# Question
...

# Done
```

Exactly one form is used per Planner invocation. Blank output is invalid.
A new `# Task` result may contain **1–4** Tasks; a fifth Task makes the
whole output invalid BEFORE saving a plan or launching a Worker. Root does
not truncate the result. For a confirmed, correctable Task-batch defect, Root
asks one fresh read-only Planner for a replacement in the same invocation
and validate it again. Previously saved plans larger than four remain
eligible for safe continuation. Tasks must stay coherent and independently
verifiable; no fabricated dependencies or filler work.

Every newly generated task has exactly one `# ExecutionProfile`: `economy`,
`standard`, or `strong`. Validate new output before saving it. Existing pending
tasks in `plan.md` without the section use `standard`, preserving continuation
without migration or restart. Explicit empty, repeated, or unknown profiles
remain invalid. The planner classifies complexity only and does not read model
mappings.

Immediately before a worker starts, the root agent mechanically resolves that
profile through optional project-owned `.idd/execution.yaml`. If the file is
absent, workers inherit host model/reasoning settings. Partial mappings are
valid; missing profiles or active-platform mappings also inherit. Every present
mapping must be structurally valid. Explicit overrides are applied exactly
through native child-agent controls; malformed or host-rejected mappings never
trigger silent model substitution.

When Engineering exists, `TaskRelatedEngineering` contains only
planner-selected Conditional Rules. The current Always set is mechanically
enumerated separately before every worker. Workers read supplied Intent and
Engineering documents; only verified monotonic refinements to existing
Intent owners are allowed, and Workers never edit Engineering Rules.

## Temporary state

The sole unfinished-run predicate is the existence of `.idd/factory/current/` in this worktree, including initial Preparation. An empty, incomplete or corrupt directory blocks New; an access error, symlink or non-directory at that path also blocks. Check actual filesystem errors, not a boolean existence probe that hides errors. Request and plan presence are diagnostics, not lifecycle markers. History never activates a run.

```text
.idd/factory/current/
    request.md
    baseline.md
    provenance.md
    answers.md
    question.md
    plan.md
    completed.md
    verification-failure.md
    implementation-result.md
.idd/factory/results/<unique-name>-completed/
.idd/factory/results/<unique-name>-cancelled/
.idd/factory/results/<unique-name>-replaced/
```

All retained run material, including deferred review and nested diagnostics, belongs inside current until archival. Files are created as needed. The existing Git ignore covers the entire factory directory. Project Intent, Engineering and execution/verification policies remain outside. No additional active marker, status file, runtime or cleanup policy. Git remains authoritative for implementation; completed summaries alone do not prove success.

## Interruption and explicit recovery

Normal Worker/Root handoffs require trusted successful native terminal
results and verified Task/plan checkpoints. A completed `wait_agent` tool
call or `timed_out: true` does not prove that its child completed. For Codex,
Supervisor requests `timeout_ms: 3600000` (one hour) when waiting for Root;
Root requests `timeout_ms: 600000` (ten minutes) for Planner/Worker.
Both are per-call wait intervals, not execution deadlines. Respect the actual
host-supported maximum and prefer true event-driven waiting when possible.

When an interval expires while the same child is still running, re-arm
native long blocking waiting for **that child**. Do not interrupt it,
start a replacement Writer or return CHILD_UNCONFIRMED just for elapsed wait
time. Avoid short status/polling loops. Only genuine host errors, explicit
interruptions or loss of trustworthy child tracking require abnormal-stop
handling. Preserve pending request, Task, provenance and Git changes; let
the host own OS process cleanup. Do not implement recursive shell kills.

On a real BLOCKED outcome, show an understandable explanation and options:
Continue the saved request after confirming no old Writer remains (including
Root-owned reconciliation/replanning); explicitly Restart if replacement
is safe; Cancel temporary state and then start New only after safe cleanup;
or manually inspect the old host operation when its termination is unknown.
These are proposed actions, not automatic resets. The Supervisor cannot
claim detailed Worker state when Root did not return a trusted terminal.

After a genuine interruption the user explicitly invokes Continue, Restart
or Cancel. In particular, a quota-exhausted turn followed by explicit Continue
must not fail merely because a Worker checkpoint remains pending. Check the
previous top-level host turn ended and available native child evidence shows
no surviving active Writer; then reconcile the saved plan, completed Tasks,
provenance and repository changes before resuming remaining work. Missing
Worker terminal evidence prevents counting it as completed, but is not proof
that its process remains live. Do not require manual process inspection merely
because the interrupted checkpoint is still open. If the host actually
reports a live Writer or its liveness is specifically unresolved, block with
the concrete evidence; never overlap Writers. A new Worker must preserve
correct partial work. An unrelated new request never silently replaces the
unfinished run.

## Questions, preparation resume, and finalization

For New, first perform read-only request/scope, host and managed Git baseline checks. Exclusively create current (use a single directory-create primitive that fails if the destination exists, not check-then-create with exist-ok). Save complete unchanged request, immutable original baseline and bounded provenance before any owner or implementation mutation. Preserve partial initialization and never substitute current HEAD for missing original baseline. Run Engineering then Product owner workflows, verify durable coverage, and invoke the initial Planner inside current. Save exact Q/A and renew authorized coverage as needed; valid Tasks are persisted in plan.md before Worker dispatch. Done goes to final verification and archival; Question, BLOCKED, invalid output and batch rotation preserve current. There is no separate activation or transfer.

Before mutation, check `.idd/factory/current/`. If present, block except for a verified Root invocation of normal idd-engineering-change during this run's authorized original Preparation, including exact initial Planner Q/A before acceptance of the first Task batch. Root must establish this authority from original request, exact Q/A and existing provenance/checkpoints. External invocations, Worker, later Planner questions and Engineering-changing replacement are forbidden. Missing plan or request, an arbitrary bypass flag, access error, non-directory or unresolved legacy preparation never grants authority. If evidence is insufficient, return blocked. Preserve normal owner planning and mechanical validation.

## Run finalization and archival

Root alone performs archival, after host-native evidence establishes no ongoing Writer/owner and sequential execution is assured. Create results if necessary; choose a unique name (timestamp plus collision-resistant suffix if needed). Use a host filesystem directory rename/move primitive with **no replacement**, within the same filesystem; verify its semantics (not a shell move that merges into an existing directory or falls back to copying). If no suitable primitive is available, block. Never copy/delete, overwrite, merge, or drop unknown or nested files. Retry name collisions with a different name. Any other failure preserves current and returns BLOCKED with concrete diagnostics. Do not write to the run after archival.

For DONE, require trusted Planner Done, applicable Project Verification and Intent Refinement Review, with no unresolved normative conflict. Save implementation-result.md and bounded provenance and verification/review evidence in current before renaming to results/<unique-name>-completed/. Deferred valid refinements do not block. Only after successful rename return COMPLETED / DONE. This includes zero-Worker runs. Continue after a failed archive may repeat finalization alone only if the saved result, provenance and check evidence establish completion and applicability to actual Git/worktree state; otherwise repeat only necessary checks or remaining work. No readiness marker. A lost terminal after rename never reactivates history or automatically repeats work.

Cancel requires explicit mode and safe writer/owner liveness, not intact request, completed Tasks or verification. Unconfirmed Task completion or corrupt files alone do not imply a live Writer. Rename the whole directory to results/<unique-name>-cancelled/; preserve project changes and unknown evidence. Only then return COMPLETED / CANCELLED with CompletedWorkers: 0.

Restart: perform read-only replacement preflight, resolve blocking questions and confirm full new request, authorization, original baseline and inherited provenance before renaming old current to results/<unique-name>-replaced/. Block EngineeringManagementRequired before archival. Exclusively create new current and persist new unchanged request, inherited baseline and provenance before mutating Product Intent or performing durable coverage. Never reattribute inherited changes. Archive failure stops replacement; failure after archival preserves old archive and any newly created current, without automatically restoring old state. Restart without current follows New including its baseline gate.

## Explicit legacy transition

Before normal entry, block unresolved old preparation/ state (including access errors). Under Root ownership and the same writer safety checks, explicitly migrate once with user authorization: compare original requests, exact Q/A, provenance and results to establish which directories belong to the same unfinished run. If only a confirmed unfinished preparation exists, rename it to current without replacement. If both are confirmed related, move only nonconflicting missing entries using no-overwrite operations; compare identical entries before removing redundant copies, and preserve conflicts for explicit user resolution. Preserve original evidence until all entries are accounted for; repeat safely after interruption. Archive confirmed completed leftovers by whole-directory rename; when evidence is insufficient, ask for a decision and retain both sources. Never infer a legacy or completed run merely from missing request.md. Do not interpret legacy state.json as a state machine; preserve it and use explicit Cancel/Restart. Do not permit New until the transition is resolved. No ongoing dual-format support.

## Native host requirement

A host must provide child spawn, fresh context without parent-history
inheritance, shared repository access, terminal waiting without model polling,
final result retrieval, and normal child lifecycle control.

If those properties are unavailable, Factory may be unsupported. Do not recreate
a packaged C# runtime, MCP transport, process supervisor, or polling protocol.

## Post-run diagnostics

For deterministic post-run diagnostics and statistics over the host-owned trace,
see [`CodexTrace`](https://github.com/DimonSmart/CodexTrace/blob/main/docs/factory-report.md).
The reporter is a development utility, not part of the Factory workflow or
plugin runtime. IDD pins the separate CodexTrace repository as the
`agent-trace/` Git submodule. For a local IDD checkout run
`git submodule update --init --recursive`; CI initializes it automatically.
Changes to CodexTrace are integrated in IDD only when the submodule commit
is explicitly advanced and IDD checks pass.



## Generic native children and internal Skills

Factory packages three internal Skills from the canonical Root, Planner and
Worker protocols. Supervisor resolves the Root `SKILL.md` from its installed
`idd-factory-run` package; Root resolves Planner/Worker `SKILL.md` paths
from the exact same installed plugin version before durable preflight.
For every Planner or Worker it launches a fresh native generic child with no
inherited history, the correct absolute installed Skill path, an instruction
to read the entire Skill first, the project path and only a bounded assignment.
The child validates the assignment and returns `BLOCKED` without work if it is
incomplete or its Skill/reference cannot be read. Root never sends protocol
bodies or full Intent/Engineering trees. Workers run sequentially; Root checks
final verification after the last Planner `# Done`.

No registered Factory `agent_type`, project/user custom agent definitions or
registration helper is needed. Codex uses batch-scoped `idd_factory_root_bNNNN` and
`idd_factory_(planner|worker)_bNNNN_NNNN` task names with
`fork_turns: "none"`; these are not proofs that the Skill was read. Actual
host capabilities (generic spawn, fresh context, file access, terminal wait,
trusted normal completion and exact configured worker model/effort) remain
required. Emergency interruption remains host-owned, not a preflight test.
Legacy custom agent files are ignored and preserved.


## Two levels of Factory orchestration

The public `idd-factory-run` is a lightweight Supervisor:

```text
Supervisor (one user invocation)
  -> Factory Root #1 (target 8, not a hard cap)
       -> Planner #1 -> Worker x3 -> full plan checkpoint
       -> Planner #2 -> Worker x4 -> full plan checkpoint
       -> Planner #3 -> Worker x2 -> full plan checkpoint
       -> optional checkpoint verification (and corrections if required)
       -> CONTINUE / BATCH_LIMIT (CompletedWorkers = 9, if no corrections)
  -> Factory Root #2 (fresh no-history context)
       -> fresh Planner -> # Done -> final project verification
  -> ... until COMPLETED, NEEDS_INPUT or BLOCKED
```

The Supervisor resolves the installed internal Root Skill, checks real
nested-native host support and executes only one Root at a time. Each Root
preserves the entire previously documented Factory Preflight, owner order,
Planner, Worker, Engineering Guards, immutable baseline, provenance, final
verification and Intent Refinement Review. No Worker may run concurrently
with another writing Worker or with a new Root. The Supervisor does not write
`.idd/factory/` state or revalidate Product Intent itself.

Each Root-local `completed_workers` increments only after a
successful native Worker result and the COMPLETE verified Worker
checkpoint (`provenance.md`, `completed.md`, remaining `plan.md`).
The positive default `max_workers_per_batch = 8` is a minimum
**rotation target**. All remaining Tasks in a current plan must
complete even if the count reaches or exceeds the target. Only
after a fully reconciled plan, trusted normal Worker terminals and closed
pending checkpoints and any explicitly configured checkpoint verification can Root return `CONTINUE / BATCH_LIMIT`. A failed gate uses normal Planner/Worker correction and rechecking; correction Workers may exceed the target. Pending verification survives interruption independently of the Root-local count. See [configuration](factory-workflow-configuration.md#project-verification).
For example, with plans of 3, 4 and 2 Tasks and target 8:

```text
Status: CONTINUE
CompletedWorkers: 9
Reason: BATCH_LIMIT
```

The next Root starts with no outstanding plan, obtains a fresh Planner
result and may run final verification after `# Done`. Root owns the
complete plan/provenance/checkpoint verification before returning CONTINUE.
Supervisor checks the real successful native Root terminal, strict
CONTINUE fields/count and existing current directory, but does not
read or reconstruct nested checkpoints. Unknown or aborted native
completion, malformed terminal or absent current directory blocks rotation.
Root handles checkpoint/model ambiguity using existing BLOCKED/NEEDS_INPUT
rules and preserves recovery evidence. Successful
Cancel returns COMPLETED/CANCELLED, distinct from implementation DONE. Restart
reconciles inherited provenance before authorized whole-directory replacement.

The counter and batch ordinal are not durable state. The next Root uses
Continue with the original saved request and baseline, not a transcript copy.

