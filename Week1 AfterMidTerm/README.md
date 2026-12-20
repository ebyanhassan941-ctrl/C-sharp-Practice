# Chapter 5: Modularizing Your Code with Methods

*Starting Out with Visual C# (Gaddis), 6th Edition, Global Edition*
*Study notes covering the slides up to and including **Concept of Return Point***

---

## Table of Contents

1. [Introduction to Methods](#1-introduction-to-methods)
2. [void Methods](#2-void-methods)
3. [Calling a Method](#3-calling-a-method)
4. [Concept of Return Point](#4-concept-of-return-point)
5. [Quick Summary](#5-quick-summary)

---

## 1. Introduction to Methods

A **method** is a named group of statements that performs a specific task. Methods let you break a complex program into small, manageable pieces.

- This approach is known as **divide and conquer**.
- Breaking a program into smaller units of code, such as methods, is called **modularization**.

### The two types of methods

| Type | What it does |
|---|---|
| **void method** | Executes a group of statements and then terminates. It does **not** return a value. |
| **Value-returning method** | Returns a value to the statement that called it. |

### Example: one long sequence vs. methods

**One long sequence of statements:**

```csharp
private void myButton_Click(object sender, EventArgs e)
{
    // statement;
    // statement;
    // statement;
    // statement;
    // ...
}
```

**Using methods to divide and conquer:**

```csharp
private void myButton_Click(object sender, EventArgs e)
{
    Method2();
    Method3();
}

private void Method2()
{
    // statements;
}

private void Method3()
{
    // statements;
}
```

---

## 2. void Methods

A **void method** simply executes the statements it contains and then terminates. It does not return any value to the statement that called it.

### Method definition

To create a method, you write its **definition**. A definition has two parts:

| Part | Description |
|---|---|
| **Header** | Appears at the beginning of the definition. Indicates the access mode, return type, and method name. |
| **Body** | A collection of statements that are performed when the method is executed. |

### The four parts of a method header

| Part | Description |
|---|---|
| **Access modifier** | A keyword that defines the access control (see below). |
| **Return type** | Specifies whether or not the method returns a value. `void` means it returns nothing. |
| **Method name** | The identifier of the method. It must be unique in a given program. This book uses Pascal case. |
| **Parentheses** | A method's name is always followed by a pair of parentheses `()`. |

### Access modifiers

- **`private`**: the method can be called only by code inside the **same class**.
- **`public`**: the method can be called by code **outside** the class.

### Example of a method header

```csharp
private void DisplayMessage()
{
    MessageBox.Show("This is the DisplayMessage method.");
}
```

| Access Modifier | Return Type | Method Name | Parentheses |
|:---:|:---:|:---:|:---:|
| `private` | `void` | `DisplayMessage` | `()` |

> **Naming tip:** C# convention is **PascalCase** for method names (each word starts with a capital letter, e.g., `DisplayMessage`). The slide labels this "camelCase", but camelCase starts with a lowercase letter, so PascalCase is the accurate term.

### Declaring a method inside a class

- Methods usually belong to a **class**.
- In Visual C# applications, methods typically belong to the application's default **`Form1`** class.
- In this book, methods are created **inside the `Form1` class**.

```csharp
namespace Example
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Your method definitions will appear here, inside Form1 class.
    }
}
```

### What if the access modifier is omitted?

| Location | Example | Becomes |
|---|---|---|
| Inside a class | `void Test()` | `private` |
| Inside a struct | `void Test()` | `private` |
| Inside an interface | `void Test();` | `public abstract` |
| Local function inside another method | n/a | private to that scope |

---

## 3. Calling a Method

A method executes only when it is **called**.

- **Event handlers** are called when specific events take place (for example, a button click).
- Other methods are executed by **method call statements**.
- A **method call statement** is the name of the method followed by a pair of parentheses, for example `DisplayMessage();`

```csharp
private void goButton_Click(object sender, EventArgs e)
{
    MessageBox.Show("This is the goButton_Click method.");
    DisplayMessage();   // method call
}

private void DisplayMessage()
{
    MessageBox.Show("This is the DisplayMessage method.");
}
```

When the button is clicked, the first message box appears, then `DisplayMessage()` is called and the second message box appears.

---

## 4. Concept of Return Point

When a method is called, the system needs to know **where the program should go back to** after the method ends.

### How it works

1. The system saves the **memory address** of the current location. This saved location is called the **return point**.
2. The system jumps to the method and executes the statements in its body.
3. When the method ends, the system **jumps back to the return point** and resumes execution.

### Simple example

```csharp
MessageBox.Show("Start");
SayHello();                  // method call
MessageBox.Show("End");
```

### Flow

| Step | What happens |
|:---:|---|
| 1 | Show **"Start"**. |
| 2 | Save the **return point** (the location right after the `SayHello();` call). |
| 3 | Go into the `SayHello()` method. |
| 4 | Finish running `SayHello()`. |
| 5 | Jump **back to the saved return point**. |
| 6 | Continue with **"End"**. |

```
Start --> SayHello() --> [runs inside the method] --> jump back --> End
              ^                                           |
              +------------ saved return point <----------+
```

---

## 5. Quick Summary

- A **method** is a named block of code used for **modularization** (divide and conquer).
- **void methods** return nothing; **value-returning methods** return a value to the caller.
- A method header consists of: **access modifier + return type + method name + parentheses**.
- `private` = accessible only inside the same class; `public` = accessible from outside the class.
- A method runs when it is **called** using its name followed by `()`.
- The **return point** is the saved memory address that tells the system where to resume after a method finishes.

---

*Next topics (not covered in this ReadMe): Top-Down Design, Passing Arguments to Methods, Passing Arguments by Reference, Value-Returning Methods.*