# Chapter Examples

> **Prefer reading in a browser?** Open [`Chapter-Examples-Guide.html`](Chapter-Examples-Guide.html). It has this README and every "Does not compile" note in one page, with light and dark mode.

Runnable code for **Chapters 2 to 13** of *Keep Thinking Outside the Box: C#*. Every code listing in those chapters has its own file,
grouped into one small project per chapter, so you can run an example, change it, and break it on purpose.

The seven larger projects from Chapter 15 are in the [`Project-01` to `Project-07` folders](../) next to this one.

## You need

- The **.NET SDK** (version 9 or newer) and either **Visual Studio** or a terminal. See the book's Introduction for installing them.
- Chapter 10 also needs SQL Server LocalDB (installed with Visual Studio). Its README explains the one-time setup.

## How to run an example

1. Open a chapter folder, for example `Chapter-04-Methods`.
2. In Visual Studio, open `Chapter04.csproj` and press F5. In a terminal, run `dotnet run` in that folder.
3. Type the number of the example you want. Each chapter's own README lists them.

## Chapters

| Chapter | Topic | Examples |
|---|---|---|
| 02 | [Basic Concepts of C# Programming](Chapter-02-Basic-Concepts/) | 24 |
| 03 | [Control Structures](Chapter-03-Control-Structures/) | 36 |
| 04 | [Methods](Chapter-04-Methods/) | 25 |
| 05 | [Arrays and Collections](Chapter-05-Arrays-and-Collections/) | 33 |
| 06 | [Strings](Chapter-06-Strings/) | 35 |
| 07 | [Object-Oriented Programming](Chapter-07-Object-Oriented-Programming/) | 23 |
| 08 | [Exception Handling](Chapter-08-Exception-Handling/) | 29 |
| 09 | [File Handling](Chapter-09-File-Handling/) | 26 |
| 10 | [Working with Databases](Chapter-10-Databases/) | 22 |
| 11 | [Asynchronous Programming](Chapter-11-Asynchronous-Programming/) | 31 |
| 12 | [Debugging and Optimization](Chapter-12-Debugging-and-Optimization/) | 5 |
| 13 | [ADHD-Friendly Coding Practices](Chapter-13-ADHD-Friendly-Coding-Practices/) | 7 |

## Build everything

```
dotnet build Chapter-Examples.sln
```

Each chapter is its own project because the book reuses names like `Program`, `Car` and `Dog` in different listings.
