# Bonus Project 08: My ADHD Dashboard

**Pillar: All of them**

Three of these tools in one window, sharing one save file, with a Today page that
reads from the other two so you never type anything twice.

## Before you run it

This program writes `adhd-dashboard.csv` next to itself, holding three different
kinds of record in one file.

## What it teaches

**Capstone.** Four classes, a `TabControl`, and one save file holding three record types.

## Run it

**In Visual Studio:** double-click `AdhdDashboard.csproj`. Visual Studio opens with the
project loaded - press **F5** to run it.

If double-clicking opens a text editor instead, open Visual Studio first, then
**File > Open > Project/Solution**, and pick `AdhdDashboard.csproj` that way.

**From a terminal:** in this folder, run

```
dotnet run
```

## Stop it

Close its window, or click the red **Stop** square in Visual Studio.

## What is in this folder

| File | What it is |
| --- | --- |
| `Program.cs` | The complete program, exactly as printed in the book. |
| `AdhdDashboard.csproj` | The project file. This is what you open. |

That is everything. There is no `Form1.cs`, no Designer file and no generated
code - the whole program, window and all, is built in `Program.cs`.

## It stands on its own

This project does not depend on any other project in this repository. It has no
NuGet packages and no project references, and every `using` at the top of
`Program.cs` is part of .NET itself. Copy this one folder anywhere and it still
builds.

It defines `TaskItem` and `MoodEntry`, and so do one or two of the other projects. Those are
**separate, self-contained copies** - this project does not use theirs and
theirs do not use this one.

## About `<Nullable>`

`AdhdDashboard.csproj` sets `<Nullable>disable</Nullable>` on purpose. The stock
`dotnet new winforms` template sets it to `enable`, which produces two CS8622
warnings on this project's event handlers - on code that is completely correct.
The book asks you to make the same change, because yellow warnings on working
code are discouraging when you are learning.

---

A full line-by-line explanation of how this program works is in **Chapter 15,
Bonus Project 08** of the book. Trouble getting it to run? See the
[main README](../README.md).
