# STEPS

## Step 1: Explore the Legacy App

**Purpose:** Understand what the application does and what value it delivers — before touching a single line of new code.  
**Guidance:** Browse the `/legacy-mod-dotnet-bot` folder and use GitHub Copilot Chat to help you understand the application's purpose, its features, and what the end user can do with it.  
**AI Feature(s):** Copilot Chat  
**Model:** N/A

### Execution

Open the `/legacy-mod-dotnet-bot` folder and explore the project. Focus on what the application **does**, not how it is built:

- What is the core user journey?
- What features does the app offer?
- What data or content does it work with?

Then ask Copilot to give you a high-level summary.

**Prompt Example:**
> Summarize what the application in `/legacy-mod-dotnet-bot` does from a user's perspective. What are its main features and what can a user accomplish with it?

### Review Checks

- You can explain what the app does in 2–3 sentences
- You have identified the key features that must be preserved in the new version
- You understand the scope of the migration

---

## Step 2: Plan the Refactor with the Plan Agent

**Purpose:** Use the `Plan` agent to produce a concrete, reviewable migration plan before writing any code.  
**Guidance:** Describe the goal to the `Plan` agent, let it propose a plan, and iterate until you are happy with the breakdown. A good plan should split the work into safe, independently verifiable steps.  
**AI Feature(s):** Custom Agent: `Plan`  
**Model:** Claude Sonnet 4.6, GPT-5.2, Gemini 3 Flash (Preview)

### Execution

Open GitHub Copilot Chat, switch to the **Plan** agent, and start the conversation.

**Prompt Example:**
> I need to migrate a legacy web application in `/legacy-mod-dotnet-bot` to a modern Blazor WebAssembly application.
>
> Please explore the legacy application, understand what it does, and create a step-by-step migration plan. Include: project scaffolding, migrating the application's data and features, component design, state management, and a final validation step.

Review the plan the agent returns. Push back, refine, and ask follow-up questions until the plan feels solid:

- Is every step small enough to be completed and validated independently?
- Does the plan cover all the features you identified in Step 1?
- Is the order of steps logical — can each step build on the previous one?

#### Choose your UI library

As part of the planning conversation, decide which component library the new Blazor app will use. Both are solid choices:

| Library | Package | Style |
|---|---|---|
| **MudBlazor** | `MudBlazor` | Material Design |
| **Microsoft Fluent UI** | `Microsoft.FluentUI.AspNetCore.Components` | Fluent Design |

Not sure which to pick? Ask the Plan agent:
> Compare MudBlazor and Microsoft.FluentUI.AspNetCore.Components for this project. Which would you recommend and why? Add the chosen library to the migration plan.

### Review Checks

- You have a written plan with clearly numbered steps
- Each step has a defined output or success condition
- You have reviewed and iterated at least once with the Plan agent
- The plan covers: scaffolding, UI library setup, feature migration, and a smoke test
- You have chosen a UI library and the plan reflects that choice

---

## Step 3: Implement the Refactor

**Purpose:** Scaffold the Blazor WASM project and execute the plan produced in Step 2, bringing the app to feature parity with the legacy generator.  
**Guidance:** The **Plan** agent ends with a Handoff — a ready-to-run prompt you can paste directly into Agent mode to kick off the implementation. From there, work through each plan step with Copilot, feeding in the relevant legacy files as context. Validate each step before moving to the next.  
**AI Feature(s):** Agent mode / Custom Agent  
**Model:** GPT-5.3-Codex

### Execution

#### Scaffold the project

Ask Copilot to scaffold the project in `/src` with the UI library you chose in Step 2.

**Prompt Example (MudBlazor):**
> Create a new Blazor WebAssembly project in `/src/ModDotNetBlazor` using the `dotnet` CLI. Then install and configure MudBlazor. Show me every command and every file I need to change.

**Prompt Example (Fluent UI):**
> Create a new Blazor WebAssembly project in `/src/ModDotNetBlazor` using the `dotnet` CLI. Then install and configure Microsoft.FluentUI.AspNetCore.Components. Show me every command and every file I need to change.

#### Use the Plan agent's Handoff

At the end of your planning session the **Plan** agent will produce a **Handoff** — a structured implementation prompt. Copy it, switch to **Agent** mode, and send it. Copilot will start executing the plan step by step.

Work through each planned step one at a time. After each step: review what was built, verify it works, and only then move on.

#### Optional: Create a Custom Agent

If you find yourself repeating the same context in every prompt, consider creating a Custom Agent to carry those instructions automatically:

1. Open the Agent Picker in Copilot Chat and select **Configure Custom Agent**
2. Give it a name like `blazor-refactor`
3. Add instructions such as:

```markdown
You are migrating a legacy web application to Blazor WebAssembly.
Always use [MudBlazor / FluentUI] components.
Keep components small and single-responsibility.
After each change, remind me to build and run the app.
```

### Review Checks

- `/src/ModDotNetBlazor/` exists and the project builds (`dotnet build`)
- Your chosen UI library is installed and its default styles are loading
- All avatar categories (antenna, arms, backgrounds, eyes, eyewear, headgear, legs) render correctly
- Selecting a part updates the preview in real time
- The app builds without warnings and runs cleanly in the browser
- The Blazor app visually matches the key screens of the legacy site

---

## Step 4: Review & Validate

**Purpose:** Do a final side-by-side comparison of the legacy app and your new Blazor version.  
**Guidance:** Use Copilot to review your own code for quality, completeness, and anything you may have missed.  
**AI Feature(s):** Copilot Chat (Ask / Review mode)  
**Model:** N/A

### Execution

Run both apps side by side and compare the user experience. Then ask Copilot to review your implementation.

**Prompt Examples:**
> Compare the features of the legacy application with the new Blazor application. Are there any features or user flows that are missing or incomplete?

> Review the new Blazor application for accessibility improvements compared to the legacy version.

### Review Checks

- Feature parity: every part category from the legacy app works in Blazor
- The app builds and runs without errors
- You are satisfied with the code quality and component structure

---

## Step 5: New Feature — Export to SVG

**Purpose:** Extend the migrated application with a new capability that wasn't possible in the legacy app.  
**Guidance:** The app already exports the composed avatar as a PNG. Now add an **Export to SVG** option alongside it. Use GitHub Copilot to design and implement the feature — treat this as a real feature request landed on your desk.  
**AI Feature(s):** Agent mode / Copilot Chat  
**Model:** Pick the one(s) you feel are right

### Execution

You have a working Blazor app. A new requirement just came in:

> *"Users want to download their avatar as an SVG so they can scale it without quality loss and use it in design tools."*

Start by asking Copilot to help you think through the approach before writing any code.

**Prompt Example:**
> The Blazor avatar app currently exports the composed avatar as a PNG. I want to add an Export to SVG option. What are my options for generating an SVG from a composed Blazor UI? Compare the approaches and recommend one.

Once you have a plan, ask Copilot to implement it:

**Prompt Example:**
> Implement an "Export to SVG" button in the Blazor app, alongside the existing Export to PNG button. Use [the approach we agreed on]. Walk me through every file that needs to change.

### Review Checks

- An **Export to SVG** button is visible in the UI next to the existing PNG export
- Clicking it downloads a valid `.svg` file of the composed avatar
- The SVG scales cleanly at different sizes without quality loss
- The existing PNG export still works correctly
