# Week 2 (After Midterm): Arguments, Parameters, and Return Types in C#

This week builds on methods by showing how to **pass data into methods** (arguments and parameters) and how to **get a value back** (return type).

## Folder Structure

```
Week2 afterMidTerm/
└── File screenshot and README/
    ├── README.md
    └── screenshotOnly/
        ├── passingArgument.png
        ├── contentArgument.png
        ├── namingArgument.png
        ├── defaultParameter.png
        ├── referenceArgument.png
        ├── outParameter.png
        └── ReturmType.png
```


## 1. Passing Arguments

- An **argument** is data passed **into** a method when it is called.

![Passing arguments to a method](screenshotOnly/passingArgument.png)

*Figure 1: Passing arguments to a method.*

---

## 2. Contents of Variables as Arguments

You can pass the **contents of a variable**, an **expression**, or a **method result** as an argument.


![Contents of variables as arguments](screenshotOnly/contentArgument.png)

*Figure 2: Passing variable contents and expressions as arguments.*

---

## 3. Named Arguments

In the method call you can specify **which parameter** receives each argument.

![Named arguments](screenshotOnly/namingArgument.png)

*Figure 3: Calling a method with named arguments.*

---

## 4. Default Parameters

A parameter can have a **default value** in the method header. If the caller does not provide that argument, the default is used.

> **Tip:** Parameters with default values must come **after** the parameters without defaults.

![Default parameter](screenshotOnly/defaultParameter.png)

*Figure 4: A method with a default parameter value.*

---

## 5. Passing Arguments by Reference (ref)

By default, a method receives a **copy** of the argument (pass by value), so the original variable does not change. With `ref`, the parameter becomes a **reference to the original variable**, so the method **can change it**.

- Write `ref` before the data type in the method header.
- Write `ref` before the argument in the call.

![Passing by reference](screenshotOnly/referenceArgument.png)

*Figure 5: Passing an argument by reference with `ref`.*

---

## 6. Output Parameters (out)

An **output parameter** is like a `ref` parameter, with two differences:

- The variable **does not need a value** before the call.
- The method **must assign a value** to it before the method ends.

![Output parameter](screenshotOnly/outParameter.png)

*Figure 6: Using an output parameter with `out`.*

---

## 7. Return Type

A **value-returning method** sends a value back to the code that called it. Instead of `void`, its header has a **data type**, and its body uses a `return` statement.

![Return type](screenshotOnly/ReturmType.png)

*Figure 7: A method with a return type.*

---

## 8. Summary

| Concept | Key point |
|---|---|
| **Argument** | Data passed into a method in the call |
| **Parameter** | Variable in the header that receives the argument |
| **Named argument** | `parameterName: value`; order does not matter |
| **Default parameter** | `decimal taxRate = 0.07m`; the argument becomes optional |
| **`ref`** | Method can change the caller's variable; it needs a value first |
| **`out`** | Method must assign a value; no initial value needed |
| **Return type** | Data type before the method name, used with `return` |