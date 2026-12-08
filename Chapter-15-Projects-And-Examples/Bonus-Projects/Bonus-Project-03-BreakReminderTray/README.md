# Bonus Project 03: Break Reminder Tray

**Pillar: Body Care**

Sits by the clock and pops up a reminder to stand up, look away and drink
something.

## What it teaches

`NotifyIcon` and the system tray, balloon tips, and `DateTime` arithmetic.

## Run it

**In Visual Studio:** double-click `BreakReminderTray.csproj`. Visual Studio opens with the
project loaded - press **F5** to run it.

If double-clicking opens a text editor instead, open Visual Studio first, then
**File > Open > Project/Solution**, and pick `BreakReminderTray.csproj` that way.

**From a terminal:** in this folder, run

```
dotnet run
```

## Stop it

Minimising this one **hides it to the system tray** rather than closing it. To
quit, right-click its icon down by the clock and choose **Exit**, or click the red
**Stop** square in Visual Studio.

## What is in this folder

| File | What it is |
| --- | --- |
| `Program.cs` | The complete program, exactly as printed in the book. |
| `BreakReminderTray.csproj` | The project file. This is what you open. |

That is everything. There is no `Form1.cs`, no Designer file and no generated
code - the whole program, window and all, is built in `Program.cs`.

## It stands on its own

This project does not depend on any other project in this repository. It has no
NuGet packages and no project references, and every `using` at the top of
`Program.cs` is part of .NET itself. Copy this one folder anywhere and it still
builds.

## About `<Nullable>`

`BreakReminderTray.csproj` sets `<Nullable>disable</Nullable>` on purpose. The stock
`dotnet new winforms` template sets it to `enable`, which produces two CS8622
warnings on this project's event handlers - on code that is completely correct.
The book asks you to make the same change, because yellow warnings on working
code are discouraging when you are learning.

---

A full line-by-line explanation of how this program works is in **Chapter 15,
Bonus Project 03** of the book. Trouble getting it to run? See the
[main README](../README.md).
