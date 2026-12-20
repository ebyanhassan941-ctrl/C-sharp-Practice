# Chapter 5: Modularizing Your Code with Methods (Part 2)

*Starting Out with Visual C# (Gaddis), 6th Edition, Global Edition*
*Study notes covering everything **after Concept of Return Point** (Slides 9-23)*

---

## 1. Top-Down Design

**Top-down design** is a technique used to modularize a program. It breaks an algorithm down into methods.

### The process

1. Break the overall task into a series of **subtasks**.
2. Examine each subtask. If it can be broken down further, break it down. Repeat until no more subtasks can be identified.
3. Write each subtask in code as a **method**.

### Example: "Make Tea"

**Step 1: Break the big task into subtasks**

- Boil water
- Add tea
- Add milk
- Serve

**Step 2: Break each subtask into smaller subtasks (if needed)**

"Boil water" becomes:

- Put water in kettle
- Turn on kettle
- Wait until boiling

Continue until everything is small and simple.

**Step 3: Convert each small subtask into a method**

```csharp
private void MakeTea()
{
    BoilWater();
    AddTea();
    AddMilk();
    Serve();
}

private void BoilWater()
{
    PutWaterInKettle();
    TurnOnKettle();
    WaitUntilBoiling();
}
```

---

## 2. Passing Arguments to Methods

| Term | Definition |
|---|---|
| **Argument** | Any piece of data passed **into** a method when it is called. |
| **Parameter** | A variable that **receives** the argument inside the method. |

### Example

Here `"Hello"` is an argument passed to `MessageBox.Show`:

```csharp
MessageBox.Show("Hello");
```

Here `value` is an `int` parameter:

```csharp
private void DisplayValue(int value)
{
    MessageBox.Show(value.ToString());
}
```

Calling it with `5` as the argument:

```csharp
DisplayValue(5);
```

### Contents of variables as arguments

You can pass variables and expressions as arguments:

```csharp
int x = 5;
DisplayValue(x);                  // passes 5
DisplayValue(x * 4);              // expression result (20) is passed
DisplayValue(int.Parse("700"));   // method result (700) is passed
```

---

## 3. Argument and Parameter Data Type Compatibility

An argument's data type must be **assignment compatible** with the receiving parameter's data type.

| Parameter type | Accepts | Does NOT accept |
|---|---|---|
| `string` | `string` only | any other type |
| `int` | `int` | `double`, `decimal` |
| `double` | `double`, `int` | `decimal` |
| `decimal` | `decimal`, `int` | `double` |

---

## 4. Passing Multiple Arguments

To accept multiple arguments, a method must have **multiple parameters**.

```csharp
private void Add(int num1, int num2)
{
    int sum = num1 + num2;
    MessageBox.Show(sum.ToString());
}
```

```csharp
Add(10, 20);
```

Arguments are matched to parameters **by position**: `10` goes to `num1` and `20` goes to `num2`.

---

## 5. Named Arguments

In the method call you can specify **which parameter** each argument goes into.

**Syntax:** `parameterName: value`

```csharp
private void ShowName(string firstName, string lastName)
{
    MessageBox.Show(firstName + " " + lastName);
}
```

```csharp
ShowName(firstName: "SHUAB", lastName: "DUAD");
ShowName(lastName: "DUAD", firstName: "SHUAB");   // order does not matter
```

Both calls produce the same result.

---

## 6. Default Arguments

You can provide a **default value** for a parameter in the method header.

```csharp
private void ShowTax(decimal price, decimal taxRate = 0.07m)
{
    decimal tax = price * taxRate;
    MessageBox.Show("The tax is " + tax.ToString("c"));
}
```

```csharp
ShowTax(100.0m);          // uses the default taxRate (0.07m)
ShowTax(100.0m, 0.08m);   // overrides the default with 0.08m
```

> **Tip:** Parameters with default values must come **after** the parameters without defaults.

---

## 7. Passing Arguments by Reference (`ref`)

A **reference parameter** does not receive a copy of the argument's value. It becomes a **reference to the argument** that was passed in. The method can therefore **change the value of the argument** in the calling part of the program.

- Declare it with the `ref` keyword **before the data type**.
- Use the `ref` keyword **before the argument** in the call too.

```csharp
private void SetToZero(ref int number)
{
    number = 0;
}
```

```csharp
int myVar = 99;
SetToZero(ref myVar);
// myVar is now 0
```

---

## 8. Value Parameter vs. Reference Parameter

### Passing by value (no `ref`)

```csharp
private void Settozero(int number)
{
    number = 99;
    MessageBox.Show("Number is " + number.ToString());
}
```

```csharp
int x = 100;
Settozero(x);
MessageBox.Show(x.ToString());   // still shows 100
```

The method works on a **copy**, so `x` is **not** changed.

### Passing by reference (`ref`)

```csharp
private void Settozero(ref int number)
{
    number = 99;
    MessageBox.Show("Number is " + number.ToString());
}
```

```csharp
int x = 100;
Settozero(ref x);
MessageBox.Show(x.ToString());   // now shows 99
```

The method works on the **original variable**, so `x` **is** changed.

| | Value parameter | `ref` parameter |
|---|---|---|
| Receives | A copy of the value | A reference to the variable |
| Can change the caller's variable? | No | Yes |
| Keyword in method header | none | `ref` |
| Keyword in method call | none | `ref` |
| `x` after the call (starting at 100) | 100 | 99 |

---

## 9. Output Parameters (`out`)

An **output parameter** works like a reference parameter, with these differences:

- The argument **does not have to have a value** before it is passed in.
- The method **must set** the output parameter to some value before it finishes.

Declare it with `out` before the data type, and use `out` in the call too.

```csharp
private void SetToZero(out int number)
{
    number = 0;
}
```

```csharp
int myVar;                 // no value needed yet
SetToZero(out myVar);      // myVar is now 0
```

### `ref` vs. `out`

| | `ref` | `out` |
|---|---|---|
| Variable must be initialized before the call | Yes | No |
| Method must assign a value | No | Yes |
| Keyword in header and call | `ref` | `out` |

---

## 10. Value-Returning Methods

A **value-returning method** returns a value to the part of the program that called it.

It is like a void method in these ways:

- It contains a group of statements that performs a specific task.
- To execute it, you call it.

.NET provides many value-returning methods. For example, `int.Parse` accepts a string and returns an `int`:

```csharp
int number = int.Parse("100");
//           ^ method call    ^ argument
```

---

## 11. Writing Your Own Value-Returning Methods

### General format

```csharp
AccessModifier DataType MethodName(ParameterList)
{
    statements;
    return expression;
}
```

| Part | Meaning |
|---|---|
| **AccessModifier** | `private` or `public` |
| **DataType** | `int`, `double`, `decimal`, `string`, `bool`, etc. (the type of value returned) |
| **MethodName** | Identifier of the method; must be unique in a program |
| **ParameterList** | Optional list of parameters |
| **Expression** | Any value, variable, or expression that has a value |

---

## 12. The `return` Statement

- A value-returning method **must** have a `return` statement.
- It is usually the **last statement** of the method.
- It sends a value back to the statement that called the method.
- The returned value's type must **match the method's data type**.

```csharp
private int Sum(int num1, int num2)
{
    return num1 + num2;
}
```

This is an `int` method, so it can only return an `int` value.

### Same idea, different types

```csharp
// double type
private double Sum(double num1, double num2)
{
    return num1 + num2;
}

// int type
private int Sum(int num1, int num2)
{
    return num1 + num2;
}

// decimal type
private decimal Sum(decimal num1, decimal num2)
{
    return num1 + num2;
}
```

---

## 13. Returning Values to Variables

A method does **not keep** the value once it is returned. Store the result in a variable if you need to use it again.

```csharp
int combinedAge = Sum(userAge, friendAge);

private int Sum(int num1, int num2)
{
    return num1 + num2;
}
```

After execution, the result is stored in `combinedAge`.

---

## 14. Boolean Methods

A **Boolean method** returns either `true` or `false`. Use it to test a condition.

```csharp
private bool IsEven(int number)
{
    bool numberIsEven;

    if (number % 2 == 0)
    {
        numberIsEven = true;
    }
    else
    {
        numberIsEven = false;
    }

    return numberIsEven;
}
```

- The `if` statement evaluates the value passed into `number`.
- The `return` statement returns `true` or `false`.

### Using it

```csharp
if (IsEven(10))
{
    MessageBox.Show("Even number");
}
```

---

## 15. Returning a String from a Method

A value-returning method can also return a `string`.

```csharp
private string FullName(string first, string middle, string last)
{
    return first + " " + middle + " " + last;
}
```

```csharp
string fullName = FullName("Mohamed", "Abdullahi", "Ali");
// fullName = "Mohamed Abdullahi Ali"
```

---

## 16. Quick Summary

| Topic | Key point |
|---|---|
| **Top-down design** | Break a big task into subtasks, then write each as a method. |
| **Argument** | Data passed into a method in the call. |
| **Parameter** | Variable in the method header that receives the argument. |
| **Type compatibility** | `int` can go into `double` or `decimal`; `double` and `decimal` cannot go into each other or into `int`. |
| **Multiple arguments** | Matched to parameters by position. |
| **Named arguments** | `parameterName: value`; order does not matter. |
| **Default arguments** | `decimal taxRate = 0.07m`; the argument becomes optional. |
| **`ref`** | Method can change the caller's variable; the variable must have a value first. |
| **`out`** | Like `ref`, but no initial value is needed and the method must assign one. |
| **Value-returning method** | Has a data type instead of `void` and uses `return`. |
| **`return`** | Sends a value back; the type must match the method's type. |
| **Boolean method** | Returns `true` or `false` to test a condition. |
| **String method** | Returns a `string` to the caller. |

---

*End of Chapter 5 notes. For Slides 1-8 (up to Concept of Return Point), see `README_Chapter5_Methods_EN.md`.*