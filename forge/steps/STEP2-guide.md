# Step 2: Initialize "HelloForge"

In this step, you will initialize the project using your newly created Developer Agent.

## Objective
Create a new .NET 10 Console application named `HelloForge` inside the `/src` directory.

## Copilot Strategy
Use the **persona** agent (your custom agent) in the Agent Picker to execute this task. Make sure to select the **GPT-5-mini** model for this operation.

## Execution
Ask your agent to create the project using the .NET CLI.

**The Prompt:**
> Create a new .NET 10 Console App in /src which returns Hello World. Call the app HelloForge. Use dotnet cli commands.

## Review Checks
- Check that the directory `/workspaces/ai-forge-codespace/src/HelloForge/` has been created.
- Verify the existence of `HelloForge.csproj` and `Program.cs`.
- Ensure the application is functional and prints "Hello World".
