# Chapter 10: Working with Databases

Runnable examples from Chapter 10 of *Keep Thinking Outside the Box: C#*. Each file in `Examples` is one code listing from the chapter.

## Run them

**Visual Studio:** open `Chapter10.csproj`, press F5, and type an example number.

**Terminal:**

```
dotnet run              # shows the menu
dotnet run -- 07        # runs Example 07 directly
```

## Before you run Chapter 10

These examples talk to a SQL Server database. Visual Studio installs **SQL Server LocalDB**, which is enough.

1. Run `Sql\00-Setup.sql` once (it creates `StudentDB` and an empty `Students` table). Run it again any time to reset.
   From a terminal: `sqlcmd -S "(localdb)\MSSQLLocalDB" -i Sql\00-Setup.sql`
2. Run the examples in order. Examples 07 to 10 insert, read, update and delete student 1, so run them in that order
   (re-run the setup script if you want to start again).

The book uses a placeholder server name; here the connection string points at LocalDB. Change it if you use another server.

## About these files

- Code is the book's code. Where something had to be added to make it run (a variable, a class, a `try` block, a `Main`), the file says so in a `// Note:` or `// Setup so this snippet can run on its own:` comment.
- A few snippets only define classes. They are marked *definitions only*; where possible a short `Main` was added to use them.
- Examples that show a common mistake and crash at run time do so on purpose. The menu reports the error and carries on.

- `/* Output shown in the book: ... */` at the bottom of a file is what the book prints for that listing.

## Examples

| # | Section | File | |
|---|---|---|---|
| 01 | Connection String | [Example-01-Connection-String.cs](Examples/Example-01-Connection-String.cs) |  |
| 02 | Establish A Connection | [Example-02-Establish-A-Connection.cs](Examples/Example-02-Establish-A-Connection.cs) |  |
| 03 | Executing SQL Commands | [Example-03-Executing-SQL-Commands.cs](Examples/Example-03-Executing-SQL-Commands.cs) |  |
| 04 | CRUD Operations | [Example-04-CRUD-Operations.cs](Examples/Example-04-CRUD-Operations.cs) |  |
| 05 | Read (SELECT) | [Example-05-Read-SELECT.cs](Examples/Example-05-Read-SELECT.cs) |  |
| 06 | Update | [Example-06-Update.cs](Examples/Example-06-Update.cs) |  |
| 07 | Delete | [Example-07-Delete.cs](Examples/Example-07-Delete.cs) |  |
| 08 | Using Parameterized Queries To Prevent SQL Injection | [Example-08-Using-Parameterized-Queries-To-Prevent-SQL-Injec.cs](Examples/Example-08-Using-Parameterized-Queries-To-Prevent-SQL-Injec.cs) |  |
| 09 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-09-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-09-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 10 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-10-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-10-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 11 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-11-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-11-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 12 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-12-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-12-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 13 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-13-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-13-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 14 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-14-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-14-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 15 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-15-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-15-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 16 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-16-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-16-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 17 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-17-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-17-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 18 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-18-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-18-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 19 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-19-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-19-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 20 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-20-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-20-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 21 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-21-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-21-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
| 22 | Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming | [Example-22-Common-Mistakes-Beginners-Make-When-Working-With.cs](Examples/Example-22-Common-Mistakes-Beginners-Make-When-Working-With.cs) |  |
