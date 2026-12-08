# Chapter 11: snippets that are not runnable programs

## Mistakes shown on purpose (these do not compile)

These come from the book's "Common Mistakes" sections. They are wrong on purpose, so they are not in `Examples`.
The compiler message is what Visual Studio or `dotnet build` really reports for each one.

### Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

```csharp
void MyMethod()
{
    // Error: 'await' can only be used in an 'async' method
    await Task.Delay(1000);
}
```

Compiler says:

- `CS4033`: The 'await' operator can only be used within an async method. Consider marking this method with the 'async' modifier and changing its return type to 'Task'.

### Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

```csharp
{
    // No asynchronous operation
    return a + b;
}
```

Compiler says:

- `CS0103`: The name 'a' does not exist in the current context
- `CS0103`: The name 'b' does not exist in the current context
