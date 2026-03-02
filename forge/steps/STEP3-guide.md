# Step 3: Implement the Refactor

## Objective
Scaffold the Blazor WASM project and execute the plan produced in Step 2, bringing the app to feature parity with the legacy generator.

## Copilot Strategy
Use **Agent mode** to execute the migration plan step-by-step. Start by scaffolding the project and then work through each plan item.

## Scaffolding (MudBlazor Example)
> Create a new Blazor WebAssembly project in `/src/ModDotNetBlazor` using the `dotnet` CLI. Then install and configure MudBlazor. Show me every command and every file I need to change.

## Scaffolding (Fluent UI Example)
> Create a new Blazor WebAssembly project in `/src/ModDotNetBlazor` using the `dotnet` CLI. Then install and configure Microsoft.FluentUI.AspNetCore.Components. Show me every command and every file I need to change.

## The Handoff
Once the project is scaffolded, use the following structured prompt in **Agent mode**:
> I have a migration plan for a legacy web app in `/legacy-mod-dotnet-bot` to a modern Blazor WebAssembly project in `/src/ModDotNetBlazor`. 
>
> Please execute the plan:
> 1. Setup Models and Data loading (Converting YAML to JSON).
> 2. Create the BotStateService for selection management.
> 3. Implement the BotRenderer for SVG layering.
> 4. Build the Category and Part selection UI components.
> 5. Integrate and validate feature parity.

## Verification
- Project scaffolds and runs with the chosen UI library.
- Bot parts from legacy YAML are successfully loaded as C# models.
- The interactive generator allows swapping all legacy parts.
- The UI matches the intended design of the chosen library.
