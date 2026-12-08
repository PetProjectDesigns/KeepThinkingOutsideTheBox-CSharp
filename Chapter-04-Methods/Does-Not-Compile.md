# Chapter 04: snippets that are not runnable programs

## Mistakes shown on purpose (these do not compile)

These come from the book's "Common Mistakes" sections. They are wrong on purpose, so they are not in `Examples`.
The compiler message is what Visual Studio or `dotnet build` really reports for each one.

### Some common mistakes beginners make when using methods in c# programming

```csharp
// Mistake: Missing data types for parameters
int AddNumbers(num1, num2)
{
    return num1 + num2;
}
```

Compiler says:

- `CS1001`: Identifier expected

### Some common mistakes beginners make when using methods in c# programming

```csharp
void GetSum(int num1, int num2)
{
    // Error: A `void` method cannot return a value
    return num1 + num2;
}
```

Compiler says:

- `CS0127`: Since 'Program.GetSum(int, int)' returns void, a return keyword must not be followed by an object expression

### Some common mistakes beginners make when using methods in c# programming

```csharp
void PrintName(string name)
{
    Console.WriteLine("Hello, " + name);
}

PrintName(); // Error: Missing argument
PrintName(123); // Error: Argument type mismatch
```

Compiler says:

- `CS7036`: There is no argument given that corresponds to the required parameter 'name' of 'Program.PrintName(string)'
- `CS1503`: Argument 1: cannot convert from 'int' to 'string'

### Some common mistakes beginners make when using methods in c# programming

```csharp
void SetName()
{
    // Local variable
    string name = "Alice";
}
// Error: `name` is not accessible here
Console.WriteLine(name);
```

Compiler says:

- `CS0103`: The name 'name' does not exist in the current context

## Syntax templates (placeholders, not real code)

The book uses words such as `condition` or `returnType` as stand-ins. They are shown here for reference.

### Basic Syntax For Declaring A Function

```csharp
returnType MethodName(parameters)
{
    // Code to execute
}
```

### Understanding Recursion

```csharp
return_type function_name(parameters) {
    if (base_case_condition) {

        // Code to handle the base case
        return base_value; // Optional, depending on the function

    } else {

        // Recursive call
        return function_name(updated_parameters);
    }
}
```
