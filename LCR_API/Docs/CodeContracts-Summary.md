# Code Contracts: summary and modern equivalents

**Source:** Joseph Albahari, "Code Contracts", chapter 13a, an online extra to *C# 7.0 in a Nutshell* ([PDF](https://www.albahari.com/nutshell/CodeContracts.pdf)).

**Short version:** the chapter's *idea*, Design by Contract, is still good practice. Its *tooling*, Microsoft Code Contracts, is not supported in .NET 5 or later, so do not use it in LCR_API. Sections 1 to 6 summarize the chapter. Sections 7 to 9 are not from the chapter: they translate it to .NET 10 and this project.

## Contents

1. [The idea](#1-the-idea)
2. [Preconditions](#2-preconditions)
3. [Postconditions](#3-postconditions)
4. [Assertions](#4-assertions)
5. [Object invariants](#5-object-invariants)
6. [How Code Contracts writes and enforces contracts](#6-how-code-contracts-writes-and-enforces-contracts)
7. [Tooling status today](#7-tooling-status-today)
8. [Modern equivalents](#8-modern-equivalents)
9. [Recommended rule for LCR_API](#9-recommended-rule-for-lcr_api)

## 1. The idea

A method and its caller have obligations to each other. The approach comes from the Eiffel language, which calls it Design by Contract.

| Term | Question it answers | Who is at fault if it fails |
|---|---|---|
| Precondition | What must be true before the method runs? | The caller |
| Postcondition | What does the method guarantee when it returns? | The method |
| Assertion | What must be true at this line? | The method |
| Object invariant | What is always true of a valid object? | The class |

The benefit is failing early: a bug shows up near its cause instead of three layers later.

The chapter's opening example (for reading only, do not copy this style):

```csharp
public static bool AddIfNotPresent<T>(IList<T> list, T item)
{
    Contract.Requires(list != null);              // precondition
    Contract.Requires(!list.IsReadOnly);          // precondition
    Contract.Ensures(list.Contains(item));        // postcondition

    if (list.Contains(item)) return false;
    list.Add(item);
    return true;
}
```

`Ensures` is written at the top but checked when the method exits.

## 2. Preconditions

- Declare them at the start of the method.
- The caller must be able to check them easily. They may only use members at least as accessible as the method itself.
- A failed precondition always means **a bug in the caller**.

**The most useful rule in the chapter:** if a failure can happen without a bug, it is not a precondition. Throw an exception the caller can catch.

| Situation | Treat it as |
|---|---|
| `null` passed to `Parse` | Precondition: the caller has a bug |
| Badly formed text passed to `Parse` | `FormatException`: the text may come from a user |
| File missing in `ReadAllText` | Exception: the file can vanish between the check and the call |

The three forms:

- `Contract.Requires(condition)`: the basic form.
- `Contract.Requires<TException>(condition)`: throws the exception type you choose (when `/throwonfailure` is on, see section 6).
- `Contract.EndContractBlock()`: makes existing `if (...) throw` checks count as preconditions.

**Inheritance:** an override cannot add preconditions. Code that calls through the base type could not know about them.

## 3. Postconditions

- `Contract.Ensures(condition)` is checked at every normal exit, but not when an unhandled exception leaves the method.
- They may use private state, because the method is responsible for them. Avoid that on virtual methods.
- An override cannot remove the base method's postconditions, but it can add new ones.

| Helper | Use |
|---|---|
| `Contract.Result<T>()` | The return value |
| `Contract.ValueAtReturn(out x)` | The final value of an `out` or `ref` parameter |
| `Contract.OldValue(x)` | The value at the start, before the method changed it |
| `Contract.EnsuresOnThrow<TException>(...)` | What holds when that exception is thrown |

**Threading:** a postcondition may run after a lock is released, when another thread may already have changed the state. Use an assertion inside the lock instead.

## 4. Assertions

- `Contract.Assert(condition)` checks a fact in the middle of a method.
- `Contract.Assume(condition)` does the same at run time, but tells the static checker to accept the fact without proof.

## 5. Object invariants

A method marked `[ContractInvariantMethod]` lists the conditions that every valid object meets. It runs after each public member, but not after private ones.

```csharp
[ContractInvariantMethod]
private void ObjectInvariant()
{
    Contract.Invariant(_x >= 0);
    Contract.Invariant(_y >= _x);
}
```

An invariant **detects** a bad state; it does not prevent one.

## 6. How Code Contracts writes and enforces contracts

**Writing.** Contracts are static calls on the `Contract` class. Three supporting rules:

- **Purity:** a method called inside a condition must have no side effects. Mark it `[Pure]`. Build settings can remove the check, so the program must behave the same without it.
- **Interfaces:** a companion class (`[ContractClass]` and `[ContractClassFor]`) holds the conditions for an interface.
- **Safe conditions:** a condition can itself throw. Use `string.IsNullOrEmpty(s)`, not `s.Length > 0`, when `s` may be null.

**Enforcing.** The compiler alone does not enforce contracts. It takes separate tools:

- **Binary rewriter (`ccrewrite`)** edits the compiled assembly. It moves postconditions to the exits and copies contracts into overrides and implementations.
- **Static checker (`cccheck`)** looks for violations without running the code. Baselines and suppressions let you adopt it gradually.
- **`CONTRACTS_FULL`** is the build symbol that keeps most contract calls. Without it, they are compiled out.

`/level` sets how much is checked:

| Level | Checks |
|---|---|
| 0 None | Nothing |
| 1 ReleaseRequires | Only `Requires<TException>` |
| 2 Preconditions | Level 1 and all other preconditions |
| 3 Pre and Post | Level 2 and postconditions |
| 4 Full | Level 3, invariants and assertions |

**When a contract fails,** you get a dialog by default, or a `ContractException` with `/throwonfailure`. The `ContractFailed` event lets you log it first.

**Not for security:** the chapter warns against using contracts for security checks, because a `ContractFailed` handler can suppress a failure.

**Release builds:** full checking suits Debug. For a library's Release build, the chapter suggests keeping the preconditions on public members, at low cost.

## 7. Tooling status today

**Do not use Microsoft Code Contracts in this project.**

- Microsoft Learn says: "Code contracts aren't supported in .NET 5+ (including .NET Core versions)." It suggests nullable reference types ([source](https://learn.microsoft.com/en-us/dotnet/framework/debug-trace-profile/code-contracts)).
- The [CodeContracts repository](https://github.com/microsoft/CodeContracts), home of the rewriter and static checker, was archived on July 15, 2023.
- **The trap:** the `Contract` class still exists in .NET 10, so contract code compiles. But without the `CONTRACTS_FULL` symbol most of its checks are compiled out, and Microsoft Learn says you need the rewriter to enforce contracts at run time ([source](https://learn.microsoft.com/dotnet/api/system.diagnostics.contracts.contract)). `Contract.Ensures` in this project would look like protection and do nothing.

## 8. Modern equivalents

| Chapter | .NET 10 | Notes |
|---|---|---|
| `Requires(x != null)` | Nullable reference types and `ArgumentNullException.ThrowIfNull(x)` | Compiler warning and run-time check |
| `Requires(text != "")` | `ArgumentException.ThrowIfNullOrWhiteSpace(text)` | Also rejects null and blanks |
| `Requires(n >= 0)` | `ArgumentOutOfRangeException.ThrowIfNegative(n)` | Also `ThrowIfZero`, `ThrowIfLessThan`, `ThrowIfGreaterThan` and others |
| `Ensures(...)` | Precise return types, `Result<T>`, unit tests | No built-in replacement |
| `Assert`, `Assume` | `Debug.Assert(...)` | Removed from Release builds |
| `Invariant(...)` | Constructor checks, `required`, `init`, private setters | Makes a bad state hard to create |
| Static checker | Nullable analysis and .NET analyzers | Covers much less than `cccheck` |

### Guard clauses

Checks at the top of a method that stop bad calls immediately. `ToPagedResultAsync` in `LCR_Application` documents "the query must already be ordered" but does not check its numbers. With guards it would start like this (a suggestion, not a change that was made):

```csharp
ArgumentNullException.ThrowIfNull(query);
ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, MaxPageSize);
```

`GetProfileList.Validator` already checks these values for HTTP callers. The guards would protect against other code calling the method directly.

### `Debug.Assert`

Use it for facts only your own code can break. It disappears in Release, so never validate client input with it, and never put needed work inside it:

```csharp
Debug.Assert(items.Count <= pageSize, "A page never holds more than pageSize items.");
Debug.Assert(queue.TryDequeue(out _));   // Wrong: in Release nothing is dequeued
```

### Nullable reference types

`string` promises "never null" and `string?` says "may be null". This is a contract the compiler checks, and it is already on in every project here. It has no effect at run time, so JSON, reflection or `!` can still let a null through.

### The Result pattern

`Result<T>` makes failure part of the method's return type, so the caller can see it. It fits the chapter's main rule well:

| Failure | Example | Response |
|---|---|---|
| Expected, no bug | Bad email, missing profile, duplicate name | Return an `Error`; the API answers 4xx |
| A bug in our code | A null dependency, page size -5 passed internally | Throw; the API answers 500 and it is logged |

### Where LCR_API already does this

| Contract | In the code |
|---|---|
| Precondition on client input | The `Validator` in each use case, run before its handler |
| Postcondition | Handlers return `Result` or `Result<T>` |
| Invariant | The `Result` constructor rejects a success with an error, and a failure without one |
| Invariant | `Address` uses `required` and `init` |
| Precondition on configuration | Options classes with `ValidateOnStart()`: a bad setting stops start-up |

The gap is guard clauses: a search of the solution found no `ThrowIf...` helpers and no `Debug.Assert`.

## 9. Recommended rule for LCR_API

Copy this into the project instructions as rule 5:

```text
Follow Design by Contract:
- Preconditions: validate client input in each slice's FluentValidation Validator. In public methods called by our own code, guard arguments first with ArgumentNullException.ThrowIfNull and the ArgumentOutOfRangeException.ThrowIf... helpers.
- Postconditions: handlers return Result<T>. Expected failures are an Error; exceptions mean bugs. State guarantees in XML comments (<returns>, <exception>) and test them.
- Invariants: constructors, required and init members keep objects valid. Options classes validate with ValidateOnStart.
- Internal assumptions: use Debug.Assert, without side effects and never for client input.
- Do not use System.Diagnostics.Contracts; its tooling is unsupported in modern .NET.
```
