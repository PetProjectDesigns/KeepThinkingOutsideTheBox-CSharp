# Chapter 06: snippets that are not runnable programs

## Mistakes shown on purpose (these do not compile)

These come from the book's "Common Mistakes" sections. They are wrong on purpose, so they are not in `Examples`.
The compiler message is what Visual Studio or `dotnet build` really reports for each one.

### Common Mistakes Beginners Make When Using Strings In C# Programming

```csharp
// Error: Backslash needs escaping
string path = "C:\Users\Name";
```

Compiler says:

- `CS1009`: Unrecognized escape sequence

### Common Mistakes Beginners Make When Using Strings In C# Programming

```csharp
string word = "hello";
// Error: Strings are immutable
word[0] = 'H';
```

Compiler says:

- `CS0200`: Property or indexer 'string.this

### Common Mistakes Beginners Make When Using Strings In C# Programming

```csharp
string word = "hello";

// Error: Cannot modify string like an array
word[0] = 'H';
```

Compiler says:

- `CS0200`: Property or indexer 'string.this
