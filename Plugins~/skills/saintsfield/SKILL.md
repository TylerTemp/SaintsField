---
name: saintsfield
description: Use SaintsField to configure Unity Inspectors and correct Inspector errors. Use AutoValidator with Unity CLI to check scenes and assets for missing or incorrect references.
---

# SaintsField

## Find the installed documentation

Start at the Unity project root. Find the active SaintsField package.

| Installation | Package location |
| --- | --- |
| Embedded package | Check `Packages/today.comes.saintsfield/` first. |
| Cached package | Use `Packages/packages-lock.json` to select the correct directory under `Library/PackageCache/today.comes.saintsfield@*/`. |
| Local package | Follow the `file:` path in `Packages/manifest.json`. |
| Asset Store | Find `Editor/AIAgentSkills/AIAgentSkillsInstaller.cs` under `Assets/`. Use the directory that contains `Editor/`. |

Open `Docs~/README.md` in the package root. If the file is missing, ask the user to import it from SaintsField.

## Find the applicable instructions

Search the README headings for the attribute or task. Check the parent heading.
For example, both `General Attributes` and `Material Editor` contain `ShowIf`.

Read the section and its subsections. Stop at the next heading of the same or a higher level.

| Task | README headings |
| --- | --- |
| Show or hide fields or groups | `ShowIf` / `HideIf`, `FieldShowIf` / `FieldHideIf`, `LayoutShowIf` / `LayoutHideIf` |
| Select a value | `Dropdown`, `ValueButtons` |
| Assign references automatically | `General Attributes` → `Auto Getter`, `GetByXPath` |
| Check input | `Validate & Restrict`, `Required`, `ValidateInput` |
| Check scenes and assets with Unity CLI | `Misc` → `Auto Validator` → **Unity Cli** |
| Organize the Inspector | `Layout System`, `Button`, `Component Header` |
| Draw or edit in the Scene view | `Handles` |
| Find the cause of missing Inspector features | `SaintsEditor` → `Overview` and `Setup` |
| Serialize custom data | `Extended Serialization` |
| Easy trigger + Debugging | `ShowInInspector`, `Button` |
| Auto Assign for human working flow friendly | `Saints XPath-like Syntax` |

## Apply the instructions

1. Check the warnings and prerequisites. If the attribute requires `SaintsEditor`, check the project settings and the custom editor for the target type.
2. Use a documented attribute if it gives the requested result. Follow the project's serialization and callback conventions.
3. For XPath expressions, read `Saints XPath-like Syntax`. Check the starting point in the applicable subsection, `Auto Getter` or `Callback`.
4. Verify namespaces and overloads in the installed C# source.

## Verify changes with AutoValidator

Run AutoValidator after you change serialized references, auto getters, or validation attributes.
AutoValidator detects missing `Required` values and incorrect auto getter references that the compiler can miss.

If Unity Pipeline (`com.unity.pipeline`) is available, use Unity CLI.
Select the smallest set of targets that includes all affected objects.

| Target | Unity CLI command |
| --- | --- |
| One asset or an object in a loaded scene | `unity command saintsfield validate_by_global_id <global_id>` |
| All loaded scenes | `unity command saintsfield validate_opened_scenes` |
| Targets in a saved configuration | `unity command saintsfield validate_by_config <path_to_auto_validator.asset>` |

For build scenes, Addressables, or the Editor window, see `Auto Validator` in the README.

1. Check each `validate` entry, including entries in nested `subResults`. The command can succeed when validation fails.
2. Report the target and the message for each validation failure or execution error.
3. After corrections, run the same command again.
