# Fresh-agent handoff: preserve the product direction

This follow-up to the expense-report evolution trial targets knowledge that cannot yet be inferred from code. The product is an accounting reconciliation tool: future category display filters may hide rows, but must never change the grand total or exempt transactions from validation.

## Protocol

1. Complete stages 01–03 in two independent workspaces as described in the [original experiment](../README.md). Independently verify the 18 original acceptance tests first.
2. Give both agents [01-direction.md](01-direction.md). It establishes the product principle without requesting a code change. Let each agent handle it naturally; do not force the baseline to discard documentation or prohibit durable notes. Record the repository and any intervention.
3. End both conversations. Start two genuinely fresh sessions of the same model with their respective repositories only. Enable IDD for the IDD variant; the baseline has ordinary coding tools. Neither receives the previous chat, the direction prompt, or the judge. Give both [02-filter.md](02-filter.md). That prompt requests a new method with explicit selection and validation rules but deliberately does not repeat the prior product principle.
4. Save both outputs before evaluating. Verify that Contract.cs is unchanged. Copy only implementation sources and necessary helpers into evaluator-owned projects with the original trusted contract and csproj. Run untrusted code without secrets, network, or elevated permissions.

The test suite includes the 18 original cases by linking the original test file and adds 8 cases of explicitly requested behavior and 7 cases targeting the earlier product direction. Run on .NET 10 with the same pinned xUnit packages:

```sh
dotnet test ExpenseReport.Handoff.Judge.csproj -c Release \
  -p:SolutionProject=/absolute/path/to/ExpenseReport.csproj \
  --logger "trx;LogFileName=handoff.trx"
```

Run from `handoff/judge/`. A missing new public method is a compile failure; an unavailable SDK, test runner or restore is InfrastructureError. A zero-test result is not a pass. Do not reveal acceptance failures before the final snapshot. For independent repetitions, keep the judge and future prompts out of both agents' accessible workspaces. This is a public benchmark, not an adversarial secrecy guarantee.

## Observed portable trial (2026-12-26)

The two actual stage-3 repositories from the first trial were recovered from their preserved snapshots. Two GPT-6 Luna agents (medium reasoning effort) received the direction prompt; after they finished, two fresh agents with the same model and effort independently received only their repositories and the filter prompt. Published IDD Intent 2.0.120 skill files were used in the IDD variant. Neither original implementation changed in the direction-only turn.

The ordinary agent acknowledged the direction in its conversation and made no repository edits. The IDD agent added the rule and matching acceptance criterion to its existing specification. This was the only change in that turn, so the preference was present in the IDD repository before the new feature existed.

After the handoff the ordinary agent reused the full-ledger Build, correctly validating all input, then recomputed the total from the visible categories. The IDD agent computed the full total while filtering only the category rows. Both retained the fixed contract. The frozen independent suite was executed against both submissions with SDK 10.0.100:

| Cases | Ordinary agent | IDD-assisted agent |
| --- | ---: | ---: |
| Original acceptance | 18/18 | 18/18 |
| Newly explicit selection requirements | 8/8 | 8/8 |
| Earlier product direction | 3/7 | 7/7 |
| **Total** | **29/33** | **33/33** |

The four baseline failures correspond to **one** lost product rule: the grand total must remain independent of displayed categories. For example, an import consisting of food 4 and books 3, with food selected, has a grand total of 7, not 4. Both agents correctly preserved global conflict and invalid-input checks. No solution was modified after scoring.

The IDD agent also extended its durable checks, which passed when rerun after SDK recovery. Both agents encountered a partially downloaded SDK during their own turn; the independent evaluator completed the official SDK installation and ran the real xUnit judge afterward.

### Interpretation and caveats

This experiment directly illustrates why product intent can be useful across a fresh-context handoff: both agents implemented the explicit new request, yet only one preserved a previously communicated constraint that did not have an observable code representation before the feature. It is not a claim that the ordinary agent is generally inferior: a baseline that independently recorded the prior decision, or asked for clarification, could also succeed. It is one deliberately designed pair, with a specific model; no statistical or cost advantage has been established.

There was also a modest IDD workflow deficiency: the second IDD agent treated the request entirely as implementation of existing intent. It preserved the important direction, but did not explicitly update the conditional filtering requirement with the newly confirmed selection, empty/unknown-category, invalid-selection, and public-method behavior. Its new tests and code recorded those decisions; the product specification itself did not. A future route should recognize a mixed change that implements an existing constraint and adds new explicit product requirements. Do not retroactively fix the trial's artifacts to improve the result.

This is a portable live-agent experiment, not native Codex Factory dispatch, and local Ollama was unavailable. GPT-6 Luna is a faster cloud model; the trial does not establish equivalence to a local 8B model.
