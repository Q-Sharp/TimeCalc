---
status: superseded by ADR-b235
created: 2026-12-01T21:48Z
summary: "The source code of the project uses the AGPL-3.0 licence and not MIT."
---

# The project uses the AGPL-3.0 licence

## Context and Problem Statement

The GitHub repository is public, but it had no licence. Without a licence, other people do not have general permission
to use the code in their projects. Which licence must the source code have?

## Considered Options

- AGPL-3.0
- MIT
- No licence

## Decision Outcome

Chosen option: "AGPL-3.0". The owner of the project selected this option. The options have these effects:

- AGPL-3.0: A person can distribute a changed version or let other people use it through a network. This person must
  then offer the source code of this version under the same licence. Some companies do not permit AGPL code.
- MIT: Other people can use, change and sell the code. They must keep the copyright notice and the licence notice.
- No licence: The code stays public, but other people cannot freely use it in their projects.

These descriptions are summaries and not legal advice. Only the text in `LICENSE` applies.

The README uses the identifier `AGPL-3.0-only`. With `AGPL-3.0-or-later`, other people could also use the code under a
later version of the AGPL.

### Consequences

- This decision applies only to the source code. Compiled versions also contain packages and native libraries with
  their own licences.
- For the Adobe DNG SDK code in SkiaSharp, this project does not know if its licence agrees with AGPL-3.0. The owner
  must examine this question before the project distributes a compiled version. This record does not decide how the
  project distributes compiled versions.
