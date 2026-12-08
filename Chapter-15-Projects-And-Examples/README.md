# Keep Thinking Outside the Box: C# Practice Projects

Companion source code for **Chapter 15: Projects and Practice** of
*Keep Thinking Outside the Box: A Beginner's Guide To C# For ADHD Brains*.

Seven complete Windows Forms applications. Every one is a small tool you can
keep and actually use, and every one builds with **0 warnings and 0 errors**.

**Looking for the code from Chapters 2 to 13?** It is in the [`Chapter-Examples`](Chapter-Examples/) folder: every code listing from those chapters, ready to run.

---

## What you need

- **Visual Studio Community** (free) with the **.NET desktop development**
  workload ticked during installation, or
- the **.NET SDK** and any editor, if you prefer the command line.

These are Windows Forms applications, so they run on **Windows**.

---

## Step 1: Get the code

**New to GitHub? You do not need an account and you do not need Git.**

1. Click the green **Code** button near the top of this page.
2. Choose **Download ZIP**.
3. Unzip it somewhere you will find again. Your Desktop is fine.

Windows sometimes marks downloaded ZIP files as untrusted, which makes Visual
Studio behave strangely. If anything looks odd, **right-click the ZIP before you
extract it**, choose **Properties**, tick **Unblock**, press OK, and extract again.

---

## Step 2: Open one project

**Each project is completely independent.** You do not open all seven at once -
you open the single one you are interested in.

Go into that project's folder and **double-click the `.csproj` file**. Visual
Studio opens with just that project loaded.

If double-clicking opens Notepad, open Visual Studio first, then
**File > Open > Project/Solution**, and pick the `.csproj` that way.

---

## Step 3: Run it

Press **F5**, or click the green **Start** button. The program builds and its
window appears.

From a terminal instead, go into the project folder and run:

```
dotnet run
```

---

## Step 4: Stop it

Close the program's window, or click the red **Stop** square in Visual Studio.
From a terminal, press **Ctrl+C**.

---

## What is in each project folder

```
Project-01-DailyIntention/
    README.md              <- what it does, how to run it
    Program.cs             <- the complete program, as printed in the book
    DailyIntention.csproj  <- double-click this
```

That is the whole project. There is no `Form1.cs`, no Designer file and no
generated code: every one of these programs builds its window in code, which is
why the book can print the entire thing and why you can read it top to bottom.

---

## The seven projects

Click any project name to open its folder, where its own README explains what it
does and how to run it.

| # | Project | Pillar | What it is |
| --- | --- | --- | --- |
| 01 | [Focus Timer](Project-01-FocusTimer/) | Executive Function | A focus timer with a countdown and a progress bar, and a break phase after every session. |
| 02 | [Brain Dump Box](Project-02-BrainDump/) | Working Memory | Somewhere to park every thought that interrupts you, so you can get it out of your head and carry on with what you were doing. |
| 03 | [Body Double Checklist](Project-03-BodyDoubleChecklist/) | Executive Function | Break one task into small steps and watch a progress bar fill as you tick them off. |
| 04 | [Priority Task Cards](Project-04-PriorityTaskCards/) | Executive Function | A task list where every task knows its own priority, and one click sorts the important things to the top. |
| 05 | [Weekly Planner Grid](Project-05-WeeklyPlannerGrid/) | Executive Function | Block out your week and see, before you agree to anything else, which day is quietly becoming a disaster. |
| 06 | [Impulse Spending Log](Project-06-ImpulseSpendingLog/) | Impulsivity | Logs impulse purchases along with what set them off, so the pattern becomes something you can look at. |
| 07 | [Downloads Declutterer](Project-07-DownloadsDeclutterer/) | Overwhelm | Finds everything in a folder you have not touched in a month and moves it out of the way in one click. |

Project **04** is the hinge: it introduces your first class, and everything after
it uses classes. The projects are a curriculum - later ones assume ideas from
earlier ones - but each one **runs on its own**.

---

## Every project stands alone

No project here depends on any other. None of them uses a NuGet package, none has
a project reference, and every `using` at the top of every `Program.cs` is part of
.NET itself. **Copy any single folder anywhere on your machine and it still
builds.** Verified by building all seven in isolation, each one alone in an
empty folder.

---

## Projects that write files

Project **06** saves a `.csv` file **next to the program**, and shows the full path
in its own window. When you run from Visual Studio, that means a folder like
`bin\Debug
et9.0` inside the project - which surprises everybody the first time.
Copy the path out of the program's window and paste it into File Explorer. It is an
ordinary CSV file; open it in Excel or Notepad.

**Project 07 moves files on your computer.** It never deletes anything: old files
move into an `_Archive` folder beside them, and it asks first. Even so, point it
at a test folder you made yourself the first time you run it.

---

## If something goes wrong

| What you see | What it usually means |
| --- | --- |
| Visual Studio says the project is incompatible, or will not load it | You do not have the **.NET desktop development** workload. Open **Visual Studio Installer**, click **Modify**, tick it, and let it install. |
| `The type or namespace name 'Form' could not be found` | The Windows desktop SDK is missing, or you are on macOS or Linux. These are Windows programs. |
| Double-clicking the `.csproj` opens a text editor | Open Visual Studio first, then **File > Open > Project/Solution**. |
| Windows warns that the files came from another computer | Right-click the downloaded ZIP, **Properties**, tick **Unblock**, then extract it again. |
| The program runs but you cannot find the `.csv` it saved | The program prints the full path in its own window. Copy it into File Explorer. |
| A window opened and you cannot get rid of it | Close it with the **X**, or use the red **Stop** square in Visual Studio. |
| Two yellow `CS8622` warnings | You are building your own copy with `<Nullable>enable</Nullable>`. See below. |

Each project's chapter in the book has its own troubleshooting table covering the
errors that project specifically produces.

---

## Building all of them at once

`!-BUILD-ALL.bat` builds every project in turn and reports how many passed. You do
not need it to use any single project - it is there so you can confirm the whole
set compiles on your machine.

---

## A note on `<Nullable>`

Every `.csproj` here sets `<Nullable>disable</Nullable>` on purpose. The stock
`dotnet new winforms` template sets it to `enable`, which produces two CS8622
warnings on these projects' event handlers - on code that is completely correct.
The book tells the reader to make the same change, because yellow warnings on
working code are discouraging when you are learning.

---

## Change everything

These are a starting point, not a finished product. The colours are the ones the
author liked and the window sizes are guesses. Change the timer from 25 minutes to
whatever actually works for you. Rewrite the messages. Delete a button you never
press. A tool that fits you exactly is worth more than a tool that is well
designed in general.

---

## Licence

[MIT](LICENSE). Use this code for anything you like, including your own projects
and your own tools - just keep the copyright notice with it. It comes with no
warranty, which for a set of learning projects that move files around is worth
reading literally.
