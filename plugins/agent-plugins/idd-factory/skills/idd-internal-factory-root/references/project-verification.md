# Project Verification Policy

Project verification provides implementation evidence. It is distinct from
`idd-intent-drift-audit`, which interprets implementation and verification
evidence relative to current Product Intent. A drift audit does not define a new
verification engine, and project-wide audit scope does not automatically run
every repository check.

`.idd/verification.yaml` is project-owned operational configuration, stored in Git beside `.idd/intent/`. It is not product intent, has no `IDD-NNNN` ID, and is not indexed in `.idd/intent/INDEX.md`. Intent specifications say what product behavior must be proved; this policy says which repository commands, user actions or audit Skills provide that evidence.

The file is YAML and is parsed directly as a complete YAML document:

```yaml
version: 1

checks:
  tests:
    run: dotnet test AiTestTickets.slnx
    timeout: 2m

default:
  use:
    - tests
```

Do not add Markdown headings or fenced code blocks. Markdown content in
`.idd/verification.yaml` is invalid YAML and blocks policy loading.

`version: 1` supports four stable contexts: `direct`, `subtask`, `checkpoint`, and `final`. A check has a stable ID and exactly one of `run`, `instructions` or `skill` (a nonempty installed Skill name). A `run` check may include `timeout` (`30s`, `2m`, `30m`, or `1h`) and may use `confirmation: required`. `instructions` are shown to the user and are `Not verified` until the user reports their result.

`default.use` is required. A context may have either `use` or ordered `rules`. Rules with `paths` apply only when they cover the complete changed scope; the first matching rule wins. A rule without `paths` is a context fallback and goes last. If none matches, use `default`. `checkpoint` is opt-in: if its section is absent, select no checks (never fall back to `default`). An explicitly present section uses the normal selection rules, including fallback. Skill checks may be selected only by `checkpoint` or `final`; reject any reference to a Skill check in `default`, `direct` or `subtask`, including unmatched rules. Do not merge matching rules or introduce `kind`, `fast`, `standard`, `extended`, `manual`, components, or a rule language.

Use changed paths for `direct`; task scope plus actual changes for `subtask`;
all covered changes for `checkpoint`; and the integrated Factory change for
`final`.

If `.idd/verification.yaml` is missing, `checkpoint` selects no checks; for other contexts continue with the repository/platform
fallback: project script, Make/task-runner target, CI command, then the platform
default. Report that fallback. Factory does not create a separate verification
state machine around this policy.

Other files, including Markdown files under `.idd/`, do not affect policy discovery or fallback. An existing YAML policy must never silently fall back: invalid YAML, Markdown headings or fenced YAML, an unsupported version, or a schema error blocks policy loading and the current operation. Validate unknown contexts/checks, missing or multiple `run`/`instructions`/`skill` definitions, empty Skill names, unsupported Skill contexts, `confirmation` or `timeout` on a Skill check, `confirmation` without `run`, conflicting context `use`/`rules`, rules without `use`, missing `default`, and unsafe rule fallbacks.

Run only automated checks assigned to the context. A verification Skill running as an audit must not dispatch Project Verification again, including fallback or nested Skill checks. Ask before a required confirmation check; a refusal is `Not verified` and cannot approve the context. Policy does not grant permissions or override sandbox, secret, network, destructive-command, or external-action restrictions. Record an unavailable check as `Not verified` with the precise reason and resumption condition.

For direct non-Factory implementation, completion requires conclusive evidence
for every assigned check. Missing user action remains `Not verified` and blocks
approval.

For Factory execution, each worker performs reasonable task-local checks itself.
Factory does not own a verification engine, retry budget, attempt lifecycle, or
verification evidence graph.

### Skill checks (Factory only)

Root resolves the named Skill through actual host-installed Skill discovery, including other packages; missing, ambiguous or unreadable Skills are `NOT_VERIFIED`. For each assigned Skill, launch a fresh generic native child without inherited transcript, using the existing correlated terminal wait and unique task identity. Give it the resolved installed Skill, repository root, original request (or saved path), `checkpoint` or `final` context, relevant run evidence and covered change scope, including committed and working-tree changes. Use the full run scope when a reliable narrower delta is unavailable. The Skill determines applicability and may use demonstrably current evidence. Root does not cache evidence. Require audit-only execution (native read-only permissions when available): no implementation, Product Intent or Engineering changes, no nested Project Verification dispatch. Never substitute a similarly named Skill or run its name as a shell command.

Require one trusted normal terminal result with exactly one `Status: PASS|FAIL|NOT_APPLICABLE|NOT_VERIFIED` and a nonempty `Reason:`; `FAIL` also requires actionable findings with evidence. `PASS` and justified `NOT_APPLICABLE` alone satisfy a Skill check. An absent, malformed, interrupted or unconfirmed result, unapproved mutation, or inconclusive evidence is `NOT_VERIFIED`, never success. Preserve existing host safety on uncertain child termination.

### Factory gates and recovery

Run configured `checkpoint` checks only at Root's safe rotation boundary, as specified by the Root protocol. `checkpoint` and `final` are independent; neither satisfies the other. When a fresh planner returns exactly `# Done`, the orchestration layer runs the
configured project `final` verification, or discovers and runs the applicable
repository/platform fallback when no policy exists. On success, Factory
continues to its normal finalization. On failure, persist only a bounded
diagnostic containing the failed
check/command, exit result, and relevant output, then invoke a fresh planner.
That planner decides whether a correction task is required. Use the same handoff for a failed or unverified checkpoint, identifying the context and check ID in `verification-failure.md`; repeat every assigned check in that context after corrections. If no progress is possible, use existing BLOCKED/NEEDS_INPUT handling.

Infrastructure failures follow the same handoff. The orchestration layer must
not repair and retry a failed final check directly. After correction and a new
planner `# Done`, repeat every assigned final check. A test command that exits
zero without executing tests does not establish successful test verification.

If no policy exists and successful discovery using the fallback order above
finds no applicable final check, explicitly report that no project-level
check was available or executed. Only then may `# Done` with conclusive
required task-local evidence (or a genuine no-work `# Done`) suffice.
Incomplete discovery or a discovered/configured check that cannot run,
is refused, fails or is `Not verified` must not be treated as absence of
a check. An invalid existing policy blocks loading; never fall back from it.
