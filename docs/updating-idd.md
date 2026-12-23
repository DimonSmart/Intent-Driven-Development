# Updating IDD

`.idd/verification.yaml` is project-owned and is not automatically rewritten by a plugin update. Review or reconfigure it explicitly with `idd-verification-configure`.

Intent-Driven Development is actively developed. New releases may add workflows, improve agent instructions, fix problems, or clarify the methodology.

Update IDD periodically, especially when the documentation describes commands or behavior that are not available in the installed version.

This page updates the installed plugin code. It does not automatically migrate project-owned intent documents. After updating, review [Updates and Breaking Changes](updates-and-breaking-changes.md) for any repository changes that must be applied separately.

## Claude Code

Refresh the marketplace and update `idd-intent`:

```bash
claude plugin marketplace update intent-driven-development
claude plugin update idd-intent@intent-driven-development
```

When Factory is installed, update it as well:

```bash
claude plugin update idd-factory@intent-driven-development
```

## Codex

Refresh the marketplace snapshot and reinstall `idd-intent` from it:

```bash
codex plugin marketplace upgrade intent-driven-development
codex plugin add idd-intent@intent-driven-development
```

When Factory is installed, reinstall it as well:

```bash
codex plugin add idd-factory@intent-driven-development
```

### One-command Codex installation

To build and install both IDD plugins from the **current local development checkout** (including uncommitted changes):

```powershell
pwsh ./scripts/Install-Idd-Codex-From-Local.ps1
```

To replace the local installation with both plugins from the **published GitHub marketplace branch**:

```powershell
pwsh ./scripts/Install-Idd-Codex-From-GitHub.ps1
```

The local installer uses the separate `idd-local-test` marketplace; the published installer re-registers `intent-driven-development` from `DimonSmart/Intent-Driven-Development` at `marketplace`. The scripts switch the installed plugins without modifying project-owned `.idd/` files. Start a new Codex session after either installation.

After updating Factory, start a **new Codex/Claude session** so the host
loads the newly packaged internal Planner/Worker Skills. No custom role
registration, replacement or scope choice is required. Existing project/user
custom-agent files from old versions are left untouched and are not used by
Factory. Check [Factory installation](factory-native-agent-installation.md)
for the host capabilities required for ordinary generic child execution.

## Portable Agent Plugins

Use your host's update or reinstall operation with the same package directories
on the published `marketplace` branch (see [Quick Start](../README.md#quick-start)).
Refresh both plugins together if Factory is installed. Preserve the full package,
verify the manifest version in your host's installed registry and open a fresh
session. Do not reinitialize or rewrite project-owned IDD documents.

## After Updating

1. Review [Updates and Breaking Changes](updates-and-breaking-changes.md) and apply any relevant project migrations.
2. Check the installed versions using [Verify Installation](verify-installation.md).
3. Start a new session in your agent host so the updated skills and instructions are loaded cleanly.

Repositories that already use IDD do not need to run `idd-project-init` again. Project-owned intent remains in the repository, while the installed plugin provides the updated workflows.

## IDD Intent router visibility after an update

`idd-route` is now an automatically selected internal workflow rather than
a user command. After updating or reinstalling **idd-intent**, start a new
Claude Code or Codex session. Old installed snapshots and caches can continue
to expose the former command until refreshed; marketplace regeneration alone
does not remove host-local cached files. If it still appears, inspect the
installed version and remove stale local copies using supported host plugin
management. Claude Code excludes the new workflow from its slash-command menu.
Codex may still list it because no documented portable hide-but-auto-invoke
setting is available. To inspect a route, ask in natural language for a
classification without execution. The five manual-only Intent commands are
unchanged.

## Clarify and Brainstorm semantics after an update

After updating `idd-intent`, check that `idd-intent-clarify` and the new `idd-intent-brainstorm` are both installed in a newly started session. Previous instructions that called Brainstorm for narrowing an unclear requirement should now use Clarify; explicit exploration still uses Brainstorm. No permanent alias exists and no `.idd/intent/` migration is needed. See [Updates and Breaking Changes](updates-and-breaking-changes.md).

## Obsolete Factory commands after an update

Starting with the unified model-management interface, use
`idd-factory-configure` for both configuration and model refresh. The former
`idd-factory-update-effort-models` skill was removed from newly generated
Codex and Claude Code plugin packages; it is not an alias.

Already installed plugin snapshots, caches or open sessions can still display
the old command. Update or reinstall the **idd-factory** plugin using the steps
above, inspect the installed skills if it remains, remove stale local copies
according to your host's supported plugin management workflow, and start a
**new session**. Regenerating the marketplace alone does not delete host-local
plugin caches or change a running session. A separate `idd-intent` installation
may explain or route Factory requests, but requires the `idd-factory` plugin
for applying model policy.
