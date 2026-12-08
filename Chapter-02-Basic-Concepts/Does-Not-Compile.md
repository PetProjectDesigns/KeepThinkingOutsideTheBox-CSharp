# Chapter 02: snippets that are not runnable programs

## Mistakes shown on purpose (these do not compile)

These come from the book's "Common Mistakes" sections. They are wrong on purpose, so they are not in `Examples`.
The compiler message is what Visual Studio or `dotnet build` really reports for each one.

### Common Mistakes in C# programming

```csharp
using System;

class Program
{
    Console.WriteLine("Hello, World!");
    // Error: This line won't execute without Main()
}
```

Compiler says:

- `CS1519`: Invalid token '(' in a member declaration
- `CS1031`: Type expected
- `CS8124`: Tuple must contain at least two elements.
- `CS1026`: ) expected

### Common Mistakes in C# programming

```csharp
Console.WriteLine("Hello, World!")
// Missing semicolon causes an error
```

Compiler says:

- `CS1002`: ; expected

### Common Mistakes in C# programming

```csharp
// Error: Variable names cannot contain spaces
int my variable = 10;

// Error: Variable names cannot start with numbers
int 1value = 5;

// Error: 'class' is a reserved keyword
int class = 7;
```

Compiler says:

- `CS1002`: ; expected
- `CS1001`: Identifier expected
- `CS1513`: } expected
- `CS1514`: { expected

### Common Mistakes in C# programming

```csharp
int number = "hello";
// Error: Cannot assign a string to an int variable
```

Compiler says:

- `CS0029`: Cannot implicitly convert type 'string' to 'int'

### Common Mistakes in C# programming

```csharp
Console.WriteLine("Enter your name:");
string name = Console.WriteLine(); // Error: Console.WriteLine() does not return user input
```

Compiler says:

- `CS0029`: Cannot implicitly convert type 'void' to 'string'

### Common Mistakes in C# programming

```csharp
using System;

class Program
{
    static void Main()
    {
        int value = 10;
    }

    static void PrintValue()
    {
        Console.WriteLine(value); // Error: 'value' is not accessible here
    }
}
```

Compiler says:

- `CS0103`: The name 'value' does not exist in the current context

### Common Mistakes in C# programming

```csharp
console.writeline("Hello");
// Error: 'console' and 'writeline' are all lowercase & incorrect
```

Compiler says:

- `CS0103`: The name 'console' does not exist in the current context
