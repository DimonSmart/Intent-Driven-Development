# IDD Use Cases

Intent-Driven Development separates durable product intent from temporary implementation work.

Use `idd-intent` for the normal workflow. Add optional `idd-factory` when implementation benefits from explicit multi-step orchestration.

In Factory, the original Request defines one complete Task. A Factory run
repeatedly plans bounded batches of tasks. Executors complete each task in order,
and strict final verification validates the complete result.

Projects may optionally keep durable implementation guardrails in
`.idd/engineering/`. The layer is absent by default and is not created by
`idd-project-init`. Direct implementation and Factory workers both apply it when
present. `idd-engineering-change` remains the ordinary owner of explicit durable
Rule add, modify, and remove operations; a new Factory entry may invoke that
owner during verified original Root Preparation before the first Task batch is accepted. When existing documentation already states accepted
durable Engineering decisions, `idd-intent-import` can migrate those decisions
alongside Product Intent without asking for the same decision again. Current
code patterns are never promoted automatically.

For project-specific commands, use `idd-verification-configure` to create
`.idd/verification.yaml`. It assigns checks by `direct`, `subtask`,
`checkpoint`, and `final` context without putting commands in product intent
or Engineering Rules.

See [Engineering Guardrails](engineering-guardrails.md) for the Intent versus
Engineering boundary and rule format.

## Selecting a workflow

Five IDD Intent commands are **manual-only**: `idd-help`, `idd-project-init`,
`idd-verification-configure`, `idd-glossary-build`, and `idd-skip`.
The additional `idd-intent-estimate` command supports **both explicit invocation
and automatic selection** for read-only Business Complexity Assessment.
The optional Factory plugin exposes `idd-factory-run` and `idd-factory-configure`.
Other registered workflows, including the read-only `idd-route` router, are
automatically selected from natural-language requests. In Claude Code these
automatic workflows are hidden from the slash-command menu while remaining
available to the model. Codex retains all registered skills; omitting
`agents/openai.yaml` for workflows does not guarantee their absence from
every host's user-visible skill list.

Internal protocols (Factory planner, Factory worker and Intent document creation)
are references belonging to other skills, not standalone commands.

## Find the Right Action

| Situation | What to do |
| --- | --- |
| An existing repository does not use IDD yet | Run `idd-project-init`. It can offer interactive bootstrap when implementation exists without current intent. |
| Existing implementation has little or unreliable product documentation | Ask to reconstruct and confirm the current Product Intent from the implementation. |
| Existing documents or customer conversations express current product knowledge and/or accepted durable Engineering decisions | Ask to import the supplied knowledge into separate Intent and Engineering layers. |
| Project terminology is genuinely ambiguous or project-specific | Explicitly run `idd-glossary-build` to create or update the optional glossary. |
| You need to confirm that IDD is installed and initialized correctly | Follow [Verify Installation](verify-installation.md). |
| You are starting from an idea | Run `idd-project-init`, then ask to clarify the first product behavior. |
| The requested feature is still unclear | Ask for `idd-intent-clarify` without changing intent or code. |
| You want fundamentally different ideas or opportunities | Ask for `idd-intent-brainstorm` to investigate and challenge alternatives, without writing Intent. |
| Product behavior must be added, changed, or removed | Describe the new behavior and ask to update Product Intent before implementation. |
| Current intent is already correct and only code must change | Ask to implement the already-confirmed behavior without changing Product Intent. |
| You need to assess target-product complexity from current Product Intent | Use `idd-intent-estimate`, optionally scoped to an area; it reads Intent only and never changes files. |
| You need to check whether code still matches intent | Ask to audit implementation conformance with an explicit focused or project-wide scope. |
| Existing behavior has been confirmed as product truth but is missing from established intent | Ask to record the confirmed existing behavior in current Product Intent. |
| Intent documents need semantic structure/ownership review | Ask for a semantic structure audit, a mechanical validity check, or focused normalization, as appropriate. |
| The implementation task is large or naturally multi-stage | Install `idd-factory` and use `idd-factory-run`. |
| A new IDD release is available | Follow [Updating IDD](updating-idd.md), then start a new session. |
| The request must deliberately bypass IDD | Use `idd-skip`. |

## Estimate Business Complexity from Intent

Use `/idd-intent-estimate` in Claude Code or choose the installed
`$idd-intent-estimate` skill in Codex. You can also ask *Assess the business
complexity of the current product based on its Intent*, or specify an area
(e.g. `IDD-0003`). This is a read-only `idd-intent` capability, not part of
Factory or an obligatory development stage.

The report distinguishes **functional scale**, **implementation difficulty**
and **confidence in the evidence**, using seven qualitative dimensions.
Unknown requirements are **Unknown**, not assumed Low. COSMIC Preparation lists
possible functional-process candidates and boundary questions; it **does not
calculate CFP**. Complexity does **not** predict effort, cost, deadlines, code
quality or work completed. No implementation is needed. Read the
[Business Complexity Assessment guide](business-complexity-assessment.md)
for examples and interpretation.

Structure audit evaluates how current Intent is organized; drift audit tests
implementation conformance; Clarify resolves one ambiguous requirement;
`idd-intent-estimate` analyzes target-product difficulty **without** reviewing
code or rewriting requirements.

## Audit Existing Intent and Implementation

Use the mechanisms for different questions:

```text
Check .idd/intent/ for mechanical consistency errors.

Check whether Product Intent documents have correct ownership and structure.

Audit whether the implementation conforms to current Product Intent.
```

For drift audit, state the scope explicitly. It may be one feature, one intent
document, an implementation area, a mismatch, or `project-wide`. A project-wide
audit builds an Intent-driven map first rather than performing a generic code
review.

Build/test/lint/analyzer commands remain project verification policy in
`.idd/verification.yaml`; they are evidence used by implementation and Factory
workflows, not a separate audit command.

## Initialize a Repository

Open the target repository and run:

```text
idd-project-init
```

The workflow creates the minimal project-owned IDD structure and records the integration in the active agent instructions. It does not copy plugin skills into the project and does not create an empty glossary.

When the repository contains meaningful implementation but no current `IDD-NNNN` documents, initialization asks whether to analyze the whole repository, analyze selected product areas, or skip bootstrap.

Installation and initialization commands are in the [README Quick Start](../README.md#quick-start).

## Verify Installation

After setup, or when IDD commands are unavailable in a new session, follow [Verify Installation](verify-installation.md) to confirm the marketplace, installed plugins, and repository initialization.

## Bootstrap An Undocumented Existing Product

Use when the project already works but its durable product meaning is not reliably documented:

```text
Analyze the existing implementation and propose an initial current Product Intent.
```

Or limit discovery:

```text
Reconstruct and propose current Product Intent for the desktop application and shared contracts.
Exclude the legacy migration utility and experiments.
```

Bootstrap maps the codebase, asks the user to confirm product boundaries, classifies discovered behavior and technical choices, and proposes a small initial set of specs, ADRs, and active spikes.

Current implementation is evidence, not product intent by itself. The workflow does not write current numbered intent until the user approves the semantic proposal.

Technical details are included only when confirmed as a durable product or compatibility contract or as an accepted architecture decision. Replaceable preferences and incidental implementation details stay out of `.idd/intent/`.

When bootstrap finds a small set of terminology candidates whose incorrect interpretation could change the understanding of intent, it may show those candidates and ask whether to hand them to `idd-glossary-build`. It does not create the glossary itself, and it does not offer one when no material ambiguity exists.

[Read the existing-project guide](existing-project.md)

## Import Existing Product Knowledge

Use when existing documentation or other source material already expresses product meaning:

```text
Import and propose current product intent from ./docs, relevant tests, the public API, and confirmed application behavior.
```

Import classifies supplied durable knowledge. Product behavior goes to Intent;
explicit accepted implementation-only durable decisions may go to Engineering.
Suggestions, alternatives, historical context, and code-derived patterns do not
become Rules. Import is not the reverse-discovery workflow for an undocumented
codebase.

Customer interviews, meeting transcripts, and chat logs can also seed a new
product or update an existing one. For example:

```text
Import the customer meeting transcripts from ./customer-meetings using mode: propose.
Extract established current requirements and decisions, reconcile corrections across
meetings, show source locations, and list open questions. Do not change files yet.
```

Review the proposal and clarify only material unresolved decisions. When ready,
request `mode: apply-safe` for the supplied sources and any confirmed answers;
it writes only unambiguous current decisions. An interview observation or a
developer's suggestion is not by itself a requirement. The import report traces
material decisions to available speakers and locations; it is not another
Intent document. Original transcripts remain unchanged. No implementation or
Factory run is implied.

Like bootstrap, import may identify genuinely ambiguous terminology. For an apply workflow it asks for explicit consent before handing approved candidates to `idd-glossary-build`. Proposal-only import reports candidates as an optional follow-up without creating files.

[Read the existing-project guide](existing-project.md)

## Build an Optional Project Glossary

Use the glossary only when terminology itself creates a material interpretation risk:

```text
idd-glossary-build
```

Or provide a focused scope:

```text
Use idd-glossary-build for the Topic, Aspect, Ticket, and Question Core terms.
Include the Russian names used in project discussions as aliases.
```

The governing rule is:

> The glossary contains not all project terms, but only terms whose incorrect interpretation could change the understanding of product intent.

The skill excludes ordinary technical terms, ordinary domain terms, private code identifiers, and task-local wording. It proposes a small entry set and waits for explicit approval before creating or changing `.idd/intent/GLOSSARY.md`.

Each entry contains only a canonical term, a short definition, and optionally `Aliases`. Aliases may include synonyms, old names, abbreviations, spelling variants, transliterations, and names in other languages.

The glossary defines vocabulary, not behavior. Behavioral rules remain in numbered specs. The file is optional, unnumbered, and absent by default.

## Start a New Product

Clarify the product before creating unnecessary structure:

```text
Help me clarify the first useful product behavior. Do not change files yet.
```

After the intent is clear, record it and implement the smallest useful slice.

[Read the new-project guide](new-project.md)

## Clarify Product Intent

Use when product behavior, boundaries, constraints, or expected outcomes are not yet clear:

```text
Clarify this feature before changing product intent or code.
```

The result should clarify product meaning rather than produce an implementation plan. Use `idd-intent-clarify` when a concrete proposed requirement needs clarification. It asks only essential questions and may provide Specification-Ready Intent directly when enough is known.

## Explore Alternative Product Directions

Use `idd-intent-brainstorm` when you want fundamentally different approaches rather than a shorter version of the same idea:

```text
Brainstorm different ways to make archives convenient in a file manager, including unconventional approaches. Investigate and challenge the options; do not edit files or choose for me.
```

Brainstorm can inspect relevant project context and, when tools are available, external analogs. Its Decision Brief is temporary, not a new `.idd/intent/` record. The user may continue exploring, select a direction for Clarify, or explicitly approve enough behavior for `idd-intent-change`. Neither skill is a mandatory precursor to a clear, confirmed Product change. In Claude Code describe the workflow naturally (automatic workflows are not slash commands); in Codex you can also choose the installed skill by ID.

## Add, Change, or Remove Product Behavior

Describe the product change rather than expected code edits:

```text
Users must be able to compare two local folders without modifying either side. Update Product Intent before implementing the behavior.
```

The workflow updates the current owning intent document. When required, it also
creates a new owning spec, ADR, or spike through an internal document-creation
workflow, without a separate public skill. A new spec is created only when no
existing spec owns that product area. Likewise, an ADR is created only when a
confirmed architectural decision has no existing architectural owner. Changes
within the same area update the owning living ADR in place with its stable ID.

## Update an Architectural Decision

ADRs are living descriptions of **accepted current architecture**. When a
technical approach changes, find the ADR that already owns the architectural
area, update its decision, rationale, alternatives and consequences, and retain
its `IDD-NNNN` identifier. Relevant findings from earlier experiments may
explain why the new choice is justified; a chronology of old decisions belongs
in Git. Do not write `Status`, `Supersedes`, or `Superseded By` metadata.

Create a separate ADR only for an independently owned architectural decision.
If the choice remains unresolved, investigate through a spike or obtain the
missing decision before recording accepted architecture. Code divergence
alone does not establish that the ADR has changed. The ADR documents the
accepted target, which may precede its implementation.

## Implement from Current Intent

For focused implementation when current intent is already correct:

```text
Implement the folder comparison behavior from current Product Intent. Do not change product requirements.
```

The workflow reads relevant intent, applies every Always Engineering Rule plus
semantically relevant Conditional Engineering Rules when the optional layer
exists, inspects the affected code, implements the change, and verifies the
result.

## Verify an Existing Implementation

Use after bootstrap, refactoring, agent-generated changes, migrations, or
whenever implementation may have diverged from product intent or applicable
Engineering Guardrails:

```text
Audit the comparison workflow implementation against current Product Intent.
```

## Update Intent from Confirmed Behavior

When one existing implementation behavior has been explicitly confirmed as product truth and an established intent model already exists:

```text
Record the confirmed retry behavior in the existing Product Intent model.
```

Do not use this narrow workflow as a replacement for initial codebase bootstrap. Do not promote accidental implementation details into requirements.

## Audit and Normalize Intent

Diagnostic review without edits:

```text
Check Product Intent documents for semantic structure and ownership problems.
```

Mechanical consistency checks:

```text
Check current IDD documents for mechanical consistency errors.
```

Focused structural cleanup without changing product meaning:

```text
Normalize the documents for topic X without changing product meaning. Propose the changes first.
```

Audit and lint may inspect an existing glossary, but they do not build or maintain it. Use `idd-glossary-build` explicitly for glossary changes.

## Let Factory select implementation details

Factory normally chooses compatible algorithms, libraries, private
structures and new-app configuration values without asking you to pick
among equally valid technical options. A selected technique is not
automatically a future-facing Engineering standard. "Choose yourself"
confirms this limited autonomy; it cannot waive Product Intent, Engineering
Rules, explicit scope, account/expense permissions, or a product contract.

If one delegated storage method triggers a Conditional Rule requiring
secret protection, Planner must supply that Rule's ID *before* Worker
chooses, or narrow the implementation. Worker cannot expand the packet
and must report insufficient rule coverage. Missing product/policy
requirements at request preflight stop before `current/` exists.
A genuine question from a later initial Planner instead uses
`current/question.md` and leaves the run unfinished. Uncertain
platform API facts can be investigated through a bounded research Task.

## Use Factory for Larger Work

Install optional `idd-factory`, then provide the complete task once:

```text
Use idd-factory-run to implement the task described in ./ui-audit.md.
```

For a new end-to-end run, Factory performs read-only preflight and the Git
baseline gate, then exclusively creates .idd/factory/current/. It persists
the full unchanged request, immutable baseline and provenance before owner
mutations. Engineering and Product owners prepare durable coverage; the
fresh initial Planner may return Question, Done or Tasks. The exact
question/answers stay in current with the plan and all remaining evidence.
Only a validated Task batch starts Workers. Planner is read-only and Worker
may only refine existing Product Intent monotonically.

Continue resumes the same run with saved request, Q/A and provenance, without
inherited transcripts. Unrelated New cannot silently displace or resume it.
Engineering changes are permitted only through the normal owner in verified
original Root Preparation before acceptance of the first Task batch.
On Done or Cancel, Factory archives the whole directory into results/;
Restart archives the old run before creating a new current and changing
Product Intent. No archive blocks independent New.

Only after an unexpected interruption use:

```text
Continue the current IDD Factory work.
```

[Read the Factory workflow guide](factory-workflow.md)  
[See the Factory skills reference](factory-skills.md)

## Update IDD

IDD is actively developed, and new versions are released periodically. Follow [Updating IDD](updating-idd.md) to refresh the marketplace, update or reinstall the installed plugins, verify the versions, and load the update in a new session.

## Inspect Routing

You can describe requests naturally and let the internal `idd-route` workflow
choose the smallest safe path. For a read-only diagnostic, send a self-contained
request and explicitly forbid execution:

```text
Classify this request using IDD: "Check whether the authorization implementation
matches the current Product Intent." Show the chosen route and recommended
first skill, but do not execute the workflow or change any files.
```

For such a request the route is `route-only`, with `Current handoff: none`.
The router does not invoke the recommended workflow. If it recommends a
manual-only command, you must still invoke or select that command explicitly.

Requests to reconstruct initial intent for an existing undocumented implementation route to `idd-intent-bootstrap`; existing source specifications that need normalization route to `idd-intent-import`.

Ordinary explicit durable implementation-policy mutations route to
`engineering-change` and `idd-engineering-change`. Raw supplied knowledge
continues to route to `idd-intent-import` even when it includes already-decided
Engineering policy. Product behavior continues to route to `product-change`;
repeated implementation patterns alone do not select Engineering.

Glossary construction remains manual-only. Run `idd-glossary-build` explicitly or accept an explicit bootstrap/import offer.

## Skip IDD Deliberately

When a request must be performed without IDD routing or durable intent changes:

```text
idd-skip
```

This is an explicit escape hatch, not the default workflow.

## Core Rule

Keep durable product truth in numbered documents under `.idd/intent/`.

Keep only deliberately selected ambiguous project vocabulary in the optional `GLOSSARY.md`.

Keep discovery reports, source inventories, confidence notes, plans, task states, reviews, implementation attempts, and Factory execution data temporary.

Let Git preserve history.
