---
name: adr
description:
  Use when you must write, change, find or reverse a record of a technical decision in docs/adr/. Also use when a change
  rejects a serious alternative and the project needs a record of the reason.
---

# Architecture decision records

`docs/adr/` holds one record for each technical decision. Each record uses the [MADR](https://adr.github.io/madr/)
format with the frontmatter that this skill defines. A record keeps the reason for a decision, so that people do not
have to argue the decision again.

Write each record in English.

## Select the correct location

- **The reason applies to one change.** Put it in the commit message or the pull request.
- **The reason applies to the project after the branch merges.** Write a record if the conditions below are true.
- **Never put the reason in a code comment.**

## Decide if you need a record

Write a record only if all these conditions are true:

- The project seriously considered at least one alternative and rejected it.
- Without a record, somebody could reopen the decision.
- The code already implements the decision. Before that, the decision is a plan and stays in the plan.

Do not write a record in these cases:

- The documentation of a library already gives the answer. Read that documentation before you propose a record.
- The project rejected no alternative.
- The text only explains how the code or a tool operates.
- The decision is still open.

**Write one record for each decision.** If the title needs the word "and" to state the decision, write two records.
Connect them with `relates-to`.

## Write a record

1. Write the title as a statement of the decision. Do not write a topic or a question.
2. Change the title to a slug in kebab-case.
3. Run the command below with your slug to calculate the id.
4. If another record has the same id, increase the last number in the command by one. Run the command again.
5. Copy `template.md` from this skill directory to `docs/adr/ADR-<id>-<slug>.md`.
6. Replace each placeholder. Delete each optional part that you do not need.
7. Set `status` to `proposed`.

```bash
printf '%s' "your-slug" | md5sum | cut -c1-4
```

The id never changes. If the title changes, rename the file with `git mv` and keep `ADR-<id>` at the start.

In `## Considered Options`, include each serious alternative. If there was only one new option, include the default that
the project rejected. An example of a default is "make no change".

Keep `### Consequences` only if the decision has a consequence that is not obvious.

### Frontmatter

| Field        | Required | Value                                                                            |
| ------------ | -------- | -------------------------------------------------------------------------------- |
| `status`     | yes      | `proposed`, `accepted`, `rejected`, `deprecated` or `superseded by ADR-<id>`     |
| `created`    | yes      | The time in UTC when you wrote the record: `YYYY-MM-DDThh:mmZ`. Never change it. |
| `summary`    | yes      | The decision and its subject in one line. Use at most 110 characters.            |
| `edited`     | no       | A list of `date` and `summary`, with the oldest entry first                      |
| `relates-to` | no       | A list of related records in the form `ADR-<id>`                                 |

A reader sees `summary` without the title. Thus, `summary` must name its own subject. Put the argument in the body.

Put quotation marks around each `summary`, because a colon can break the YAML.

Add an `edited` entry for each deliberate change after the record reaches `master`. Do not add an entry before that.
If one day has more than one entry, add the time in UTC to each entry of that day.

## Check a record

Do these steps before you give the record to the user:

1. Apply the `asd-ste100` skill in Strict mode to `summary` and the body. If you change an existing record, include the
   full record. Do not rewrite code, identifiers, quotations or `edited` summaries.
2. Run the linter of that skill, `scripts/ste-lint.py`, on the record. The linter does not replace step 1.
3. Give only the text of the record and the questions below to an agent that has no context.
4. Correct each failure that the agent finds.

Ask the agent these questions:

- Are `status`, `created` and `summary` present and valid?
- Does `summary` state the decision and its subject without the title?
- Does the title state the decision?
- Does the record contain exactly one decision?
- Did the project reject at least one serious alternative?
- Does the body give the reason for the decision?
- Can the agent read each sentence in only one way?

The agent does not decide if the decision is correct. The user makes that judgment. Compare the record with the code
yourself, because the agent does not have the code.

## Get acceptance

**Never set a record to `accepted` without approval from the user.** The author of a record can state a wrong reason
with confidence.

1. Tell the user which decision the record contains.
2. Ask the user to read the record.
3. Set `status` to `accepted` only after the user approves the record.

A record with the status `proposed` is not binding. It does not stop other work.

If the user rejects the record, set `status` to `rejected`. The question is then open, unless the user selects an
alternative.

## Connect a record to CLAUDE.md

Keep the argument only in the record. Do not copy it to `CLAUDE.md`.

If an accepted decision gives an instruction for future changes, add that instruction to `CLAUDE.md`. Write it on one
line and end the line with `(→ ADR-<id>)`. A person must be able to obey the instruction without the record.

If the decision gives no such instruction, do not add it to `CLAUDE.md`.

## Supersede a record

Do not rewrite a record to reverse its decision. The old record shows why the project changed its direction.

1. Write a new record for the new decision.
2. Get acceptance for the new record.
3. Set `status` of the old record to `superseded by ADR-<id>`, with the id of the new record.
4. Add an `edited` entry to the old record.
5. Delete the instruction of the old record from `CLAUDE.md`.

Only the old record contains the link. Do not add a link from the new record to the old record.

## Commit a record

Commit only when the user tells you to commit. Put a record and its change to `CLAUDE.md` in one commit. Do not put code
in that commit.

Do not add an index file. `docs/adr/README.md` gives the commands that list the records.
