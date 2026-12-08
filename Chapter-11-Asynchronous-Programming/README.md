# Chapter 11: Asynchronous Programming

Runnable examples from Chapter 11 of *Keep Thinking Outside the Box: C#*. Each file in `Examples` is one code listing from the chapter.

## Run them

**Visual Studio:** open `Chapter11.csproj`, press F5, and type an example number.

**Terminal:**

```
dotnet run              # shows the menu
dotnet run -- 07        # runs Example 07 directly
```

## About these files

- Code is the book's code. Where something had to be added to make it run (a variable, a class, a `try` block, a `Main`), the file says so in a `// Note:` or `// Setup so this snippet can run on its own:` comment.
- A few snippets only define classes. They are marked *definitions only*; where possible a short `Main` was added to use them.
- Examples that show a common mistake and crash at run time do so on purpose. The menu reports the error and carries on.
- Mistakes that do not even compile are listed in `Does-Not-Compile.md` instead of `Examples`.
- `/* Output shown in the book: ... */` at the bottom of a file is what the book prints for that listing.

## Examples

| # | Section | File | |
|---|---|---|---|
| 01 | The async Keyword | [Example-01-The-async-Keyword.cs](Examples/Example-01-The-async-Keyword.cs) |  |
| 02 | The await Keyword | [Example-02-The-await-Keyword.cs](Examples/Example-02-The-await-Keyword.cs) |  |
| 03 | Creating & Running Tasks | [Example-03-Creating-Running-Tasks.cs](Examples/Example-03-Creating-Running-Tasks.cs) |  |
| 04 | Handling Task Exceptions | [Example-04-Handling-Task-Exceptions.cs](Examples/Example-04-Handling-Task-Exceptions.cs) |  |
| 05 | Calling An Async Method: | [Example-05-Calling-An-Async-Method.cs](Examples/Example-05-Calling-An-Async-Method.cs) |  |
| 06 | Working with async and await in Real-World Scenarios | [Example-06-Working-with-async-and-await-in-Real-World-Scena.cs](Examples/Example-06-Working-with-async-and-await-in-Real-World-Scena.cs) |  |
| 07 | Asynchronous File I/O: | [Example-07-Asynchronous-File-I-O.cs](Examples/Example-07-Asynchronous-File-I-O.cs) |  |
| 08 | Parallel Tasks: | [Example-08-Parallel-Tasks.cs](Examples/Example-08-Parallel-Tasks.cs) |  |
| 09 | Cancelling Async Work | [Example-09-Cancelling-Async-Work.cs](Examples/Example-09-Cancelling-Async-Work.cs) |  |
| 10 | Running Tasks Together with Task.WhenAll | [Example-10-Running-Tasks-Together-with-Task-WhenAll.cs](Examples/Example-10-Running-Tasks-Together-with-Task-WhenAll.cs) |  |
| 11 | Streams of Results with IAsyncEnumerable | [Example-11-Streams-of-Results-with-IAsyncEnumerable.cs](Examples/Example-11-Streams-of-Results-with-IAsyncEnumerable.cs) |  |
| 12 | Best Practices For Asynchronous Programming | [Example-12-Best-Practices-For-Asynchronous-Programming.cs](Examples/Example-12-Best-Practices-For-Asynchronous-Programming.cs) |  |
| 13 | Best Practices For Asynchronous Programming | [Example-13-Best-Practices-For-Asynchronous-Programming.cs](Examples/Example-13-Best-Practices-For-Asynchronous-Programming.cs) |  |
| 14 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-14-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-14-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 15 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-15-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-15-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 16 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-16-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-16-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 17 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-17-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-17-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 18 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-18-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-18-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 19 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-19-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-19-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 20 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-20-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-20-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 21 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-21-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-21-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 22 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-22-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-22-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 23 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-23-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-23-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 24 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-24-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-24-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 25 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-25-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-25-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 26 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-26-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-26-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 27 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-27-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-27-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 28 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-28-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-28-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 29 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-29-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-29-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 30 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-30-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-30-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 31 | Common Mistakes Beginners Make When Working With Asynchronous Programming In C# | [Example-31-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-31-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
