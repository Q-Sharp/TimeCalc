---
status: accepted
created: 2026-12-02T17:40Z
summary: "The source code of TimeCalc uses the MIT licence and no longer the AGPL-3.0 licence."
---

# The project uses the MIT licence

## Context and Problem Statement

ADR-8933 selected the AGPL-3.0 licence. Before the first merge into `master`, the owner of the project changed this
decision. Which licence does the project use for its source code?

## Considered Options

- MIT
- Apache-2.0
- GPL-3.0-or-later
- AGPL-3.0-or-later
- Keep AGPL-3.0-only

## Decision Outcome

Chosen option: "MIT", because the owner of the project selected it. The options have these effects:

- MIT: Other people can use, change and sell the code. They can also put it into closed software. They must keep the
  copyright notice and the licence notice.
- Apache-2.0: The same permissions and duties as MIT. Apache-2.0 also gives an explicit patent licence, and it
  requires a note in each changed file.
- GPL-3.0-or-later: A person who distributes a changed version must offer its source code under the same licence. This
  rule does not apply to use through a network.
- AGPL-3.0-only and AGPL-3.0-or-later: The same rule as GPL-3.0. This rule also applies to use through a network.

These descriptions are summaries and not legal advice. Only the text in `LICENSE` applies.

### Consequences

- Good, because all packages in a published app use permissive licences, also the indirect packages. The project does
  not have to compare them with a copyleft licence.
- Bad, because other people can use the code in closed software and do not have to publish their changes.
- The licences of the packages require that a published app includes their notices. `THIRD-PARTY-NOTICES.md` lists
  them.
