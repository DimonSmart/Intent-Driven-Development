# Intent-Driven Development

<p align="center">
  <img src="https://raw.githubusercontent.com/DimonSmart/Intent-Driven-Development/v2.0.120/docs/assets/idd-thought-experiment.png" alt="Intent-Driven Development thought experiment: delete the implementation, keep only the intent, and rebuild the product" />
</p>

<p align="center">
  <strong>Durable product intent for disposable implementations.</strong>
</p>

**Install with your agent:** send it [this repository URL](https://github.com/DimonSmart/Intent-Driven-Development)
and say “Install IDD.” No additional prompt is needed.
[Installation instructions for agents](#installation-instructions-for-agents) · [Manual setup](#quick-start)

[**Explore the interactive IDD diagrams**](https://dimonsmart.github.io/Intent-Driven-Development/) — Overview, Intent Lifecycle, Factory Execution, and Quality & Conformance.

## COSMIC Functional Size Measurement

The read-only `idd-intent-cosmic` command estimates functional size from current `.idd/intent/` using COSMIC v5.0 E/X/R/W. Approximate sizing is the default: use logical implications and minimal conventional assumptions, group owner-defined processes by functional area, and return a compact Markdown report with CFP and indicative person-hours (default 3 hours/CFP, illustrative; user rate overrides). Strict evidence-only measurement is available on request. Internal links do not increase CFP; incomplete scope is labeled as an assessed subtotal. Native agents, hierarchical reduction and reusable external numbered Markdown extraction packets are optional scaling tools, not prerequisites. Reused packets disclose unverified freshness; explicit refresh/clear is supported. Assumptions never modify Product Intent. See [usage, examples and limitations](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/cosmic-functional-size.md).

## What Is Intent-Driven Development?

Intent-Driven Development (IDD) is a lightweight methodology and plugin toolkit for AI-assisted software development.

IDD turns product specifications into durable working memory for Coding Agents. Instead of accumulating plans, task states, review notes, and obsolete implementation details, it keeps a compact and up-to-date description of what the product must do.

Agents get the context they need to understand, implement, and verify changes. Temporary implementation work remains temporary, while Git preserves history.

> **Delete the implementation. Keep only the intent. Can a Coding Agent rebuild the product?**

IDD organizes product knowledge so the answer can move closer to **yes**.

## Why IDD?

- **One current source of product truth.** Intent documents describe what the product must continue to do.
- **Less workflow debris.** Plans, task states, reviews, and implementation attempts do not accumulate in the repository.
- **Lower context overhead.** Agents read relevant current intent instead of a growing archive of workflow documents.
- **Replaceable implementations.** Product knowledge survives refactoring, tool changes, agent changes, and rewrites.
- **Git owns history.** Specifications stay current; Git records how they and the implementation changed.

## Real-world IDD Showcase

IDD is used in substantial public projects, not only small examples. **[CSharpFar](https://github.com/DimonSmart/CSharpFar)** includes a custom terminal window and UI subsystem, dual-panel file management, remote providers, and extensive behavior specifications. **[CSharpGit](https://github.com/DimonSmart/CSharpGit)** applies durable Intent to a cross-platform Git desktop client with history editing, repository-state coordination, and platform-specific presentation concerns.

[Explore the Real-world IDD Showcase](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/real-world-showcase.md) for real demos, measured source-code scope, and direct links to the projects' current Intent documents.

## Core Intent Plugin and Optional Factory

### `idd-intent` — durable product memory

`idd-intent` is the core IDD plugin. It helps Coding Agents create, maintain, use, and verify the current product intent.

It is a complete standalone plugin and is sufficient for normal IDD workflows. Start here.

### `idd-factory` — lightweight implementation orchestration

`idd-factory` is an optional plugin for larger tasks that benefit from incremental planning and implementation in separate fresh native-agent contexts.

Projects can optionally keep `.idd/engineering/` as their Git-owned durable implementation guardrails and `.idd/verification.yaml` as their operational verification policy. Engineering Rules stay separate from product intent; verification policy keeps repository commands separate from both. `idd-project-init` does not create the optional Engineering layer automatically.

Factory is actively developed with a strong focus on token efficiency. Its primary optimization target is to make structured Factory-driven implementation cost close to equivalent direct Coding Agent commands in token usage — adding control and reliability without turning orchestration into a token multiplier.

The direction is maximum economy: native child agents, no model-driven polling, compact temporary state, minimal handoffs, and only as much orchestration as the task actually needs. Install Factory when that additional structure is useful; keep using `idd-intent` alone when a direct workflow is enough.

<details>
<summary><strong>Why is Factory a separate plugin?</strong></summary>

`idd-intent` is complete on its own. Factory adds orchestration for complex, multi-step work, so you only install it when you need it.

</details>

## Clarification versus Brainstorm

Two optional, read-only Product exploration workflows have different purposes:

- `idd-intent-clarify` narrows one proposed Product requirement, resolves missing behavior and justified complexity, and prepares an explicit confirmation or an already-confirmed specification-ready handoff.
- `idd-intent-brainstorm` explores substantially different strategies and challenges assumptions; it may produce a temporary Decision Brief without selecting a single winner.

Ask naturally to **clarify this requirement**, or to **brainstorm alternative ways to solve this problem**. In Codex the installed `idd-intent` plugin also exposes the skill by its ID; Claude Code can select it automatically through natural language rather than a slash command. Neither skill writes Product Intent, and neither is mandatory before a clear user-confirmed `idd-intent-change`. Only explicitly approved Product decisions may be handed to that owner. Exploratory hypotheses and discussions are not persisted in `.idd/intent/`.

## Business Complexity Assessment

`idd-intent-estimate` assesses the **required target product** from current
`.idd/intent/` specifications, including projects with no code. Its read-only
Markdown report distinguishes **Product Scope** (Small/Medium/Large),
**Implementation Complexity** (Low/Medium/High), and **Assessment Confidence**
(Low/Medium/High), plus seven qualitative complexity dimensions. A preliminary
**COSMIC Preparation** section identifies possible future measurement boundaries
and functional-process candidates without calculating CFP. It does **not**
predict budget, deadlines, effort, remaining work, or code quality.

Ask naturally to *assess business complexity from current Product Intent* or
invoke `/idd-intent-estimate` in Claude Code and select the installed
`$idd-intent-estimate` skill in Codex. Both explicit and automatic invocation
are supported; the command's visibility depends on the host/version. Scope can
be limited to a product area or specific IDD IDs. No Factory plugin is required.

See [Business Complexity Assessment](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/business-complexity-assessment.md)
for report interpretation, COSMIC boundaries, examples and limitations.

## Visual Intent discovery

`idd-intent-visual-brainstorm` helps turn screenshots, visual inspiration and
UI mockups into user-confirmed visual requirements. It explains professional
design vocabulary in ordinary language and, when available, shows comparison
cards from a bundled Visual Intent Reference Library (or an explicitly supplied project override).

Maintain distributable cards under `src/canonical/visual-intent-library/`:
place `VISUAL_INTENT_CATALOG.md` next to `Images/` and regenerate the plugin.
The installed plugin uses those bundled cards by default; an explicitly
provided local library may override them. No Windows drive is assumed.

Discovery is read-only. After the user confirms which visual qualities are
Essential, Preferred, Free or Avoid, `idd-intent-change` can persist and later
modify/remove the scoped durable meaning in its existing owning specification.
The brainstorm alone does not write Product Intent; confirmed handoffs can be
saved separately without restarting discovery.

Branch development and local validation are documented in
[Testing plugins locally](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/local-plugin-development.md).
Windows Codex users can switch between published and local IDD using
`scripts/Switch-Idd-Codex.bat published` or `scripts/Switch-Idd-Codex.bat local`.

## Quick Start

Install the core `idd-intent` plugin. For complex, multi-step implementation tasks, you can also install the optional `idd-factory` plugin.

### Installation instructions for agents

If the user asks you to install IDD and gives you this repository URL, use
this procedure. Perform the installation through the current agent host
rather than merely returning commands, whenever its capabilities and the
user's authorization allow it.

1. Identify the **active host** and its plugin-installation mechanism. Use
   the corresponding instructions below (Claude Code, Codex, or portable
   Agent Plugins). The published source is the `marketplace` branch of
   `DimonSmart/Intent-Driven-Development`, not `main`.
2. Inspect existing plugin registrations. Install and enable `idd-intent`
   by default. Install `idd-factory` only if requested; it needs the
   matching Intent version. If the requested installation is already
   enabled and current, report that instead of reinstalling.
3. Use the host's supported installation mechanism. Preserve existing
   agent configuration and the target repository. Do not copy IDD
   instructions into the target project as a substitute for installing.
   If a command or permission is unavailable, state exactly what the user
   must do; do not claim installation succeeded.
4. Verify the installed and enabled plugin(s), their versions and skill
   resources. See [Verify Installation](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/verify-installation.md).
   Report the result and whether the user must start a fresh agent session
   to load the skills. Do not claim runtime compatibility from a download alone.

Installation does not initialize the current repository. Run
`idd-project-init` only when the user asks to set up IDD in that project.

### Claude Code

```bash
claude plugin marketplace add DimonSmart/Intent-Driven-Development@marketplace
claude plugin install idd-intent@intent-driven-development

# Optional: Factory orchestration
claude plugin install idd-factory@intent-driven-development
```

### Codex

```bash
codex plugin marketplace add DimonSmart/Intent-Driven-Development --ref marketplace
codex plugin add idd-intent@intent-driven-development

# Optional: Factory orchestration
codex plugin add idd-factory@intent-driven-development
```

### Portable Agent Plugins

Clients supporting the [Agent Plugins](https://agent-plugins.org/) standard can
install the following complete package directories from the published
`marketplace` branch of
`https://github.com/DimonSmart/Intent-Driven-Development.git`:

| Plugin | Directory |
| --- | --- |
| [IDD Intent](https://github.com/DimonSmart/Intent-Driven-Development/tree/marketplace/plugins/agent-plugins/idd-intent) | `plugins/agent-plugins/idd-intent` |
| [IDD Factory](https://github.com/DimonSmart/Intent-Driven-Development/tree/marketplace/plugins/agent-plugins/idd-factory) | `plugins/agent-plugins/idd-factory` |

Use the host's install-from-repository/folder feature. If it requires a local
folder, obtain the published branch once in the host's managed plugin storage
(outside the target project) and select these directories. For hosts needing a
checkout, clone `https://github.com/DimonSmart/Intent-Driven-Development.git`
with `--branch marketplace --depth 1`. Retain the complete package rather than
copying individual `SKILL.md` files. They include root `plugin.json`
manifests (Agent Plugins 1.1.0), standard Agent Skills, references and assets.
Use the same published version of both plugins when installing Factory.

The package standard does not define a universal installation command or
guarantee every host can execute every workflow. Hosts must support the relevant
workspace operations and IDD's invocation/exposure policy
(the string keys `idd.invocation` and `idd.exposure` in the skill front matter
`metadata` map).
Factory additionally requires fresh native nested agents and blocking terminal
waits. Existing Codex and Claude marketplace commands remain unchanged.

**Factory setup:** Install `idd-intent` and optional `idd-factory` from the
Marketplace, then start a new Codex or Claude session to load the current
Skills. No registration of custom Planner/Worker types, TOML copying or
project/user agent scope selection is needed. Factory creates ordinary
children, which read their internal Skills from the same installed Factory
package. Native child creation, fresh context, access to installed files,
blocking wait and safe cancellation still need host support. The absence of
`agent_type` in Codex Desktop is not itself a blocker. See
[Factory installation and capabilities](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/factory-native-agent-installation.md).

Questions about IDD itself can be addressed at any time by manually invoking `idd-help`. Use it to ask how the methodology works, why a workflow is chosen, what a skill does, or how a particular IDD rule should be interpreted.

```text
idd-help Why does this change need an intent update?
```

Open the target repository and initialize IDD:

```text
idd-project-init
```

For an existing implementation without current intent documents, initialization can offer the interactive `idd-intent-bootstrap` workflow to analyze the project and propose its initial intent model.

Then describe what you need naturally. The Coding Agent selects the applicable
registered workflow automatically. For example:

```text
Help me clarify a feature that lets users compare two local folders without modifying either side. Do not change files yet.
```

For complex implementation tasks, use `idd-factory-run` after installing the optional Factory plugin above.

## Commands, automatic workflows, and internal agents

IDD distinguishes three kinds of capabilities:

- **User commands** are the five IDD Intent skills intended for direct invocation:
  `idd-help`, `idd-project-init`, `idd-verification-configure`,
  `idd-glossary-build`, and `idd-skip`. The optional Factory plugin adds
  `idd-factory-run` and `idd-factory-configure` (setup, exact edits, review,
  and model refresh).
- **Automatic workflows** are registered skills selected by the Coding Agent from
  a natural-language request (for example: `idd-route`, intent change, import,
  lint, conformance audit, or implementation). `idd-route` is an internal
  read-only classifier, not a separate user command. To inspect a route, ask
  naturally which workflow would apply and explicitly say not to execute it.
- **Internal Factory Skills** are the canonical Planner/Worker protocols in
  the Factory package. Generic native child agents load them independently;
  Root provides the installed Skill paths and bounded assignments, not bodies.
  Intent document creation remains owned by its existing workflows.

Claude Code hides automatic workflows from the slash-command menu but retains
model invocation. Codex retains all registered skills and implicit invocation;
its current skill metadata has no equivalent guaranteed user-menu visibility
control. Hiding a command does not change manual-only invocation restrictions.
Describe the outcome and scope instead of invoking hidden Claude skills
directly. See [IDD Use Cases](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/using-idd.md) for examples.

## Update an Existing Installation

Already have `idd-intent` or `idd-factory` installed? Follow [Updating IDD](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/updating-idd.md) to refresh the marketplace, update or reinstall the plugins, verify the installed versions, and load them in a new session.

Updating the plugin does not automatically migrate project-owned intent documents. Review [Updates and Breaking Changes](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/updates-and-breaking-changes.md) for repository migration instructions.

## Use Cases

Open [IDD Use Cases](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/using-idd.md) when you need to decide what to do next. It covers existing and new projects, product changes, implementation-only work, audits, verification, Factory, installation checks, updates, and deliberate IDD bypass.

## Updates and Breaking Changes

Release-specific migration instructions are maintained on the dedicated [Updates and Breaking Changes](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/updates-and-breaking-changes.md) page.

## Documentation

- [Business Complexity Assessment](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/business-complexity-assessment.md)
- [Real-world IDD Showcase](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/real-world-showcase.md)
- [IDD Use Cases](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/using-idd.md)
- [Engineering Guardrails](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/engineering-guardrails.md)
- [Verify Installation](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/verify-installation.md)
- [Updating IDD](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/updating-idd.md)
- [Updates and Breaking Changes](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/updates-and-breaking-changes.md)
- [Factory Workflow](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/factory-workflow.md)
- [Factory Native Agent Installation & Limitations](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/factory-native-agent-installation.md)
- [Factory Workflow Configuration](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/factory-workflow-configuration.md)
- [Existing Project Guide](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/existing-project.md)
- [New Project Guide](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/new-project.md)
- [Methodology](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/methodology.md)
- [Interactive IDD Overview](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/diagram/README.md)
- [Factory Skills Reference](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/factory-skills.md)
- [Factory Token Efficiency & Benchmarking](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/factory-token-efficiency.md)

### For contributors and maintainers

- [Project Maintenance](https://github.com/DimonSmart/Intent-Driven-Development/blob/v2.0.120/docs/project-maintenance.md)

## License

MIT
