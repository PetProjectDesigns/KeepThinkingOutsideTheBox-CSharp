# Chapter 05: snippets that are not runnable programs

## Mistakes shown on purpose (these do not compile)

These come from the book's "Common Mistakes" sections. They are wrong on purpose, so they are not in `Examples`.
The compiler message is what Visual Studio or `dotnet build` really reports for each one.

### Common Mistakes Beginners Make When Using Arrays In C# Programming

```csharp
int[] numbers;

// Error: Array is not initialized
numbers[0] = 10;
```

Compiler says:

- `CS0165`: Use of unassigned local variable 'numbers'

### Common Mistakes Beginners Make When Using Arrays In C# Programming

```csharp
int[] numbers = { 1, 2, 3 };

// Error: Arrays cannot be resized
numbers.Add(4);
```

Compiler says:

- `CS1061`: 'int

### Common Mistakes Beginners Make When Using Arrays In C# Programming

```csharp
int[] numbers = new int[3];

// Error: Cannot store a string in an int array
numbers[0] = "text";
```

Compiler says:

- `CS0029`: Cannot implicitly convert type 'string' to 'int'
