# Chapter 03: snippets that are not runnable programs

## Mistakes shown on purpose (these do not compile)

These come from the book's "Common Mistakes" sections. They are wrong on purpose, so they are not in `Examples`.
The compiler message is what Visual Studio or `dotnet build` really reports for each one.

### Common Mistakes with if and else Statements

```csharp
if (score = 50) // Error: Assigning 50 instead of comparing
{
    Console.WriteLine("You scored 50.");
}
```

Compiler says:

- `CS0103`: The name 'score' does not exist in the current context

### Common Mistakes With Nested if Statements

```csharp
if (age > 18)
{
    int adultAge = age; // Declared inside the block
}
Console.WriteLine(adultAge); // Error: Variable is out of scope
```

Compiler says:

- `CS0103`: The name 'age' does not exist in the current context
- `CS0103`: The name 'adultAge' does not exist in the current context

## Syntax templates (placeholders, not real code)

The book uses words such as `condition` or `returnType` as stand-ins. They are shown here for reference.

### for Loop

```csharp
for (initialization; condition; increment) {
    // Code to execute in each iteration
}
```

### Nested Loops

```csharp
// Outer loop
for (initialization; condition; increment) {
    // Inner loop
    for (initialization; condition; increment) { 
        // Code to execute in each iteration
    }
}
```

### while Loop

```csharp
while (condition) {
    // Code to execute while the condition is true
}
```

### The do-while Loop

```csharp
do {
    // Code to execute
} while (condition);
```

### The switch-case Statement

```csharp
switch (variable)

{
    case value1:
        // Code for value1
        break;

    case value2:
        // Code for value2
        break;

    default:
        // Code if none of the cases match
        break;
}
```
