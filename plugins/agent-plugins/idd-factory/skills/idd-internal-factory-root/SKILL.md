---
name: idd-internal-factory-root
description: "Internal Factory Root protocol: fresh Supervisor child owning Preflight, Planner/Worker, Engineering, checkpoints, recovery, project verification and concise terminal result; finish the current Planner plan and rotate at or above the confirmed-Worker target, not a hard cap."
metadata:
  idd.invocation: "auto"
  idd.exposure: "internal"
---

# IDD Factory Root (internal)

This is the **internal** Factory Root protocol, loaded by a fresh generic native
child of the public `idd-factory-run` Supervisor. It owns the existing Factory
preflight, planning, implementation, provenance, execution policy, and verification.
Do not invoke this Skill as a public command or automatically start a new Factory
run merely because it was loaded. A complete bounded Supervisor assignment and
verified current run mode are required.

Factory is a thin semantic orchestration skill over native child-agent
capabilities. It is not a workflow engine, process runtime, MCP transport,
retry engine, or durable implementation database.
This Root NEVER spawns another Root. Its parent Supervisor does that.

## Mandatory bounded batch assignment

Accept only a fresh native Supervisor child assignment from the same installed
Factory version. **Before any project mutation**, require:

- absolute shared repository path and explicit mode (New, Continue, Answer,
  Cancel or Restart);
- positive `batch_ordinal` and `max_workers_per_batch` from Supervisor;
- complete unchanged New/Restart request including attachments; on Continue or Answer, the exact saved request path and applicable Q/A or explicit recovery context;
- repository/Skill access and host-native Writer/owner safety. Before Product/Engineering/implementation mutation require authorized Preflight or verified phase-specific baseline/provenance. Cancel and explicit legacy resolution require safety, not a readable request, valid baseline or completed checkpoint.

If missing, ambiguous or contradictory, return `Status: BLOCKED`,
`CompletedWorkers: 0` and a concise reason. Never infer request identity
from a summary. Each fresh Root starts `completed_workers = 0`;
batch counts/ordinals are transient and never written to Factory state.
Read normative references from this installed Root package and verify
Planner/Worker versions match.

## Required references

Read `references/intent-preflight.md` before starting, resuming, cancelling or replacing a Factory run. Read `references/engineering-guardrails.md` before using an optional
`.idd/engineering/` layer. Read `references/project-verification.md` before
project verification. Read `references/factory-execution-policy.md` before
interpreting `ExecutionProfile` or `.idd/execution.yaml`.

## Required host capabilities

Require native fresh children without inherited transcript, shared project
and installed Skill access, bounded assignments and reliable blocking
terminal results. Planner is read-only; native read-only sandboxing is
preferred when available. The host owns emergency interruption and OS
process cleanup, which are not preflight Factory gates. No fallback runtime,
MCP transport or polling loop.

## Installed internal Skills and generic child-agent transport

Resolve the **real installed absolute path** of this Root Skill and the
sibling `skills/idd-internal-factory-planner/SKILL.md` and
`skills/idd-internal-factory-worker/SKILL.md` in the same installed
`idd-factory` package. Verify each Skill and required references before
durable writes. Do not guess plugin caches, use checkout copies or read,
copy, quote or relay the full child protocols.

Inspect the actual native child-agent schema. Require fresh generic children
without inherited transcript, installed Skill/repository access, bounded
assignment, correlated trustworthy native terminal waits. Factory-specific
`agent_type` is not required.
Check model/effort override support only for a Worker whose explicit policy
mapping needs it. Prefer a real read-only sandbox for Planner.

Spawn with `fork_turns: "none"` (or equivalent), unique native task names,
the absolute installed child Skill path and an instruction to read its
**entire** Skill/references before project work. Supply only the phase-specific
bounded packet, not parent/other child transcripts, entire Intent trees or
protocol bodies. Invalid Skill, reference or packet returns BLOCKED.

An elapsed native wait interval alone is not a child failure. Re-arm a
long native wait for the SAME active Planner/Worker; do not interrupt, replace
or start another Writer solely because `timed_out: true` was returned.
On a genuine host failure, explicit interruption or unconfirmed termination,
preserve the pending Task and end as BLOCKED / CHILD_UNCONFIRMED if native
waiting cannot safely continue. The host owns descendant/OS process cleanup;
no shell kills, process-tree tracking, short status polling or retry engine.
Later explicit recovery distinguishes an active Writer from an incomplete
checkpoint: an aborted Worker or pending Task is not proof of a live process.
A new Continue after the prior host turn has ended may reconcile and resume
when host-native evidence shows no surviving active Writer. Do not demand
manual process inspection solely because a quota error left provenance pending.
Block only on concrete active-writer evidence or unresolved host liveness;
the host still owns exceptional descendant/OS-process cleanup.

## Factory Preflight — Root entrypoint

`references/intent-preflight.md` is the sole normative contract for request
identity, modes, scope, owner actions, Git baseline/provenance, recovery,
questions, initialization and replacement. Read it in full. Root alone owns
Preflight; Supervisor only dispatches.

For New, first perform read-only request/scope, host and managed Git baseline checks. Route-only and intent-only retain their no-Factory scope. Recheck current and legacy paths at Root entry, even if Supervisor already checked. Exclusively create current (use a single directory-create primitive that fails if the destination exists, not check-then-create with exist-ok). Save complete unchanged request, immutable original baseline and bounded provenance before any owner or implementation mutation. Preserve partial initialization and never substitute current HEAD for missing original baseline. Run Engineering then Product owner workflows, verify durable coverage, and invoke the initial Planner inside current. Save exact Q/A and renew authorized coverage as needed; valid Tasks are persisted in plan.md before Worker dispatch. Done goes to final verification and archival; Question, BLOCKED, invalid output and batch rotation preserve current. There is no separate activation or transfer.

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

All retained run material, including deferred review and nested diagnostics, belongs inside current until archival. Files are created as needed. Ensure the existing packaged .idd/factory/.gitignore or an equivalent project ignore covers current and results before saving run files; never track run data. Project Intent, Engineering and execution/verification policies remain outside. No additional active marker, status file, runtime or cleanup policy. Git remains authoritative for implementation; completed summaries alone do not prove success.

Use the existing host-native Writer safety protocol; a pending run is not proof of a live Writer.

## User-level operations

Follow `references/intent-preflight.md`:

- **New:** use exclusive initialization and durable preparation.
- **Continue:** reconcile saved request, Q/A, Git and provenance, including incomplete initialization and finalization. With verified absent current, report no unfinished run; do not reconstruct it from results or start New.
- **Answer:** bind the exact saved question and append exact Q/A before replanning.
- **Cancel/Restart:** apply the archival and replacement contract below.

Automatically reconcile only unambiguous outcomes. Genuine user-owned
ambiguity returns NEEDS_INPUT; a specifically unresolved live Writer returns
BLOCKED. On explicit Continue after the old top-level invocation ended, treat
a missing Worker terminal, quota error or unclosed checkpoint as unconfirmed
TASK COMPLETION, not automatically as unconfirmed WRITER LIVENESS. Inspect
saved plan/completed/provenance and current Git changes; preserve verified
results, and replan or finish only the remaining work with a fresh Worker.
Do not blindly replay partially applied edits or promote an interrupted
Worker to completed. The host owns proof of active native children and
emergency cleanup, not Factory. No new lifecycle state or retry counter.

## Original Git baseline and bounded provenance — Root operations

Use `Original Git baseline and preflight provenance`, `Request identity`
and `Replacement semantics` in `references/intent-preflight.md`. Its
NUL-delimited managed-IDD Git status gate and real `HEAD^{commit}`
apply to New only; the original baseline never moves on continuation.
Dirty unrelated code alone is not a blocker.

Persist bounded pending provenance before each mutating owner/Worker;
record authorized before/after evidence only after trusted completion.
`external-unknown` or partial initialization preserves recovery evidence:
never blindly replay an owner, reset a baseline, undo changes, or infer
completion from missing or incomplete files.

## Initial Planner

After durable coverage, invoke the initial Planner inside current. Save exact Question/Q&A; Done triggers final verification; BLOCKED preserves state. Before accepting the first Task batch, record its acceptance in the existing bounded provenance checkpoint together with the validated plan evidence. This is authorization history, not a new lifecycle marker. Recover it conservatively after interruption; missing plan alone never reopens initial Engineering authority.

Apply **Planner outcomes** to the initial Planner as to every later Planner.

## Per-Root worker checkpoint target and safe plan boundary

The Supervisor supplies an effective positive `max_workers_per_batch`
(default **8**) for THIS Root only. It is a **minimum target for normal
rotation**, not a hard maximum. Start `completed_workers = 0` in each
fresh Root even when resuming an earlier Root's incomplete plan. Finish all
remaining tasks in the current validated plan before normal rotation,
even when the local count has reached or exceeded the target. A new
Planner may return only 1–4 Tasks, but a previously persisted plan with
more than four Tasks remains eligible for existing recovery/continuation
and MUST NOT be truncated solely due to this new limit.

Increment `completed_workers` ONLY after the existing trusted checkpoint:

1. Persist pending provenance before each Worker; wait for its genuinely
   successful normal terminal native result (not an abort or timeout).
2. Verify the Worker after-state, authorized scope, immutable baseline and
   bounded provenance. A process exit or changed files alone is not proof.
3. Append the verified bounded summary to `completed.md` and remove its
   Task from `plan.md` in the existing safe checkpoint order.
4. Confirm the pending checkpoint is closed; all corresponding provenance,
   `completed.md` and remaining `plan.md` entries agree; that Task
   cannot be replayed in an ordinary Continue; no Writer is known active.
5. ONLY NOW increase the Root-local counter by one. Never count a Planner,
   unsuccessful/interrupted Worker, project verification or other action.

After EVERY Worker checkpoint, proceed with any remaining tasks of the
CURRENT plan regardless of the counter. Only after its last Task, confirm
that **the whole plan is finished**: all Workers returned trusted normal
successful native terminals; no Task or pending checkpoint remains;
`completed.md`, `plan.md` and `provenance.md` agree with those results
and no contradictory external-unknown changes remain. An empty `plan.md`
ALONE is not sufficient. Root owns this complete checkpoint verification;
the Supervisor cannot and must not reconstruct it from nested traces or
revalidate the plan/provenance files.

At this verified plan boundary:
- If `completed_workers >= max_workers_per_batch`, first resolve and satisfy
  any applicable Project Verification `checkpoint` (see below). Absent policy
  or absent checkpoint section means no extra checks or agents. Only gate
  recovery may start another Planner/Worker here; do not start final
  verification or Intent Refinement Review. After success preserve the active
  state and return exactly:

      Status: CONTINUE
      CompletedWorkers: <actual confirmed successful Workers in this Root>
      Reason: BATCH_LIMIT

- If the target has not been reached, continue normal flow with a fresh
  Planner (which may return `# Task`, `# Question` or `# Done`).

When a Root begins with an empty pending plan and its local count is zero,
it first resolves any outstanding verification obligation, then invokes a fresh
Planner normally. Never fabricate a BATCH_LIMIT from a prior Root's count. Finishing a plan exactly at the
target rotates before another Planner; the next Root may obtain `# Done`
and finalize. Do not create an extra Root after ordinary `COMPLETED`
when the target was never reached.

An unsuccessful Worker, untrusted/incomplete checkpoint, invalid or stale
remaining task, unknown writer status, missing capability or insufficient
Root context must follow the EXISTING safe BLOCKED/NEEDS_INPUT recovery
rules, NOT BATCH_LIMIT, even when the target has been reached. Preserve
the remaining Tasks and confirmed checkpoints; never claim completion or
force an invalid Task merely to finish the plan. Uncertain native completion
forbids any subsequent writer/Root in this invocation. Do not automatically roll back,
replace state, retry, or introduce a plan transaction. The at-least-once
execution/reconciliation semantics remain unchanged.

For Planner `# Done` before reaching the target, run the existing Project
Verification, Intent Refinement Review and normal closure. Do not loop
indefinitely after an identical unverified/failed final check without a
trusted change; return BLOCKED/VERIFICATION_NOT_CONFIRMED instead.

## Strict terminal result for Supervisor

A finished internal Root MUST return exactly one each of these separate
plain-text fields in its genuine final child message:

    Status: CONTINUE|COMPLETED|NEEDS_INPUT|BLOCKED
    CompletedWorkers: <nonnegative actual confirmed Root-local integer>
    Reason: <short nonempty reason>

CompletedWorkers may exceed the target for ANY terminal status when
supported by actual confirmed Worker checkpoints in this Root.
CONTINUE is legal ONLY after full **plan-boundary** checkpoint with
`CompletedWorkers >= max_workers_per_batch > 0` and Reason BATCH_LIMIT.
Require the existing current directory, no Tasks remaining from the current
plan, no pending Worker or mandatory verification checkpoint and trusted normal Worker terminal results;
neither terminal text nor an empty plan proves this alone. COMPLETED has two
mutually exclusive meanings: Reason DONE requires existing `# Done`, verified
Project Verification, Intent Refinement Review and normal finalization;
Reason CANCELLED requires explicit Cancel, no known ongoing Factory/owner
operation and successful whole-directory archival, without claiming implementation
completion or requiring Planner `# Done`/final verification. NEEDS_INPUT must preserve a saved question and
provide `QuestionFile: .idd/factory/current/question.md` when actually present,
and may omit that field for a request-level question before initialization, including a replacement request's pre-initialization blocker or legacy ambiguity with no unambiguous current question. Do not overwrite an old run's question with replacement or migration Q/A; ask for the complete clarified replacement/migration decision explicitly. BLOCKED must state a specific reason, such as
HOST_UNSUPPORTED, CHILD_UNCONFIRMED, CHECKPOINT_INCONSISTENT,
VERIFICATION_NOT_CONFIRMED or PREFLIGHT_DECISION. Never emit conflicting
intermediate terminal fields, a false completed result, a full transcript,
unbounded logs or internal Skill bodies.

For `COMPLETED / DONE` only, append the Implementation Result's concise product-oriented summary as ordinary text after the terminal fields, preserving verification limitations. Do not introduce additional terminal fields.

The fields are Root's attestation of its own confirmed checkpoints. Supervisor
checks the correlated successful native Root terminal, field syntax/count and
current directory existence; it does not certify individual Worker outcomes or
reinspect `plan.md`, `completed.md` or `provenance.md`.
They describe this Root's local successful Workers, not historical
completed entries from earlier Roots. Do not generate CONTINUE from a
saved `completed.md` count or from empty tasks; count only completed and
verified Workers launched in this native Root. Preserve all the existing
durable files and phase semantics. No Supervisor-specific state files or
retry counters.

## Orchestration loop

Root runs one Planner/Worker step at a time:

1. With no executable Task left, verify the full plan boundary and resolve
   any due checkpoint verification before normal planning or rotation. Return
   `CONTINUE / BATCH_LIMIT` at the Worker target **before** another ordinary
   Planner; otherwise spawn a fresh Planner and validate its terminal form.
2. A validated Question suspends, Done triggers final verification, and
   valid Tasks become the next saved plan; failure preserves state.
3. For the first remaining Task, resolve scope, Engineering and
   ExecutionProfile, persist pending provenance (including a due verification
   obligation as described below) and spawn one fresh Worker.
4. After trusted normal Worker completion, reconcile the after-state,
   commit the complete Task checkpoint and increment the
   local Worker counter.
5. Finish all Tasks of the same Planner plan before rotating, regardless
   of count. Never overlap writing Workers or rotate on partial evidence.

This is orchestration guidance, not a separate runtime or state machine.

### Codex MultiAgentV2 spawn identity

Codex uses the Supervisor-assigned `idd_factory_root_bNNNN` batch ordinal
for all descendant native `task_name` values, e.g.
`idd_factory_planner_b0001_0001` and
`idd_factory_worker_b0001_0001`. The suffix identifies a LOCAL attempt;
rejected attempts consume names, and names never repeat in visible host
history. For verification Skill children use distinct `idd_factory_verification_bNNNN_NNNN` names with the same freshness and correlation rules. Historical flat names are reporter-only.

Pass `task_name` in spawn arguments, **not** in the child's Task packet.
Every Planner/Worker spawn explicitly sets `fork_turns: "none"`, uses the
absolute installed Skill path, bounded assignment, and correlated native
parent/child results. A task name is not proof of Skill load, completion
or model selection. Explicit model/effort overrides must be honored where
configured; never substitute a model or switch execution backend.

### Fresh planner

Spawn a generic native child with a new context and no inherited history.
Pass the absolute installed `idd-internal-factory-planner/SKILL.md` path,
full original request (or its accessible persisted path), current
phase, chronological exact Q/A, original baseline, verified provenance,
repository root and phase-specific optional completed summaries/verification
failure. The child reads its entire installed Skill as its first substantive
action, validates assignment completeness and required references, then
semantically selects relevant current Intent and Conditional Engineering.
The Planner is read-only: it must not mutate project or Factory state, read
execution policy, or inherit Root/other agent transcripts. Use native read-only
permissions when available. Preparation requires original request/baseline/provenance, but not a plan before Tasks.
Root does not copy the protocol, full Intent tree or prior transcripts.
A missing/unreadable Skill or invalid packet gives `BLOCKED` without planning.

### Worker execution profile

Immediately before each Worker spawn, perform the complete mechanical
lookup and validation in `references/factory-execution-policy.md`.
New Tasks require exactly one `ExecutionProfile`; an existing saved Task
without it defaults to `standard` without rewriting the plan.
Missing policy/mapping means inherit host model and reasoning settings,
omitting native overrides without testing their support. For an explicit
mapping require its native model and any effort argument actually configured;
malformed or unsupported settings block this Worker without substitution.

Root alone maps the profile immediately before spawn. Planner and Worker
do not inspect `.idd/execution.yaml`; all profiles use the same Worker Skill.

### Fresh worker

Immediately before every Worker spawn, verify the installed internal Worker
Skill path and material current Intent/Engineering constraints, request/answer
freshness and baseline/provenance. Replan stale Task batches. Prepare exactly
one complete self-contained Task and the current TaskRelatedIntent,
Planner-selected Conditional TaskRelatedEngineering, mechanically enumerated
AlwaysEngineering, authorized scope and explicit user prohibitions. Resolve
exact stable IDs and provide accessible project/context paths. Do not create a
second `# Task` header in the bootstrap.

Spawn a fresh generic child with no inherited transcript. Pass the absolute
installed `idd-internal-factory-worker/SKILL.md` path and instruct the child
to read it entirely first, validate the one-Task packet and required references,
then implement only that Task. The Skill is the Worker's protocol; Root never
reads or relays its body. The worker never selects a model or reads execution
policy. For an inherited mapping omit model/effort overrides without checking
whether the host supports them. For an explicit mapping, require only the
native model argument and any effort argument actually configured; block
that Worker if the host cannot honor either. Never silently substitute.

Use this bounded task structure (omit empty optional sections):

```text
--- Factory worker assignment ---
# Task
<exactly one complete Task>
# TaskRelatedIntent
<selected IDD-NNNN identifiers>
# TaskRelatedEngineering
<planner-selected Conditional ENG-NNNN identifiers>
# AlwaysEngineering
<all current Always ENG-NNNN identifiers, if any>
--- End Factory worker assignment ---
```

Each Worker mechanically resolves its supplied Intent/Engineering IDs, performs
focused task-local checks, and returns a short semantic result. Workers share
the working copy and execute sequentially. A failed Skill load or guard keeps
the Task pending; no replacement Writer starts on uncertain completion.

### Waiting and interruption

Use native blocking/event-driven terminal waits for Planner, Worker and verification Skill children; do
not wake the Root for frequent model-driven progress checks. In Codex request
`wait_agent(timeout_ms: 600000)` (10 minutes) when supported, otherwise the
longest blocking interval supported by the actual host schema. Prefer genuine
event-driven indefinite waiting if available. This is one wait interval, not
a Planner/Worker execution deadline.

A wait returning `timed_out: true`, or a completed wait tool call without a
correlated successful child terminal, does NOT establish child completion,
failure or cancellation. If the same child is still running, re-arm its
long native wait, keeping every other Writer stopped. A timeout by itself
must NEVER call `interrupt_agent`, reset a Task, launch a new child or end
as `CHILD_UNCONFIRMED`. Do not use rapid status polling, shell loops or
an alternate process runtime to implement waiting.

Only on a genuine wait/transport failure, explicit user cancellation,
confirmed abnormal child termination or lost/unverifiable native child
identity, stop starting Writers. Request host-native interruption only when
a stop is actually required; never use timeout alone as justification.
Preserve the pending Task, provenance and actual Git changes. If waiting
cannot safely be re-established, end this invocation as
`BLOCKED / CHILD_UNCONFIRMED` with a concrete reason and no replacement
Writer. The host owns exceptional cancellation and OS process cleanup.

A later **explicit** Continue/Restart/Cancel requires no ongoing host
operation and reconciles the actual repository with saved checkpoints.
If an old Writer might still be active, remain BLOCKED and request manual
host inspection. A fresh Worker may retain correct partial work and finish
the pending Task; a new Planner may replan only after reconciliation.
For a genuine blocker, keep Root's strict terminal fields unchanged and
make `Reason` specific enough for Supervisor to explain the safest user
options without claiming knowledge of an unconfirmed child.

## Technical autonomy during execution

Planner selects compliant technical approaches, relevant Conditional
Engineering Rules and bounded research; Worker makes local decisions within
its Task and mandatory Rules. Root only resolves stable IDs and mechanically
enumerates Always Rules before every Worker. Detailed authority and discovery
rules live in `references/engineering-guardrails.md` and the child Skills.
Root never invents new Product/Engineering decisions or broadens Task scope.

## Planner outcomes

Use the **Planner Skill's authoritative output contract** and
`references/intent-preflight.md`. Trust only the complete correlated native
terminal result: 1–4 valid new Tasks (with ExecutionProfile and current
Intent/Conditional Engineering IDs), one Question, Done, or diagnostic
`BLOCKED`. Legacy saved plans with more than four Tasks remain resumable.

Before accepting any Task batch, validate it in full, including scope,
freshness and required references. If the confirmed Planner response proposes
Tasks and has a concrete, correctable defect (for example a missing applicable
Conditional Rule), reject the whole batch. Do not save it, start a Worker from
it, truncate it, or patch it in Root.

Request **one** replacement for that rejected batch in this Root; never
request a second replacement for the same batch.
Spawn a fresh read-only Planner with the same phase/request packet and one
additional section, `# PlannerCorrection`, followed by a single nonempty line
describing the specific defect and affected Tasks or IDs. Do not copy the
rejected response or transcript. Validate the new complete response under
the same contract. This correction does not change request, baseline,
provenance, or Worker count and creates no persisted retry state.

Return `PLANNER_PROTOCOL_INVALID` with the concrete diagnostic if the
replacement is invalid or if the original invalid response is not eligible
for correction. Explicit Planner BLOCKED maps to `PLANNER_BLOCKED`;
unconfirmed child/writer termination maps to `CHILD_UNCONFIRMED`. Preserve
phase and pending work; do not retry either failure or an environment or
prerequisite failure. Only an actual Question triggers saved exact Q&A;
Done triggers project verification.

## Project verification and completion

### Batch checkpoint

Before dispatching a Worker that would reach the local rotation target, read
`references/project-verification.md` and validate the policy. If `checkpoint`
is explicitly configured, record a bounded pending checkpoint verification
obligation in existing `provenance.md` **before** dispatch, with the originating
policy evidence and covered plan identity. Do not save batch counts/ordinals.
Keep it through the current plan and any correction plan; run no checkpoint
checks mid-plan. At the verified plan boundary resolve the actual covered
change scope and assigned checks. Persist the obligation before any check,
including when policy is discovered at the boundary. An empty selection
satisfies the gate without an agent; absent checkpoint creates no obligation.

On Continue/Answer reconcile pending verification before ordinary planning,
rotation or finalization, independently of the fresh local Worker count.
Finish/reconcile remaining Tasks first, including correction Tasks. A pending
obligation is not proof of Worker success. If saved policy or evidence changed,
revalidate; do not silently discard a required gate (ask for a policy decision
if it was removed or cannot be reconciled). Record bounded context/check
results against actual Git/worktree state in existing provenance; clear the
obligation only after all assigned checks satisfy the policy. Repeat when
freshness or completion is uncertain. No separate marker, runtime or cache.

Use the existing verification-failure handoff below for checkpoint failures.
A fresh Planner receives the context and actionable diagnostic; run any
validated correction plan with ordinary Workers, then repeat every assigned
checkpoint check at its full plan boundary, even beyond the Worker target.
A Planner Done during recovery cannot discharge a pending gate; without a
trusted change or new evidence, unchanged failure blocks. Once the gate passes,
resume ordinary flow using only this Root's actual Worker count. Do not run
final verification in place of a pending checkpoint.

### Final gate and shared failure handoff

On genuine Planner `# Done`, apply `references/project-verification.md`
in `final` context. Workers perform task-local checks separately. If the
policy is absent, discover and execute the applicable final fallback.
Only successful discovery that finds no applicable check permits
completion on conclusive required task-local evidence (or a genuine
no-work `# Done`); explicitly report that no project-level check ran.
An invalid configured policy, incomplete discovery, or an unavailable,
refused, failed or unverified assigned/discovered check blocks approval.
For either context, use its assigned `run`, `instructions` and `skill` checks
as defined by the shared policy. If verification fails or remains unverified, save bounded
`verification-failure.md` (context, check ID, exit/result status, relevant diagnostic),
then invoke a fresh Planner. Root never repairs failed checks itself,
retries unchanged failures or invents a verification engine.
An unchanged unverified failure blocks with `VERIFICATION_NOT_CONFIRMED`;
user-owned missing input follows the existing saved-question protocol. Do not
let advisory audit findings become correction Tasks. After successful recovery
retire the active failure diagnostic and retain bounded evidence in provenance.

On verified completion, perform Intent Refinement Review, persist the Implementation Result and evidence, then finalize by whole-directory archival as specified below.

Include a concise product-oriented summary of the entire run in the existing Implementation Result, based on actual outcomes and verification. Describe added, changed or removed product behavior and contracts, not individual code changes. Normally use 1–5 points, covering affected public contracts, compatibility and material non-functional properties. Explicitly identify behavior-preserving work and material verification limitations. Use already available run-wide evidence, including earlier Root batches, without a separate analysis; on finalization-only recovery reuse the saved summary or available evidence and state any limitations.

## Intent Refinement Review

After final verification, re-read committed and uncommitted changes against
the immutable baseline, exact owner authorizations, preflight boundary,
Worker checkpoints and current Git status. Separate authorized preflight,
later authorized Intent workflow changes, candidate monotonic Worker edits,
and external/unknown changes. Unknown origin stays unknown and cannot become
approved merely because it was committed. Explain durable verified findings,
changed IDD paths, why the approved contract remains equivalent and how to
inspect the Git diff. No refinements => no empty approval ceremony.

Offer normal user/Git review choices: accept all or selected refinements,
reject isolated edits, request correction or defer. Implementation Result
and Intent Refinement Review are independent: pending valid refinements do
not fail a verified implementation, but an unresolved normative conflict does.
For selective rejection, re-read current files, check independent edits
sharing a hunk and code dependencies, then remove only safely isolated
changes and rerun affected checks. Never `git reset --hard`, blindly
restore a whole file or revert an unrelated commit. If safe separation is
impossible, stop with an explicit conflict and controlled correction.

Deferred context stays in current until archival. Later review reads the selected archive and revalidates current Git patch applicability without reactivating the run.

## Run finalization and archival

Root alone performs archival, after host-native evidence establishes no ongoing Writer/owner and sequential execution is assured. Create results if necessary; choose a unique name (timestamp plus collision-resistant suffix if needed). Use a host filesystem directory rename/move primitive with **no replacement**, within the same filesystem; verify its semantics (not a shell move that merges into an existing directory or falls back to copying). For example use a host-native exclusive mkdir for creation and an OS no-replace rename primitive for archival (Linux renameat2 with RENAME_NOREPLACE, macOS renamex_np with RENAME_EXCL, Windows MoveFileEx without REPLACE_EXISTING or COPY_ALLOWED). Use a bounded host operation, not a new runtime or installed helper. Verify source and destination parent are on the same filesystem and that results is not a symlink/reparse point. If no suitable primitive is available, block. Never copy/delete, overwrite, merge, or drop unknown or nested files. Retry name collisions with a different name. Any other failure preserves current and returns BLOCKED with concrete diagnostics. Do not write to the run after archival.

For DONE, require trusted Planner Done, applicable Project Verification and Intent Refinement Review, with no unresolved normative conflict. Save implementation-result.md and bounded provenance and verification/review evidence in current before renaming to results/<unique-name>-completed/. Deferred valid refinements do not block. Only after successful rename return COMPLETED / DONE. This includes zero-Worker runs. Continue after a failed archive may repeat finalization alone only if the saved result, provenance and check evidence establish completion and applicability to actual Git/worktree state; otherwise repeat only necessary checks or remaining work. No readiness marker. A lost terminal after rename never reactivates history or automatically repeats work.

Cancel requires explicit mode and safe writer/owner liveness, not intact request, completed Tasks or verification. If current is confirmed absent after legacy resolution, report no unfinished run rather than fabricate an archive or successful cancellation. Unconfirmed Task completion or corrupt files alone do not imply a live Writer. Rename the whole directory to results/<unique-name>-cancelled/; preserve project changes and unknown evidence. Only then return COMPLETED / CANCELLED with CompletedWorkers: 0.

Restart: perform read-only replacement preflight, resolve blocking questions and confirm full new request, authorization, original baseline and inherited provenance before renaming old current to results/<unique-name>-replaced/. Block EngineeringManagementRequired before archival. Exclusively create new current and persist new unchanged request, inherited baseline and provenance before mutating Product Intent or performing durable coverage. Never reattribute inherited changes. Archive failure stops replacement; failure after archival preserves old archive and any newly created current, without automatically restoring old state. Restart without current follows New including its baseline gate.

## Explicit legacy transition

Before normal entry, block unresolved old preparation/ state (including access errors). Under Root ownership and the same writer safety checks, explicitly migrate once with user authorization: compare original requests, exact Q/A, provenance and results to establish which directories belong to the same unfinished run. If only a confirmed unfinished preparation exists, rename it to current without replacement. If both are confirmed related, move only nonconflicting missing entries using no-overwrite operations; compare identical entries before removing redundant copies, and preserve conflicts for explicit user resolution. Keep the request/provenance identity evidence in the legacy source until all other entries are accounted for; process identical entries only after comparing their content. Remove the empty legacy container only after verifying every entry was preserved. If interruption leaves identity unclear, require explicit resolution, never guess. Repeat safely after interruption. Archive confirmed completed leftovers by whole-directory rename; when evidence is insufficient, ask for a decision and retain both sources. Never infer a legacy or completed run merely from missing request.md. Do not interpret legacy state.json as a state machine; preserve it and use explicit Cancel/Restart. Do not permit New until the transition is resolved. No ongoing dual-format support.

## Design boundary

Semantics and applicability belong to agents; mechanical ID resolution,
Always-rule enumeration, validation, persistence and policy lookup belong
to deterministic host operations. Product mutations belong to authorized
Intent owners, Engineering Rule mutations to `idd-engineering-change`.
Planner is read-only; Worker may make only proven monotonic refinements
to existing Product Intent. Introduce no lifecycle state, retry budget,
runtime or recovery subsystem without an independently approved contract.
