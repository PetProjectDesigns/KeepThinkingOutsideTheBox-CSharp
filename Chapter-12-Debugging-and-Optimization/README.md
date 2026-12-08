# Chapter 12: Debugging and Optimization

Runnable examples from Chapter 12 of *Keep Thinking Outside the Box: C#*. Each file in `Examples` is one code listing from the chapter.

## Run them

**Visual Studio:** open `Chapter12.csproj`, press F5, and type an example number.

**Terminal:**

```
dotnet run              # shows the menu
dotnet run -- 07        # runs Example 07 directly
```

## About the tests

The NUnit examples are run with NUnitLite from `Main`, so you can see them pass without a separate test project.

## About these files

- Code is the book's code. Where something had to be added to make it run (a variable, a class, a `try` block, a `Main`), the file says so in a `// Note:` or `// Setup so this snippet can run on its own:` comment.
- A few snippets only define classes. They are marked *definitions only*; where possible a short `Main` was added to use them.
- Examples that show a common mistake and crash at run time do so on purpose. The menu reports the error and carries on.

- `/* Output shown in the book: ... */` at the bottom of a file is what the book prints for that listing.

## Examples

| # | Section | File | |
|---|---|---|---|
| 01 | How to Set a Breakpoint | [Example-01-How-to-Set-a-Breakpoint.cs](Examples/Example-01-How-to-Set-a-Breakpoint.cs) |  |
| 02 | Example Of A Test Case | [Example-02-Example-Of-A-Test-Case.cs](Examples/Example-02-Example-Of-A-Test-Case.cs) |  |
| 03 | Test Case (Using NUnit): | [Example-03-Test-Case-Using-NUnit.cs](Examples/Example-03-Test-Case-Using-NUnit.cs) |  |
| 04 | Real-World Example: Testing A Discount Calculator | [Example-04-Real-World-Example-Testing-A-Discount-Calculator.cs](Examples/Example-04-Real-World-Example-Testing-A-Discount-Calculator.cs) |  |
| 05 | Common Mistakes Beginners Make When Learning & Practicing Debugging And Testing In C# programming | [Example-05-Common-Mistakes-Beginners-Make-When-Learning-Pra.cs](Examples/Example-05-Common-Mistakes-Beginners-Make-When-Learning-Pra.cs) |  |
