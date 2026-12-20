# Week 1 (After Midterm): Methods in C#

This week introduces **methods**: named blocks of code that perform a specific task. Methods help break a program into small, reusable pieces (**divide and conquer**, also called **modularization**).

## Folder Structure

```
Week1 AfterMidTerm/
├── README.md
└── screenshot/
    ├── problemOfWithoutMethod.png
    ├── methodSolving.png
    ├── methodCreate.png
    └── methodCall.png
```

## Table of Contents

1. [The Problem Without Methods](#1-the-problem-without-methods)
2. [How Methods Solve the Problem](#2-how-methods-solve-the-problem)
3. [Creating a Method](#3-creating-a-method)
4. [Calling a Method](#4-calling-a-method)
5. [Summary](#5-summary)

---

## 1. The Problem Without Methods

Without methods, the same statements must be **written again and again** wherever they are needed. This makes the program:

- Long and hard to read
- Hard to maintain (a change must be made in every copy)
- Easy to break by mistake

![Problem without using a method](problemOfWithoutMethod.png)

*Figure 1: Repeated code when no method is used.*

---

## 2. How Methods Solve the Problem

With a method, the code is written **once** and **reused** as many times as needed. Benefits:

- Shorter and cleaner code
- A change is made in one place only
- Easier to read, test, and debug
- Code reuse

![Solving the problem using a method](methodSolving.png)

*Figure 2: The same task solved by using a method.*

---

## 3. Creating a Method

A method definition has two parts: a **header** and a **body**.

| Header part | Description |
|---|---|
| **Access modifier** | `private` (same class only) or `public` (accessible from outside the class) |
| **Return type** | `void` means the method returns nothing |
| **Method name** | Unique name, written in PascalCase |
| **Parentheses** | `()` always follow the method name |

```csharp
private void DisplayMessage()
{
    MessageBox.Show("This is the DisplayMessage method.");
}
```

![Creating a method](methodCreate.png)

*Figure 3: Creating (defining) a method inside the `Form1` class.*

---

## 4. Calling a Method

A method runs only when it is **called**. A method call statement is the method name followed by parentheses.

```csharp
private void goButton_Click(object sender, EventArgs e)
{
    MessageBox.Show("This is the goButton_Click method.");
    DisplayMessage();   // method call
}
```

When a method is called, the system saves the **return point**, runs the method, then jumps back and continues with the next statement.

![Calling a method](methodCall.png)

*Figure 4: Calling the method from an event handler.*

---

## 5. Summary

| Concept | Key point |
|---|---|
| Method | A named block of code that performs one task |
| void method | Executes its statements and returns no value |
| Header | Access modifier + return type + name + `()` |
| Create | Write the method definition once |
| Call | Use `MethodName();` as many times as needed |
| Return point | Where execution resumes after the method ends |