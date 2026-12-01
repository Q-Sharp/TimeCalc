# Architecture decision records

This directory holds records of important technical decisions. Not each decision has a record. Each record contains
one decision. It gives the problem, the options and the reason
for the decision.

The `status` field shows if a record is binding:

- `accepted`: The decision is binding.
- `proposed`: The user did not approve the record. The record is not binding.
- `rejected`, `deprecated` or `superseded by ADR-<id>`: The decision is not binding.

There is no index file. Run these commands from the root of the repository.

List the summary of each record:

```bash
grep -rH --include='ADR-*.md' '^summary:' docs/adr
```

List the status of each record:

```bash
grep -rH --include='ADR-*.md' '^status:' docs/adr
```

To write or change a record, use the `adr` skill in `.claude/skills/adr/`.
