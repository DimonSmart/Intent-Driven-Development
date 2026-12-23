---
name: idd-code-update-intent
description: Update `.idd/intent/` product intent from confirmed implementation behavior.
metadata:
  idd.invocation: "auto"
  idd.exposure: "workflow"
---

# idd-code-update-intent

Use this skill to update a current specification from verified implementation
behavior when the user explicitly confirms that the implementation represents
current product intent.

Implementation evidence is not product intent by itself.

Use `idd-code-update-intent` when implementation behavior already exists
and the user explicitly confirms that this implementation is current product
intent.

Use `idd-intent-change` when the user describes desired future behavior before
implementation.

## Rules

- Do not treat incidental implementation details as requirements.
- Do not copy code structure, private helper names, test method names, source
  file names, internal naming, constructor signatures, current dependency
  injection graph, temporary fallbacks, migration state, command lines, or
  framework defaults into product intent unless they define a public or durable
  architecture contract.
- Do not copy a package version unless that version is itself a compatibility
  contract.
- Before transferring behavior from implementation, express it without internal
  type names. If that is impossible, determine whether the type is a public,
  product-significant architecture, compatibility, security, or operability
  contract before updating intent.
- Do not promote an implementation-only durable convention into product intent.
  If the confirmed behavior instead expresses a project Engineering Guardrail,
  report that boundary and offer `idd-engineering-change`. Only explicit user
  confirmation that it should become durable project policy authorizes handoff;
  this skill never creates, modifies, removes, or migrates Engineering Rules.
- Do not update a specification from implementation merely because the
  implementation exists.
- Require explicit user confirmation before making semantic changes.
- Preserve the distinction between observable behavior, domain contracts,
  architecture, verification rules, and local implementation mechanics.
- When updating Verification, describe important user scenarios, critical
  invariants, meaningful boundary cases, and justified manual checks. Do not
  turn it into a list of test methods, internal classes, private implementation
  shape, or one automated test per specification sentence.
- If implementation and specification differ but intent is unclear, report the
  difference and ask for confirmation instead of editing the specification.
- Update existing current specifications before creating new documents.
- Change only the smallest set of current documents needed to represent
  confirmed intent.
- Preserve stable document numbers and references.
- When a confirmed architectural decision changes within an existing ADR's
  responsibility, edit that ADR in place and preserve its ID. Code divergence
  alone does not establish a new accepted decision: clarify whether to correct
  implementation or deliberately change the architecture. Create a new ADR
  only for a genuinely independent area.
- Do not archive old specs when implementation changes confirmed product
  intent.
- Update current owning specs directly.
- If confirmed implementation replaces a whole product area, delete the old
  spec and create a new owning spec.
- Git history preserves previous versions.
- If confirmed implementation behavior contradicts multiple current
  specifications, update all affected specifications consistently or report the
  conflict.
- Update `INDEX.md` only when documents are added, deleted, renamed, or their
  role changes.

## Workflow

1. Read `.idd/intent/README.md`, `.idd/intent/INDEX.md`, and relevant current numbered
   documents directly under `.idd/intent/`.
2. Inspect the implementation and verification evidence.
3. Identify observable behavior and product-significant architecture or
   compatibility constraints that may represent current product intent.
4. Separate implementation-only durable engineering conventions from product
   intent candidates, then express candidate product behavior without internal
   type names and exclude incidental implementation details and temporary state.
5. Summarize the proposed semantic specification changes for user confirmation.
6. After confirmation, update the smallest set of current specification files.
7. Update `INDEX.md` only when document structure or document roles changed.
8. Run relevant verification.
