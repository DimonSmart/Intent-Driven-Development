# Intent Preflight

Intent Preflight remains the Product-specific semantic analysis used by the
Factory entry workflow. For a new Factory run, the entry workflow wraps it in a
broader durable preflight that may also coordinate explicit Engineering
management during authorized initial Preparation.

The internal Factory Root, never the public Supervisor, owns Factory Preflight
and coordinates its authorized durable owners. Factory preflight is not a
planner task, worker task, runtime, state machine, or transaction subsystem.

## Logical request

Resolve one complete self-contained logical request before semantic analysis.

Preserve user-authored request text and explicitly supplied textual inputs
losslessly. Materialize pasted text, attachments whose textual content is part of
the request, and request-local textual documents that the user explicitly cites
as part of the task. Host-local paths and attachment identifiers are transport
metadata, not durable semantics.

The materialized request is authoritative. Do not substitute a route summary,
generated summary, implementation plan, planner result, Engineering summary,
Intent diff, or extracted bullet list.

The same complete logical request is used for Product analysis, Engineering
handoff, durable coverage validation, and eventual
`.idd/factory/current/request.md`.

## Modes

New requires absent current and resolved legacy state; do not replace or resume implicitly. For New, first perform read-only request/scope, host and managed Git baseline checks. Exclusively create current (use a single directory-create primitive that fails if the destination exists, not check-then-create with exist-ok). Save complete unchanged request, immutable original baseline and bounded provenance before any owner or implementation mutation. Preserve partial initialization and never substitute current HEAD for missing original baseline. Run Engineering then Product owner workflows, verify durable coverage, and invoke the initial Planner inside current. Save exact Q/A and renew authorized coverage as needed; valid Tasks are persisted in plan.md before Worker dispatch. Done goes to final verification and archival; Question, BLOCKED, invalid output and batch rotation preserve current. There is no separate activation or transfer.

Continue reconciles current's original request, Q/A, baseline, provenance and actual Git without New's cleanliness gate. Missing mandatory data blocks or requires explicit recovery decision. Answer requires exact current/question.md, binds verbatim Q/A to original request and records it before any new Planner. A pre-initialization question instead requires the complete clarified request.

Explicit Restart and Cancel follow Root's Run finalization and archival contract, including writer safety, immutable inherited baseline, read-only replacement checks before archival and no Engineering-changing replacement. Preserve selected mode on interruption recovery. Cancel never undoes project changes or requires proof of completed work.

Root automatically reconciles only outcomes established unambiguously by
saved provenance, Git/repository reality and trusted normal terminal results.
A fresh explicit Continue after a previous top-level host turn ended (including
quota/usage exhaustion or transport loss) is authorized recovery, not a New
run. Use the ended host invocation and available native child-status evidence
to establish no prior Writer remains active. An aborted child transcript,
missing successful terminal or pending provenance checkpoint alone cannot
establish that a Writer is still alive. Do not require manual OS inspection
in their absence. If the host actually reports a surviving Writer, the old
top-level invocation remains active, or host liveness is specifically
unresolved, block before a new Writer and explain the observed conflict.

Writer absence establishes ONLY re-entry safety, not Task success. Reconcile
pending `plan.md`, `completed.md`, provenance and Git before proceeding;
preserve verified completed Tasks and all partial edits, and replan or finish
only uncompleted work. Never mark an interrupted Worker successful based on
its file changes or a stopped host turn. When multiple plausible outcomes
would require different mutations, do not guess, retry or delete evidence:
save an exact question in the existing current/question.md
when applicable and return NEEDS_INPUT. Do not introduce a new lifecycle
status, state file or retry counter.

Supervisor supplies the mode and exact user input, but does not independently
classify the request, execute owner workflows or delete temporary state.

## Requested scope

- `route-only`: describe the route; do not mutate Product Intent or
  Engineering and do not start Factory.
- `intent-only`: perform only durable knowledge-side work. Product Intent
  preparation and Engineering management are both allowed when the request
  requires them; implementation and Factory orchestration do not start.
- `intent-preserving`: never change approved Product decisions or Engineering
  Rules. Mutating Product/Engineering preflight is forbidden. Only Factory
  Workers may add proven monotonic refinements to existing Intent owners,
  unless the user explicitly forbids such edits. Do not silently expand scope.
- `end-to-end`: prepare required durable knowledge, validate it, then start
  implementation/Factory when no blocker remains.

Explicit scope limits win.

## Product Intent classification

Classify the complete logical request against current durable Product Intent as
one of:

### AlreadyCovered

Current Intent already determines the requested durable product behavior. Do not
write Product Intent.

### ExplicitIntentChange

The request explicitly defines new or changed durable product behavior and
contains enough decisions to record it safely. Resolve the safe current owner or
possible internal document-creation path inside `idd-intent-change` during
analysis, but defer the actual Product Intent mutation until required
Engineering management has completed as
`success` or `no-op`.

Product Intent mutation remains owned by the normal Intent workflows, primarily
`idd-intent-change`.

### MissingIntentDecision

Safe implementation requires a durable product decision that is not determined
by the request or current Intent. Stop before durable writes and ask the minimum
question. Do not guess or turn the decision into a Factory task.

### ImplementationOnly

The request changes implementation without changing product truth. Do not write
Product Intent.

Technical uncertainty is not automatically missing Intent. When product
semantics are known but implementation needs investigation, durable preflight
may succeed and Factory can plan implementation/research work later.

## Factory-level Engineering disposition

Factory preflight does not duplicate the semantic planning already owned by
`idd-engineering-change`. At entry level determine only whether Engineering
management is a separate durable concern.

### NoEngineeringManagementNeeded

The request contains no explicit new/changed/removed durable
implementation-only project decision. A yet-unchosen technical approach
does not require Engineering management, even when complex, long-lived,
cross-file, or requiring research, and even without "choose yourself".
Always and relevant Conditional Engineering Rules still apply.

Ordinary implementation details, task-local technical suggestions, temporary
migration instructions, class/file names, package suggestions, methods, DI
wiring, implementation order, test steps, and research hypotheses do not by
themselves create Engineering Rules.

### EngineeringManagementRequired

The request explicitly contains one or more authoritative durable
implementation-only project policy decisions. Picking a library for this
Task or suggesting a plausible standard is not authority to create that
standard. Delegating ordinary implementation choice does not authorize
unbounded future-facing policy changes.

Invoke normal `idd-engineering-change` with the complete logical request, not
a lossy Engineering-only summary. That workflow alone owns semantic grouping,
current owner resolution, `new`, equivalence, modify, add/remove/no-op
planning, allocator handling, mutation, and Mechanical Engineering Validation.

Handle its result exactly:

```text
success   -> durable Engineering prepared; continue
no-op     -> durable Engineering already satisfied; continue
ambiguous -> preserve current and stop
blocked   -> preserve current and stop
```

Do not introduce a Factory-level `EngineeringAlreadyCovered`. If an explicit
decision is already represented, `idd-engineering-change` is responsible for
returning `no-op`.

### EngineeringDecisionMissing

Correct continuation actually requires a missing normative implementation-only
project decision not determined by the authoritative request or existing
Rules and not within Factory authority. First rule out compliant autonomous
implementation choices and uncertainty resolvable by research.
EngineeringDecisionMissing does not mean "an implementation approach is
still unchosen", regardless of how long it would last.

This genuine request-level blocker stops before all durable writes including
`.idd/factory/current/`; ask a minimum substantive policy question or
return a precise blocker. This is NOT an initial Planner `# Question`,
which can arise only after successful request-level preflight. Do not create
a new preflight question storage mechanism.

## Engineering boundary and discovery

Use the established Engineering boundary:

> Could another implementation completely preserve the product contract and
> still violate this constraint?

If yes, the constraint may be Engineering when the request explicitly makes it a
durable project decision.

When `.idd/engineering/` exists, Factory-level applicability analysis may read
README, INDEX, and only genuinely relevant Rules needed to understand the
boundary. Do not use that reading to duplicate owner mapping, duplicate
detection, allocator logic, or semantic equivalence.

If the layer is absent, that is valid. Do not warn and do not create it merely
because Factory starts. Only `idd-engineering-change` may lazily bootstrap the
layer when its own semantic plan contains a real new Rule.

Do not replace semantic Engineering decisions with filename, keyword, extension,
project-type, embedding, similarity, or deterministic technology heuristics.

## Request-level blockers before durable writes

Before invoking any durable mutation owner, detect every blocker that can be
determined directly from the complete request and requested scope, including:

- `MissingIntentDecision`;
- `EngineeringDecisionMissing`;
- mutually exclusive requirements inside the request;
- forbidden durable mutation under the requested scope;
- inability to materialize the complete logical request;
- obviously malformed request-local source required to make the request
  complete;
- Engineering-changing replacement while
  `.idd/factory/current/` exists.

A request-level blocker means:

```text
no Product Intent mutation
no Engineering mutation
no new Factory state
```

## New-run ordering

Before any durable owner or Factory write, the Factory Root checks that
the host supports fresh generic native children and that the installed
`idd-internal-factory-planner/SKILL.md` and
`idd-internal-factory-worker/SKILL.md` are accessible from the same
`idd-factory` package version as the Root. Registered Factory-specific
agent roles or `agent_type` values are not required. The public Supervisor
checks nested native dispatch and the installed Root Skill; the internal Root
checks Planner/Worker Skill paths and native spawn readiness under its own
protocol. These checks are prerequisites to (not substitutes for) the
following normative phases.

For New, first perform read-only request/scope, host and managed Git baseline checks. Exclusively create current (use a single directory-create primitive that fails if the destination exists, not check-then-create with exist-ok). Save complete unchanged request, immutable original baseline and bounded provenance before any owner or implementation mutation. Preserve partial initialization and never substitute current HEAD for missing original baseline. Run Engineering then Product owner workflows, verify durable coverage, and invoke the initial Planner inside current. Save exact Q/A and renew authorized coverage as needed; valid Tasks are persisted in plan.md before Worker dispatch. Done goes to final verification and archival; Question, BLOCKED, invalid output and batch rotation preserve current. There is no separate activation or transfer.

Engineering precedes Product. Failed owner mutations retain recovery context; no rollback.

## Original Git baseline and preflight provenance

The cleanliness gate applies **only to a new independent run**, not to
continuation, saved preparation recovery or valid active-run replacement.
From the repository root check
`git status --porcelain=v1 -z --untracked-files=all -- .idd/intent/ .idd/engineering/`
including staged/unstaged/untracked, deleted and renamed paths. Parse NUL
delimiters, including rename pairs, never split by whitespace. The optional
Engineering directory may be absent. Dirty code/tests outside the managed
paths do not block a new run. Refuse a dirty managed tree with affected paths;
never auto-commit. Resolve a real full `HEAD^{commit}` SHA (pass the revision as one literal,
quoted argument in shells such as PowerShell) and check again immediately
before mutating if managed state could have changed. An invocation/shell
parsing failure is not evidence of an absent commit.

Save the original complete request and `current/baseline.md` (immutable
full HEAD SHA, sanitized Git repository identity, managed-document cleanliness
checkpoint, no secrets/one-off path as sole identity), and bounded
`current/provenance.md` **before any mutating owner**. Checkpoint each
preflight/Worker action with pending before-state then after-state,
owner/phase, affected IDD paths, original/current SHA, needed hashes/hunks,
result and exact user request/Q/A authorizing normative owner decisions.
An interrupted mutation without trustworthy after-evidence is
`external-unknown`, not automatically authorized. Owner name, passing
tests or a commit alone do not confer normative permission. A completed
owner action is not blindly replayed on recovery.

The effective contract consists of original obligations plus exactly
authorized owner workflow changes. Monotonic Worker refinements must
preserve this contract; later authorized owner changes supersede only the
explicitly changed obligation. Original baseline is not a clean snapshot
of all code and must never move forward on reentry, commits or replacement.
Unattributed/external edits are preserved, not attributed to Factory.

On active/preparation continuation, recover saved request, Q/A, baseline,
provenance and actual repository, without demanding clean Git or a new
commit. Inspect pending actions semantically to avoid duplicate writes; if
a possibly completed owner cannot be safely reconciled, stop the unsafe
action with concrete diagnosis. Never auto-rollback. Legacy pre-baseline
runs may continue conservatively without newly granted Worker Intent edits;
missing baseline for a known-new run is corruption. If original Git objects
are unavailable, report and block autonomous refinements rather than
fabricating a replacement SHA. Validate partial initialization and reconcile saved evidence; never recreate a missing baseline from current HEAD. A nonterminal native wait timeout does not imply a child writer ended
or failed: re-arm a long native wait for the same running child without
interrupting it or creating a new Writer. On actual host failure or explicit
interruption, end THIS invocation without replacement work. On later explicit
Continue after the top-level host turn ended, verify no live old Writer
through the host lifecycle/native child evidence, then reconcile pending
checkpoints and partial Git changes. An unclosed checkpoint is NOT evidence
of writer liveness, and manual process inspection is not a routine recovery
step. Block a new Writer only on an observed active old Writer or specifically
unresolved host liveness, never solely on an unconfirmed Task result.

## Durable coverage validation

After durable preparation and before implementation, validate against the
complete logical request.

Check at least:

- requested durable Product behavior is represented by current Product Intent;
- every explicit durable Engineering concern was handled by
  `idd-engineering-change` and ended as `success` or `no-op`;
- material safety and compatibility constraints were preserved;
- explicit non-goals were preserved;
- current durable knowledge does not contradict the authoritative request;
- implementation-only detail did not leak into Product Intent;
- task-local/temporary implementation detail did not leak into Engineering;
- Product Intent and Engineering do not contradict one another;
- no durable decision required before implementation remains unresolved;
- an existing Engineering layer remains structurally valid.

Coverage is not incomplete simply because an implementation detail, private
algorithm, compatible new-app identifier or library remains to be chosen.
Validate the original full logical request against authoritative contracts;
never hide an absent normative decision inside Task/configuration instead.

Engineering coverage validation does not repeat Engineering owner mapping or
semantic equivalence.

## Request identity

The full unchanged request, original baseline and provenance are persisted in current before owner mutations. First Planner requires verified durable coverage. The directory, not request.md or plan.md, establishes unfinished state.

## Preparation questions and renewed coverage

The initial Planner is the ordinary read-only Factory Planner with three
normal `# Task`, `# Question`, and `# Done` outcomes and a distinct
diagnostic `BLOCKED` failure form (`BLOCKED` followed by one nonempty
`Reason:` line). A valid Planner `BLOCKED`, malformed output or
unconfirmed native child terminal result stops Root with a precise existing
`Status: BLOCKED` diagnostic, preserving current, without inventing a question or plan or automatically retrying. Only a genuine
`# Question` can initiate saved Q/A. A valid single Question before first accepted Task batch remains in `current/question.md`; record exact
chronological Q/A in `current/answers.md`. Classify the whole base request
plus every applicable clarification, not the last answer alone. Before any new
durable mutation, repeat request-level blocker checks, including conflicts and
the original requested scope. Answers do not implicitly relax `intent-preserving`
or other explicit restrictions.

An implementation-local answer does not create a Rule. Authorized Engineering
answers go to `idd-engineering-change` with the full original request, all
relevant exact Q/A and the latest exact question. Authorized product changes
go to normal Intent owners. Both types may apply to the same answer; Engineering
must complete before Product Intent mutation. Handle `success`/`no-op` by
renewed coverage validation; `ambiguous`/`blocked` stop and preserve
current. Completed durable writes are not rolled back.

Coverage considers the original base request, applicable exact clarifications,
current durable knowledge, safety, non-goals, structural Engineering validity
and requested scope. A materially changed repository or durable layer after
planning invalidates stale Tasks and requires fresh planning. Invalid Planner
output is a protocol diagnostic, not an executable batch. Questions may repeat
only after meaningful new user input or repository change; no blind retries.

`# Done` before the first Worker follows the same final verification, review and archival as any other Done. Store bounded failure in current/verification-failure.md; unverified or unchanged repeated failure blocks.

## Replacement semantics

Follow Root's Run finalization and archival contract. Reconcile inherited provenance and baseline, complete read-only replacement preflight and resolve blocking questions before archiving old current. EngineeringManagementRequired blocks replacement before archival or mutations. Only after archival and exclusive new current initialization may authorized Product mutations and durable coverage proceed. Never restore the old run automatically.

## Planner questions after first accepted Task batch

A later fresh planner may return one `# Question` only when no next
implementation task should run before a user decision.

When the user answers:

1. if the answer changes Product Intent, use the normal outer Product Intent
   workflow when allowed, then append the exact Q/A and start a fresh planner;
2. if it is an ordinary implementation decision, change no durable knowledge,
   append the exact Q/A, and start a fresh planner;
3. if it introduces a new durable Engineering decision, do not call
   `idd-engineering-change` after the first Task batch has been accepted. Keep
   Factory paused and require completion/cancellation followed by a new complete
   request that includes the original request and the Engineering decision.

Never patch a Rule directly, weaken the active-run guard, convert the Engineering
decision into a worker task, or auto-cancel/restart Factory.

## Boundary

Factory entry preflight coordinates durable preparation inside current, before the first Task batch is accepted.

Product Intent workflows own Product Intent mutations.
`idd-engineering-change` owns ordinary Engineering Rule mutations.

Factory Planner is read-only; Factory Worker may only add verified monotonic
refinements to existing Intent owners. Neither Planner nor Worker edits
Engineering Rules or independently authorizes new Product decisions.

Nothing in this contract creates a new Factory runtime, state machine,
transaction/rollback subsystem, deterministic semantic classifier, JSON schema,
standalone durable-preflight skill, or Engineering guard bypass.
