# Step 2: Plan the Refactor with the Plan Agent

## Objective
Use the **Plan Agent** to produce a concrete, reviewable migration plan before writing any code.

## Copilot Strategy
Switch to the **Plan** agent in GitHub Copilot Chat to design the target architecture and migration steps.

## The Prompt
> I need to migrate a legacy web application in `/legacy-mod-dotnet-bot` to a modern Blazor WebAssembly application.
>
> Please explore the legacy application, understand what it does, and create a step-by-step migration plan. Include: project scaffolding, migrating the application's data and features, component design, state management, and a final validation step.

## Choose your UI library
During the conversation, decide between:
- **MudBlazor** (Material Design)
- **Microsoft Fluent UI** (Fluent Design)

## Verification
- You have a written plan with clearly numbered steps.
- Each step has a defined output or success condition.
- You have chosen a UI library and the plan reflects that choice.
- The plan covers: scaffolding, UI library setup, feature migration, and a smoke test.
