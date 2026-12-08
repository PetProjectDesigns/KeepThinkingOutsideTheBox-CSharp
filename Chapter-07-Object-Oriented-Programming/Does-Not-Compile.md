# Chapter 07: snippets that are not runnable programs

## Mistakes shown on purpose (these do not compile)

These come from the book's "Common Mistakes" sections. They are wrong on purpose, so they are not in `Examples`.
The compiler message is what Visual Studio or `dotnet build` really reports for each one.

### Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming

```csharp
class Car
{
    public string color;
}

// Error: Cannot access 'color' without creating an object
Car.color = "Red";
```

Compiler says:

- `CS0120`: An object reference is required for the non-static field, method, or property 'Car.color'

### Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming

```csharp
// Direct and sufficient
class Dog : Animal { }
```

Compiler says:

- `CS0246`: The type or namespace name 'Animal' could not be found (are you missing a using directive or an assembly reference?)
