---
status: proposed
created: 2026-12-02T11:55Z
summary: "The trimmed publish of TimeCalc ignores the trim warning IL2104, so that the Ursa theme can stay in the app."
relates-to: ["ADR-fe36"]
---

# The trimmed publish ignores IL2104

## Context and Problem Statement

The publish removes unused code from the app (`PublishTrimmed`). The build treats each warning as an error. The theme
`Ursa.Themes.Semi` uses reflection bindings in the templates of `NumericUpDown` and `RangeSlider`. The trimmer cannot
see the properties that these bindings use. Thus, it reports IL2104 for this assembly, and the publish fails. TimeCalc
does not use these two controls. How must the publish handle this warning?

## Considered Options

- Keep the trimming and ignore IL2104
- Publish without trimming
- Publish without trimming of `Ursa.Themes.Semi` only (`TrimMode` `copy` for this assembly)

## Decision Outcome

Chosen option: "Keep the trimming and ignore IL2104", because the size of the Linux app is then 39 MB and not 70 MB.
The detailed warnings name only templates of controls that TimeCalc does not use.

- Without trimming, the size of the Linux app is 70 MB.
- With `TrimMode` `copy` for `Ursa.Themes.Semi`, the trimmer still analyzed the assembly and reported IL2104.

### Consequences

- Good, because the trim analyzer still checks the code of TimeCalc. It reports each fault with its location in the
  source code, for example IL2026.
- Bad, because the publish also ignores IL2104 for a package that the project adds later. Before you add an Ursa
  control or a package, publish one time with `-p:TrimmerSingleWarn=false` and read the detailed warnings.
- Bad, because a reflection binding in a template that the app uses can fail at run time, and the publish gives no
  warning. The CI starts the trimmed Linux app for 5 seconds, but it does not open each control.
