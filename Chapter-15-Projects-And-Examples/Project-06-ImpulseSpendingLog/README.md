# Project 06: Impulse Spending Log

**Pillar: Impulsivity**

Logs impulse purchases along with what set them off, so the pattern becomes
something you can look at.

## Before you run it

This program writes `impulse-spending-log.csv` next to itself. It shows the full
path in its own window.

## What it teaches

Saving and loading CSV; `try`/`catch`; `decimal.TryParse`; surviving a damaged file.

## Run it

**In Visual Studio:** double-click `ImpulseSpendingLog.csproj`. Visual Studio opens with the
project loaded - press **F5** to run it.

If double-clicking opens a text editor instead, open Visual Studio first, then
**File > Open > Project/Solution**, and pick `ImpulseSpendingLog.csproj` that way.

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
| `ImpulseSpendingLog.csproj` | The project file. This is what you open. |

That is everything. There is no `Form1.cs`, no Designer file and no generated
code - the whole program, window and all, is built in `Program.cs`.

## It stands on its own

This project does not depend on any other project in this repository. It has no
NuGet packages and no project references, and every `using` at the top of
`Program.cs` is part of .NET itself. Copy this one folder anywhere and it still
builds.

## About `<Nullable>`

`ImpulseSpendingLog.csproj` sets `<Nullable>disable</Nullable>` on purpose. The stock
`dotnet new winforms` template sets it to `enable`, which produces two CS8622
warnings on this project's event handlers - on code that is completely correct.
The book asks you to make the same change, because yellow warnings on working
code are discouraging when you are learning.

---

A full line-by-line explanation of how this program works is in **Chapter 15,
Project 06** of the book. Trouble getting it to run? See the
[main README](../README.md).
