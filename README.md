# SOLID Principles & Design Patterns

A practical, hands-on collection of **SOLID principles** and classic **Design Patterns** implemented in **C# / .NET**.

This repository is designed for developers who want to move beyond theory and see clean, real-world examples of how these principles and patterns improve code quality, maintainability, and flexibility.

---

## 🎯 Goals of this Repository

- Understand the **why** behind each SOLID principle
- See **clear before/after** examples
- Learn the most useful Design Patterns with practical C# implementations
- Build intuition for when (and when **not**) to apply a pattern
- Serve as a quick reference while writing production code

---

## 📚 Table of Contents

### SOLID Principles
1. [Single Responsibility Principle (SRP)](#1-single-responsibility-principle-srp)
2. [Open/Closed Principle (OCP)](#2-openclosed-principle-ocp)
3. [Liskov Substitution Principle (LSP)](#3-liskov-substitution-principle-lsp)
4. [Interface Segregation Principle (ISP)](#4-interface-segregation-principle-isp)
5. [Dependency Inversion Principle (DIP)](#5-dependency-inversion-principle-dip)

### Creational Design Patterns
- [Singleton](#singleton)
- [Factory Method](#factory-method)
- [Abstract Factory](#abstract-factory)
- [Builder](#builder)
- [Prototype](#prototype)

### Structural Design Patterns
- [Adapter](#adapter)
- [Decorator](#decorator)
- [Facade](#facade)
- [Proxy](#proxy)
- [Composite](#composite)

### Behavioral Design Patterns
- [Strategy](#strategy)
- [Observer](#observer)
- [Command](#command)
- [Template Method](#template-method)
- [State](#state)
- [Mediator](#mediator)
- [Chain of Responsibility](#chain-of-responsibility)

---

## SOLID Principles

### 1. Single Responsibility Principle (SRP)

> A class should have only one reason to change.

**Bad example**: A class that handles both business logic and email sending.  
**Good example**: Separate `OrderService` and `EmailService`.

**Key idea**: High cohesion + low coupling.

---

### 2. Open/Closed Principle (OCP)

> Software entities should be open for extension, but closed for modification.

**Classic solution**: Use abstraction + polymorphism (or Strategy pattern).

Instead of modifying an existing class with new `if/else` or `switch`, introduce a new implementation of an interface.

---

### 3. Liskov Substitution Principle (LSP)

> Subtypes must be substitutable for their base types without altering the correctness of the program.

**Famous violation**: A `Square` class inheriting from `Rectangle` that breaks expectations about width/height.

**Rule of thumb**: If you need to check the concrete type (`is` / `as`), you probably violated LSP.

---

### 4. Interface Segregation Principle (ISP)

> Clients should not be forced to depend on interfaces they do not use.

Prefer many small, focused interfaces over one large "god" interface.

---

### 5. Dependency Inversion Principle (DIP)

> High-level modules should not depend on low-level modules. Both should depend on abstractions.

This is the foundation of Dependency Injection.

```csharp
// Bad
public class OrderService
{
    private readonly SqlServerRepository _repo = new();
}

// Good
public class OrderService
{
    private readonly IOrderRepository _repo;
    
    public OrderService(IOrderRepository repo)
    {
        _repo = repo;
    }
}
