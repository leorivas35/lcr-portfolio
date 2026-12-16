# TypeScript Documentation

## Table of Contents

1. [Data Types](#data-types)
    1. [`unknown` vs `any`](#unknown-vs-any)
2. [TypeScript Narrowing](#typescript-narrowing)
    1. [`typeof` checks](#typeof-checks)
    2. [Truthiness checks](#truthiness-checks)
    3. [Equality checks](#equality-checks)
    4. [`in` checks](#in-checks)
    5. [`instanceof` checks](#instanceof-checks)
    6. [Discriminated unions](#discriminated-unions)
    7. [Control-flow analysis](#control-flow-analysis)
    8. [User-defined type predicates](#user-defined-type-predicates)
    9. [Exhaustiveness with `never`](#exhaustiveness-with-never)
    10. [Narrowing and runtime validation](#narrowing-and-runtime-validation)
3. [Assertion functions](#assertion-functions)
4. [interface vs type](#interface-vs-type)
    1. [The Short Answer](#the-short-answer)
    2. [When to Use interface](#when-to-use-interface)
    3. [When to Use type](#when-to-use-type)
    4. [Gotchas](#gotchas)
    5. [Angular Tie-in](#angular-tie-in)
    6. [Quick Comparison Table](#quick-comparison-table)
    7. [interface vs type References](#interface-vs-type-references)
5. [TypeScript for Angular Development](#typescript-for-angular-development)
    1. [Why TypeScript Matters in Angular](#why-typescript-matters-in-angular)
    2. [Strict Compiler Settings (tsconfig)](#strict-compiler-settings-tsconfig)
    3. [Typing Models, DTOs and Enums](#typing-models-dtos-and-enums)
    4. [Generics in Services, Utilities and Components](#generics-in-services-utilities-and-components)
    5. [Utility Types](#utility-types)
    6. [Narrowing in Angular: Type Guards and UI State](#narrowing-in-angular-type-guards-and-ui-state)
    7. [Handling null and undefined](#handling-null-and-undefined)
    8. [Typed Signal APIs: input, output, model, viewChild](#typed-signal-apis-input-output-model-viewchild)
    9. [Typed Dependency Injection (inject and InjectionToken)](#typed-dependency-injection-inject-and-injectiontoken)
    10. [Typed HTTP: HttpClient and httpResource](#typed-http-httpclient-and-httpresource)
    11. [Typed Reactive Forms](#typed-reactive-forms)
    12. [Typing Signals, computed and RxJS](#typing-signals-computed-and-rxjs)
    13. [async/await vs Observables](#asyncawait-vs-observables)
    14. [unknown vs any in Angular: JSON and catch errors](#unknown-vs-any-in-angular-json-and-catch-errors)
    15. [satisfies, as const and readonly](#satisfies-as-const-and-readonly)
    16. [Path Aliases and Barrel Files](#path-aliases-and-barrel-files)
    17. [Common TypeScript Mistakes in Angular](#common-typescript-mistakes-in-angular)
    18. [TypeScript Best Practices Checklist](#typescript-best-practices-checklist)
    19. [TypeScript for Angular References](#typescript-for-angular-references)

## Data Types

### `unknown` vs `any`
Both `unknown` and `any` can hold values of any type, but they differ in how safely you can use those values:

- **`unknown`** is the safe counterpart of `any`. You can assign any value to it, but TypeScript requires you to narrow or assert its type before using it.
- **`any`** disables type checking for that value. You can access properties or call it without checks, which can hide errors.

```ts
let safe: unknown = "hello";
safe.toUpperCase(); // Error: narrow the type first

if (typeof safe === "string") {
  safe.toUpperCase(); // OK: safe is string here
}

let unchecked: any = "hello";
unchecked.toUpperCase(); // Allowed, but unsafe
unchecked.notARealMethod(); // Also allowed; may fail at runtime
```

Prefer `unknown` for values whose type you don’t yet know, such as data from an API or `JSON.parse`. Use `any` only when you intentionally want to opt out of type checking.

[⬆ Back to top](#table-of-contents)

## TypeScript Narrowing

TypeScript narrowing is the process of refining a value's declared type as the
program checks it. Within a branch where a check succeeds, TypeScript uses the
more specific type to validate operations and provide better editor support.
Narrowing affects static type checking; it does not convert or validate values
at runtime.

[⬆ Back to top](#table-of-contents)

### `typeof` checks

Use JavaScript's `typeof` operator to distinguish primitive types:

```ts
function format(value: string | number) {
  if (typeof value === "string") {
    return value.toUpperCase(); // value is string
  }

  return value.toFixed(2); // value is number
}
```

`typeof` returns strings such as `"string"`, `"number"`, `"boolean"`,
`"bigint"`, `"symbol"`, `"undefined"`, `"object"`, and `"function"`. Note that
`typeof null` is `"object"`, so a null check may be needed as well.

[⬆ Back to top](#table-of-contents)

### Truthiness checks

Conditions such as `if (value)` remove falsy possibilities from a union:

```ts
function printLength(value: string | null) {
  if (value) {
    console.log(value.length); // value is string
  }
}
```

Be aware that truthiness also excludes valid values such as `0`, `""`, and
`false`. When those values must be retained, use an explicit check such as
`value !== undefined` or `value !== null`.

[⬆ Back to top](#table-of-contents)

### Equality checks

Comparing values can narrow their types, including when both sides share a
literal type:

```ts
function describe(x: string | number, y: string | boolean) {
  if (x === y) {
    // Both x and y are string in this branch.
    return x.toUpperCase();
  }
}
```

Checks against `null` or `undefined` are also useful for excluding those
members from a union.

[⬆ Back to top](#table-of-contents)

### `in` checks

The `in` operator tests whether a property exists and can distinguish object
types with different properties:

```ts
type Fish = { swim: () => void };
type Bird = { fly: () => void };

function move(animal: Fish | Bird) {
  if ("swim" in animal) {
    animal.swim(); // animal is Fish
  } else {
    animal.fly(); // animal is Bird
  }
}
```

The property must be accessible on the narrowed type; optional properties can
still appear in either branch.

[⬆ Back to top](#table-of-contents)

### `instanceof` checks

For class instances, `instanceof` narrows to the matching class:

```ts
function logDate(value: Date | string) {
  if (value instanceof Date) {
    console.log(value.toISOString()); // value is Date
  } else {
    console.log(value.toUpperCase()); // value is string
  }
}
```

[⬆ Back to top](#table-of-contents)

### Discriminated unions

A shared literal property, called a discriminant, makes related object variants
straightforward to narrow:

```ts
type Shape =
  | { kind: "circle"; radius: number }
  | { kind: "rectangle"; width: number; height: number };

function area(shape: Shape): number {
  switch (shape.kind) {
    case "circle":
      return Math.PI * shape.radius ** 2;
    case "rectangle":
      return shape.width * shape.height;
  }
}
```

Each `case` narrows `shape` to the corresponding variant. This pattern is
especially useful for modeling state, events, and API results.

[⬆ Back to top](#table-of-contents)

### Control-flow analysis

TypeScript follows control flow through branches, early returns, and
assignments. For example, returning from a null-check branch leaves a
non-null value afterward:

```ts
function getName(user: { name: string } | null) {
  if (user === null) {
    return "Anonymous";
  }

  return user.name; // user is non-null here
}
```

The compiler can also update its understanding after assignments. A narrowed
variable may widen again if a later assignment gives it a different union
member.

[⬆ Back to top](#table-of-contents)

### User-defined type predicates

When built-in checks are not enough, a predicate function can communicate a
narrowing rule. Its return type has the form `parameterName is Type`:

```ts
type Fish = { swim: () => void };
type Bird = { fly: () => void };

function isFish(animal: Fish | Bird): animal is Fish {
  return "swim" in animal;
}

function move(animal: Fish | Bird) {
  if (isFish(animal)) {
    animal.swim(); // animal is Fish
  } else {
    animal.fly(); // animal is Bird
  }
}
```

The predicate is a promise made by the function's implementation: TypeScript
checks how callers use the predicate, but does not prove that its runtime test
is correct.

[⬆ Back to top](#table-of-contents)

### Exhaustiveness with `never`

For a discriminated union, assign the remaining value to `never` to have the
compiler flag unhandled variants when the union grows:

```ts
type Result =
  | { status: "success"; value: string }
  | { status: "error"; message: string };

function assertNever(value: never): never {
  throw new Error(`Unhandled value: ${value}`);
}

function render(result: Result): string {
  switch (result.status) {
    case "success":
      return result.value;
    case "error":
      return result.message;
    default:
      return assertNever(result);
  }
}
```

If another `Result` variant is added without a corresponding branch, the
argument to `assertNever` is no longer `never`, producing a type error.

[⬆ Back to top](#table-of-contents)

### Narrowing and runtime validation

Type annotations and narrowing checks do not validate untrusted data. For
example, data parsed from JSON should be checked at runtime before being treated
as a particular application type. Use real checks or a runtime validation
library; a type assertion such as `value as Shape` only changes what the
compiler assumes.

[⬆ Back to top](#table-of-contents)

---
---

## Assertion functions
[Assertion functions in TypeScript 3.7](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-3-7.html#assertion-functions)

An assertion function is a function that throws an error if a condition is not met. Its return type is `asserts condition`, which tells TypeScript that the condition is true after the function returns:

```ts
function assertIsString(value: unknown): asserts value is string {
  if (typeof value !== "string") {
    throw new Error("Not a string");
  }
}

function greet(value: unknown) {
  assertIsString(value);
  // TypeScript knows `value` is a string here
  console.log(`Hello, ${value.toUpperCase()}`);
}
```

A function call is analyzed as an assertion call or never-returning call when:

1. The call occurs as a top-level expression statement
2. The call specifies a single identifier or a dotted sequence of identifiers for the function name
3. Each identifier in the function name references an entity with an explicit type
4. The function name resolves to a function type with an `asserts` return type or an explicit `never` return type annotation

An entity is considered to have an explicit type when it is declared as:

- A function, method, class, or namespace
- A variable, parameter, or property with an explicit type annotation

> **Note:** This rule exists so that control flow analysis of potential assertion calls doesn't circularly trigger further analysis.

[⬆ Back to top](#table-of-contents)

---

## interface vs type

### The Short Answer
Use `interface` for **object shapes** (API models, DTOs, component contracts, service APIs). Use `type` for everything an interface **can't express**: unions, literals, tuples, function signatures, and mapped/conditional/utility types.

The most important rule is **consistency**: pick this convention once for the codebase (and enforce it with a lint rule such as `@typescript-eslint/consistent-type-definitions`) so nobody debates it in code review.

### When to Use interface
Reach for `interface` when:
- **You're describing an object shape.** Error messages and editor hovers show the interface name (`Invoice`) instead of an expanded blob of properties.
- **You need inheritance.** `extends` is checked once and cached by the compiler, so it's cheaper and gives clearer errors than `&` intersections.
- **A class will implement it.** `implements` reads naturally and documents the contract.
- **You need declaration merging.** Re-declaring an interface augments it, which is how you extend library types.

```ts
// invoice.model.ts
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface Invoice {
  id: string;
  paymentId: string;
  total: number;
}

// Inheritance with extends
export interface PaidInvoice extends Invoice {
  paidAt: Date;
}

// A contract a class implements
export interface InvoiceReader {
  getById(id: string): Observable<Invoice>;
  getPaid(): Observable<PaidInvoice[]>;
}

@Injectable({ providedIn: 'root' })
export class InvoiceService implements InvoiceReader {
  private readonly http = inject(HttpClient);

  getById(id: string): Observable<Invoice> {
    return this.http.get<Invoice>(`/api/invoices/${id}`);
  }

  getPaid(): Observable<PaidInvoice[]> {
    return this.http.get<PaidInvoice[]>('/api/invoices?status=paid');
  }
}
```

Declaration merging, used to augment a library type:

```ts
// global.d.ts: adds a property to the built-in Window interface
declare global {
  interface Window {
    appConfig: { apiUrl: string };
  }
}
export {};
```

[⬆ Back to top](#table-of-contents)

### When to Use type
Reach for `type` when the thing you're describing **isn't a plain object shape**:

```ts
// 1. Unions of literals
export type InvoiceStatus = 'draft' | 'paid' | 'void';

// 2. Tuples and primitive aliases
export type Coordinates = [lat: number, lng: number];
export type InvoiceId = string;

// 3. Mapped, conditional and utility types
export type InvoiceDraft = Partial<Omit<Invoice, 'id'>>;
export type ReadonlyInvoice = Readonly<Invoice>;

// 4. Function signatures
export type Predicate<T> = (item: T) => boolean;
const isLarge: Predicate<Invoice> = inv => inv.total > 10_000;

// 5. Discriminated unions
export type Result<T> =
  | { ok: true; value: T }
  | { ok: false; error: string };
```

Discriminated unions are where `type` really shines, because TypeScript narrows on the shared `ok` field:

```ts
function describe(result: Result<Invoice>): string {
  if (result.ok) {
    return `Invoice ${result.value.id}`; // result.value is available here
  }
  return `Failed: ${result.error}`;      // result.error is available here
}
```

[⬆ Back to top](#table-of-contents)

### Gotchas
- **"type can't be extended" is outdated.** Both can be extended (`extends` vs `&`), and a class can `implements` either one, as long as the type is an object shape (not a union).

  ```ts
  type Base = { id: string };
  type WithTotal = Base & { total: number }; // extension via intersection

  class Row implements WithTotal {           // implementing a type alias works
    id = '1';
    total = 0;
  }
  ```

- **Interfaces merge silently.** Declaring the same interface name twice in one scope merges them instead of erroring, which can hide an accidental duplicate. A duplicate `type` name is a compile error.

  ```ts
  interface Invoice { id: string; }
  interface Invoice { total: number; } // no error: Invoice now has id AND total
  ```

- **Conflicting members behave differently.** `interface B extends A` errors when a property is incompatible; `type B = A & {...}` quietly produces `never` for that property, which surfaces as a confusing error later.
- **Only `type` can express unions, tuples and mapped types.** If you need one of those, the decision is made for you.

[⬆ Back to top](#table-of-contents)

### Angular Tie-in
In a typical Angular feature, both show up side by side:

```ts
// invoice-card.component.ts
import { Component, computed, input, output } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { Invoice, InvoiceStatus } from '@shared/models/invoice.model';

@Component({
  selector: 'app-invoice-card',
  template: `
    <h3>{{ invoice().id }}</h3>
    <p>{{ invoice().total | currency }}</p>
    @if (isPaid()) {
      <span class="badge">Paid</span>
    }
    <button (click)="saveDraft.emit({ total: invoice().total })">Save draft</button>
  `,
  imports: [CurrencyPipe]
})
export class InvoiceCardComponent {
  invoice = input.required<Invoice>();          // interface: API model
  status = input<InvoiceStatus>('draft');        // type: union of literals
  saveDraft = output<Partial<Invoice>>();        // type helper: Partial<Invoice>

  isPaid = computed(() => this.status() === 'paid');
}
```

Rule of thumb for Angular code:
- **interface**: HTTP response models, request DTOs, `input<Invoice>()` contracts, service contracts a class implements.
- **type**: status/variant unions (`InvoiceStatus`, `'primary' | 'secondary'`), form value helpers (`Partial<Invoice>`), callback signatures, and `Result<T>`-style API wrappers.

[⬆ Back to top](#table-of-contents)

### Quick Comparison Table

| Capability | `interface` | `type` |
|---|---|---|
| Describe an object shape | ✅ (preferred) | ✅ |
| Extend another shape | ✅ `extends` (faster, clearer errors) | ✅ `&` intersection |
| `implements` in a class | ✅ | ✅ (object shapes only) |
| Declaration merging | ✅ | ❌ (duplicate name errors) |
| Unions / literal types | ❌ | ✅ |
| Tuples / primitive aliases | ❌ | ✅ |
| Mapped / conditional / utility types | ❌ | ✅ |
| Function signatures | ⚠️ possible (call signature), but awkward | ✅ (preferred) |
| Name shown in errors and hovers | ✅ always | ⚠️ sometimes expanded |

### interface vs type References
- TypeScript Handbook, Object Types: https://www.typescriptlang.org/docs/handbook/2/objects.html
- Differences between type aliases and interfaces: https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#differences-between-type-aliases-and-interfaces
- Declaration merging: https://www.typescriptlang.org/docs/handbook/declaration-merging.html
- Angular signal inputs: https://angular.dev/guide/components/inputs

[⬆ Back to top](#table-of-contents)


---

## TypeScript for Angular Development
> A practical tour of the TypeScript features you use every day in Angular. For the `interface` vs `type` decision, see [interface vs type](#interface-vs-type); this section builds on it and does not repeat it. Core narrowing techniques are covered in [TypeScript Narrowing](#typescript-narrowing) and `unknown` basics in [`unknown` vs `any`](#unknown-vs-any); the subsections below link to them and focus on the Angular side.
>
> Versions: Angular 22 requires **TypeScript 6**, which turned `strict` on by default and deprecated `baseUrl` in `tsconfig.json`. The examples below assume both.

### Why TypeScript Matters in Angular
Angular isn't just *written* in TypeScript, it *relies* on it:
- **The template compiler type-checks your HTML.** With `strictTemplates`, a typo like `{{ invoice().totl }}` is a build error, not a blank cell in production.
- **Dependency injection is type-driven.** `inject(InvoiceService)` returns an `InvoiceService`; `inject(APP_CONFIG)` returns whatever the `InjectionToken<T>` says.
- **Signal APIs are generic.** `input<Invoice>()`, `signal<Invoice[]>([])`, and `httpResource<Invoice>()` carry their types all the way into the template.

The mindset shift for a mid-level engineer: **types are a design tool, not paperwork.** If you model the data correctly, the compiler finds whole categories of bugs for you.

[⬆ Back to top](#table-of-contents)

### Strict Compiler Settings (tsconfig)
New CLI projects already enable most of these. Know what each one buys you, and add the opt-in ones on purpose.

```jsonc
// tsconfig.json
{
  "compilerOptions": {
    "strict": true,                          // default in TS 6; includes strictNullChecks, noImplicitAny, strictPropertyInitialization...
    "noImplicitOverride": true,              // must write `override` when overriding a base-class member
    "noPropertyAccessFromIndexSignature": true, // forces obj['key'] for dynamic keys, obj.key for known ones
    "noImplicitReturns": true,               // every code path must return
    "noFallthroughCasesInSwitch": true,
    "noUncheckedIndexedAccess": true,        // opt-in: arr[0] is T | undefined (see "Handling null and undefined")
    "paths": {                               // TS 6: no baseUrl, put the folder in each entry
      "@core/*": ["./src/app/core/*"],
      "@shared/*": ["./src/app/shared/*"],
      "@features/*": ["./src/app/features/*"]
    }
  },
  "angularCompilerOptions": {
    "strictTemplates": true,                 // full type-checking of templates
    "strictInjectionParameters": true,       // error when a constructor parameter can't be injected
    "strictInputAccessModifiers": true,      // respects private/readonly on inputs in templates
    "typeCheckHostBindings": true            // type-checks the `host: {}` bindings too
  }
}
```

What `strictTemplates` catches:

```html
<!-- invoice-card.component.html -->
<app-invoice-card [invoice]="selectedId" />   <!-- ❌ Type 'string' is not assignable to type 'Invoice' -->
{{ invoice().customer.nmae }}                 <!-- ❌ Property 'nmae' does not exist -->
```

> Tip: if you inherit an old project with `strict: false`, don't flip everything at once. Turn on `strictNullChecks` first (it finds the most real bugs), fix, then enable the rest one by one.

[⬆ Back to top](#table-of-contents)

### Typing Models, DTOs and Enums
**Separate what the API sends (DTO) from what your app uses (model).** The API speaks JSON, so dates are strings and numbers may be strings; your components deserve real types.

```ts
// @shared/models/invoice.model.ts
export const INVOICE_STATUSES = ['draft', 'sent', 'paid', 'void'] as const;
export type InvoiceStatus = (typeof INVOICE_STATUSES)[number]; // 'draft' | 'sent' | 'paid' | 'void'

// What the backend returns (raw JSON)
export interface InvoiceDto {
  id: string;
  paymentId: string;
  customerName: string;
  total: number;
  status: InvoiceStatus;
  issuedAt: string;        // ISO string over the wire
  paidAt: string | null;
}

// What the app works with
export interface Invoice {
  readonly id: string;
  paymentId: string;
  customerName: string;
  total: number;
  status: InvoiceStatus;
  issuedAt: Date;
  paidAt: Date | null;
}

// One place to convert: easy to test, easy to change when the API changes
export function toInvoice(dto: InvoiceDto): Invoice {
  return {
    ...dto,
    issuedAt: new Date(dto.issuedAt),
    paidAt: dto.paidAt ? new Date(dto.paidAt) : null,
  };
}
```

**Enums vs union literals.** Prefer union literals (or an `as const` array/object like `INVOICE_STATUSES` above):

```ts
// ❌ enum: emits runtime code, numeric enums accept any number, and it's banned by `erasableSyntaxOnly`
export enum InvoiceStatusEnum { Draft, Sent, Paid, Void }
const s: InvoiceStatusEnum = 42;           // compiles with numeric enums!

// ✅ union literal: zero runtime cost, matches the JSON as-is, great autocompletion
export type InvoiceStatus = 'draft' | 'sent' | 'paid' | 'void';

// ✅ need the values at runtime too (dropdowns, validation)? Use an `as const` array
protected readonly statuses = INVOICE_STATUSES;   // readonly ['draft', 'sent', 'paid', 'void']
```

```html
<select>
  @for (status of statuses; track status) { <option [value]="status">{{ status }}</option> }
</select>
```

[⬆ Back to top](#table-of-contents)

### Generics in Services, Utilities and Components
Generics let you write code once and keep full type safety for every caller.

**Generic utility functions:**

```ts
// @shared/utils/group-by.ts
export function groupBy<T, K extends PropertyKey>(items: readonly T[], keyFn: (item: T) => K): Partial<Record<K, T[]>> {
  return items.reduce((acc, item) => {
    const key = keyFn(item);
    (acc[key] ??= []).push(item);
    return acc;
  }, {} as Partial<Record<K, T[]>>);
}

const byStatus = groupBy(invoices, inv => inv.status);
// byStatus.paid is Invoice[] | undefined (Partial, because a status may have no invoices)
// byStatus.foo is a compile error: 'foo' is not an InvoiceStatus
```

**Generic base service** (the constraint `T extends { id: string }` guarantees every entity has an `id`):

```ts
// @core/http/crud.service.ts
import { HttpClient } from '@angular/common/http';
import { inject } from '@angular/core';
import { Observable } from 'rxjs';

export abstract class CrudService<T extends { id: string }, TCreate = Omit<T, 'id'>> {
  protected readonly http = inject(HttpClient);
  protected abstract readonly baseUrl: string;

  getAll(): Observable<T[]> {
    return this.http.get<T[]>(this.baseUrl);
  }
  getById(id: T['id']): Observable<T> {
    return this.http.get<T>(`${this.baseUrl}/${id}`);
  }
  create(body: TCreate): Observable<T> {
    return this.http.post<T>(this.baseUrl, body);
  }
}

// features/invoices/data/invoice-crud.service.ts
@Injectable({ providedIn: 'root' })
export class InvoiceCrudService extends CrudService<InvoiceDto> {
  protected override readonly baseUrl = '/api/invoices'; // `override` required by noImplicitOverride
}
```

> Use a generic base service only when the endpoints really are uniform. Forcing different APIs into one base class is a common over-abstraction; composition (small helper functions) often ages better.

**Generic components.** Angular infers `T` from the bound input, so one table component works for invoices, customers, anything:

```ts
// @shared/ui/data-table/data-table.component.ts
import { Component, input, output } from '@angular/core';

export interface Column<T> {
  key: keyof T & string;    // only real property names of T are allowed
  label: string;
}

@Component({
  selector: 'app-data-table',
  template: `
    <table>
      <tr>
        @for (col of columns(); track col.key) { <th>{{ col.label }}</th> }
      </tr>
      @for (row of rows(); track rowId()(row)) {
        <tr (click)="rowClick.emit(row)">
          @for (col of columns(); track col.key) { <td>{{ row[col.key] }}</td> }
        </tr>
      }
    </table>
  `,
})
export class DataTableComponent<T> {
  rows = input.required<readonly T[]>();
  columns = input.required<Column<T>[]>();
  rowId = input.required<(row: T) => string>();
  rowClick = output<T>();
}
```

```ts
// invoice-list.component.ts (parent)
protected readonly columns: Column<Invoice>[] = [
  { key: 'paymentId', label: 'Payment' },
  { key: 'total', label: 'Total' },
  // { key: 'totl', label: 'Oops' }   ❌ compile error
];
protected readonly invoiceId = (inv: Invoice) => inv.id;
protected open(invoice: Invoice) { /* invoice is typed as Invoice, inferred from [rows] */ }
```

```html
<app-data-table [rows]="invoices()" [columns]="columns" [rowId]="invoiceId" (rowClick)="open($event)" />
```

[⬆ Back to top](#table-of-contents)

### Utility Types
Built-in helpers that derive new types from existing ones, so you have **one source of truth**.

| Utility | What it does | Invoice example |
|---|---|---|
| `Partial<T>` | all properties optional | `Partial<Invoice>` for a patch payload |
| `Required<T>` | all properties required | `Required<InvoiceFilters>` after defaults are applied |
| `Pick<T, K>` | keep only `K` | `Pick<Invoice, 'id' \| 'total'>` for a summary row |
| `Omit<T, K>` | remove `K` | `Omit<Invoice, 'id'>` for a create request |
| `Readonly<T>` | all properties `readonly` | `Readonly<Invoice>` for state you must not mutate |
| `Record<K, V>` | object with keys `K` and values `V` | `Record<InvoiceStatus, string>` for labels |
| `ReturnType<F>` | return type of a function | `ReturnType<typeof toInvoice>` |
| `Awaited<T>` | unwraps a Promise | `Awaited<ReturnType<typeof loadInvoice>>` |
| `NonNullable<T>` | removes `null \| undefined` | `NonNullable<Invoice['paidAt']>` is `Date` |
| `Parameters<F>` | tuple of parameter types | `Parameters<typeof groupBy>` |

```ts
// Request types derived from the model: rename a field once, every type follows
export type CreateInvoiceRequest = Omit<InvoiceDto, 'id' | 'status' | 'paidAt'>;
export type UpdateInvoiceRequest = Pick<InvoiceDto, 'id'> & Partial<CreateInvoiceRequest>;

// Record with a union key is EXHAUSTIVE: add 'overdue' to InvoiceStatus and this errors until you add a label
export const STATUS_LABELS: Record<InvoiceStatus, string> = {
  draft: 'Draft',
  sent: 'Sent',
  paid: 'Paid',
  void: 'Voided',
};
```

[⬆ Back to top](#table-of-contents)

### Narrowing in Angular: Type Guards and UI State
The narrowing basics (`typeof`, `instanceof`, `in`, discriminated unions, `never` exhaustiveness) are covered in [TypeScript Narrowing](#typescript-narrowing). This subsection shows how they pay off in Angular code.

**Custom type guards** (`x is T`, see [User-defined type predicates](#user-defined-type-predicates)) package a check so you can reuse it, including in RxJS `filter` and `Array.filter`:

```ts
export interface PaidInvoice extends Invoice { status: 'paid'; paidAt: Date; }

export function isPaid(inv: Invoice): inv is PaidInvoice {
  return inv.status === 'paid' && inv.paidAt !== null;
}

const paid = invoices.filter(isPaid);  // PaidInvoice[], so paid[0].paidAt is Date, not Date | null
```

**Discriminated unions** ([basics](#discriminated-unions)) model UI state far better than a bag of booleans (`isLoading`, `hasError`, `data?`) that can contradict each other:

```ts
export type InvoiceState =
  | { status: 'idle' }
  | { status: 'loading' }
  | { status: 'loaded'; invoice: Invoice }
  | { status: 'error'; message: string };

export function title(state: InvoiceState): string {
  switch (state.status) {
    case 'idle':    return 'Select an invoice';
    case 'loading': return 'Loading…';
    case 'loaded':  return `Invoice ${state.invoice.paymentId}`; // invoice exists only here
    case 'error':   return state.message;
    default: {
      const unreachable: never = state;   // exhaustiveness check (see "Exhaustiveness with never"): a new status breaks the build here
      return unreachable;
    }
  }
}
```

In templates, capture the signal once with `@let` so the template type checker can narrow it:

```html
@let s = state();
@switch (s.status) {
  @case ('loading') { <app-spinner /> }
  @case ('loaded')  { <app-invoice-card [invoice]="s.invoice" /> }
  @case ('error')   { <p class="error">{{ s.message }}</p> }
}
```

[⬆ Back to top](#table-of-contents)

### Handling null and undefined
With `strictNullChecks` on, `null` and `undefined` are not silently allowed. Use the right tool:

```ts
// Assume a view model with optional data: { customer?: { address?: { city: string } }; discount?: number | null; notes?: string | null }
const city = invoice.customer?.address?.city;      // ?. optional chaining: undefined if any link is missing
const discount = invoice.discount ?? 0;            // ?? only replaces null/undefined
const discountBad = invoice.discount || 10;        // ❌ || also replaces 0, so a real 0% discount becomes 10
invoice.notes ??= '';                              // assign only if null/undefined
```

**The non-null assertion `!` is a promise you make to the compiler, not a check.** If you're wrong, it crashes at runtime.

```ts
// ❌ Lies to the compiler
const first = this.invoices().find(i => i.id === id)!;
first.total;  // TypeError at runtime if not found

// ✅ Handle the missing case explicitly
const found = this.invoices().find(i => i.id === id);
if (!found) {
  throw new Error(`Invoice ${id} not found`);   // or return, or show a message
}
found.total;  // narrowed to Invoice
```

With `noUncheckedIndexedAccess`, indexing is honest about missing elements:

```ts
const latest = invoices[0];         // Invoice | undefined
const byId: Record<string, Invoice> = {};
const maybe = byId['inv-42'];       // Invoice | undefined, so you must check before using it
```

Angular-specific: prefer APIs that make "required" explicit over `!`:

```ts
// ❌ Legacy: definite assignment assertion hides a missing binding
@Input() invoice!: Invoice;

// ✅ Modern: the compiler and the template checker enforce the binding
invoice = input.required<Invoice>();
searchBox = viewChild.required<ElementRef<HTMLInputElement>>('search');
```

[⬆ Back to top](#table-of-contents)

### Typed Signal APIs: input, output, model, viewChild
The signal-based APIs replace the decorators and are **fully typed by generics**, no `!` needed.

| Decorator (legacy) | Signal API (modern) | Type you read |
|---|---|---|
| `@Input() invoice!: Invoice` | `invoice = input.required<Invoice>()` | `Signal<Invoice>` |
| `@Input() compact = false` | `compact = input(false)` | `Signal<boolean>` (inferred) |
| `@Output() paid = new EventEmitter<string>()` | `paid = output<string>()` | `OutputEmitterRef<string>` |
| `@Input() + @Output() valueChange` | `value = model<number>(0)` | `ModelSignal<number>` |
| `@ViewChild('ref') el!: ElementRef` | `el = viewChild<ElementRef<HTMLInputElement>>('ref')` | `Signal<ElementRef<HTMLInputElement> \| undefined>` |
| `@ViewChildren(Row) rows!: QueryList<Row>` | `rows = viewChildren(RowComponent)` | `Signal<readonly RowComponent[]>` |

```ts
// invoice-editor.component.ts
import { Component, ElementRef, booleanAttribute, computed, input, model, output, viewChild } from '@angular/core';
import { Invoice } from '@shared/models/invoice.model';

@Component({
  selector: 'app-invoice-editor',
  template: `
    <input #notes [value]="invoice().paymentId" />
    <!-- #d is typed as HTMLInputElement, so valueAsNumber is checked by strictTemplates -->
    <input #d type="number" [value]="discount()" (input)="discount.set(d.valueAsNumber)" />
    <p>Total: {{ totalAfterDiscount() }}</p>
    @if (!locked()) {
      <button (click)="markPaid.emit(invoice().id)">Mark as paid</button>
    }
  `,
})
export class InvoiceEditorComponent {
  invoice = input.required<Invoice>();
  // input<Read, Write>: accepts `locked`, "true", "" from HTML and converts to boolean
  locked = input<boolean, unknown>(false, { transform: booleanAttribute });
  discount = model(0);                                      // two-way: [(discount)]="..."
  markPaid = output<string>();                              // emits the invoice id
  notes = viewChild.required<ElementRef<HTMLInputElement>>('notes');

  totalAfterDiscount = computed(() => this.invoice().total * (1 - this.discount() / 100));

  focusNotes(): void {
    this.notes().nativeElement.focus();                     // typed as HTMLInputElement
  }
}
```

```html
<!-- parent -->
<app-invoice-editor [invoice]="selected()" locked [(discount)]="discount" (markPaid)="pay($event)" />
<!-- $event is typed as string because of output<string>() -->
```

[⬆ Back to top](#table-of-contents)

### Typed Dependency Injection (inject and InjectionToken)
`inject(SomeClass)` infers the type from the class. For **non-class values** (config objects, functions, primitives), use a typed `InjectionToken<T>`:

```ts
// @core/config/app-config.ts
import { InjectionToken } from '@angular/core';

export interface AppConfig {
  apiUrl: string;
  currency: 'USD' | 'EUR' | 'MXN';
  pageSize: number;
}

export const APP_CONFIG = new InjectionToken<AppConfig>('APP_CONFIG');

// Token with a default factory: no provider needed, still overridable
export const INVOICE_PAGE_SIZE = new InjectionToken<number>('INVOICE_PAGE_SIZE', {
  providedIn: 'root',
  factory: () => 25,
});
```

```ts
// app.config.ts
import { ApplicationConfig } from '@angular/core';
import { APP_CONFIG, AppConfig } from '@core/config/app-config';

export const appConfig: ApplicationConfig = {
  providers: [
    { provide: APP_CONFIG, useValue: { apiUrl: '/api', currency: 'USD', pageSize: 25 } satisfies AppConfig },
  ],
};
```

```ts
// invoice-api.service.ts
export class InvoiceApiService {
  private readonly http = inject(HttpClient);                    // HttpClient
  private readonly config = inject(APP_CONFIG);                  // AppConfig
  private readonly pageSize = inject(INVOICE_PAGE_SIZE);         // number
  private readonly logger = inject(LoggerService, { optional: true }); // LoggerService | null, so handle null!
}
```

**Abstract class as a token** is a nice pattern when you want an interface-like contract that also works as a DI token (interfaces disappear at runtime and can't be tokens):

```ts
export abstract class InvoiceRepository {
  abstract getById(id: string): Observable<Invoice>;
}

// providers: [{ provide: InvoiceRepository, useClass: HttpInvoiceRepository }]
private readonly repo = inject(InvoiceRepository);   // typed as InvoiceRepository
```

[⬆ Back to top](#table-of-contents)

### Typed HTTP: HttpClient and httpResource
**Important:** `http.get<T>()` is a **type assertion, not validation.** Angular doesn't check that the JSON matches `T`. Type the raw response as the DTO and map it to your model.

```ts
// features/invoices/data/invoice-api.service.ts
import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { Invoice, InvoiceDto, InvoiceStatus, toInvoice } from '@shared/models/invoice.model';

export interface Page<T> {
  items: T[];
  total: number;
}

@Injectable({ providedIn: 'root' })
export class InvoiceApiService {
  private readonly http = inject(HttpClient);

  list(status?: InvoiceStatus): Observable<Page<Invoice>> {
    const params = status ? new HttpParams().set('status', status) : undefined;
    return this.http.get<Page<InvoiceDto>>('/api/invoices', { params }).pipe(
      map(page => ({ ...page, items: page.items.map(toInvoice) })),
    );
  }
}
```

**`httpResource`** (stable since Angular 22) is the signal-first way to *read* data. It re-fetches when the signals it reads change:

```ts
// invoice-detail.component.ts
import { Component, computed, input } from '@angular/core';
import { httpResource } from '@angular/common/http';
import { InvoiceDto, toInvoice } from '@shared/models/invoice.model';

@Component({
  selector: 'app-invoice-detail',
  template: `
    @if (invoiceRes.isLoading()) { <app-spinner /> }
    @if (invoiceRes.error()) { <p class="error">Could not load invoice.</p> }
    @if (invoice(); as inv) { <app-invoice-card [invoice]="inv" /> }
  `,
})
export class InvoiceDetailComponent {
  id = input<string>();                               // e.g. bound from the route

  // Returning undefined skips the request (no id yet)
  protected readonly invoiceRes = httpResource<InvoiceDto>(() => {
    const id = this.id();
    return id ? `/api/invoices/${id}` : undefined;
  });

  // value() is InvoiceDto | undefined until the first response arrives
  protected readonly invoice = computed(() => {
    const dto = this.invoiceRes.value();
    return dto ? toInvoice(dto) : undefined;
  });
}
```

Useful typed options: `defaultValue` makes `value()` non-undefined (e.g. `defaultValue: []` gives `InvoiceDto[]`), and `parse` validates and transforms the raw JSON at runtime, which is how you get *real* safety when you don't trust the backend:

```ts
// parse can be any (raw: unknown) => T, e.g. a Zod schema's parse
protected readonly invoices = httpResource(() => '/api/invoices', {
  parse: (raw: unknown) => invoiceListSchema.parse(raw).map(toInvoice),  // Invoice[]
  defaultValue: [],
});
```

> Use `httpResource` for reads that depend on signals. Keep `HttpClient` (Observables) for writes (POST/PUT/DELETE) and for complex streams.

[⬆ Back to top](#table-of-contents)

### Typed Reactive Forms
Since Angular 14, reactive forms are **strongly typed**. Use `nonNullable` so `reset()` goes back to the initial value instead of `null`.

```ts
// invoice-form.component.ts
import { Component, inject } from '@angular/core';
import { FormArray, FormControl, FormGroup, NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { InvoiceStatus } from '@shared/models/invoice.model';

// Explicit form type: useful for shared forms and FormArrays
interface LineItemForm {
  description: FormControl<string>;
  quantity: FormControl<number>;
  unitPrice: FormControl<number>;
}

@Component({
  selector: 'app-invoice-form',
  imports: [ReactiveFormsModule],
  templateUrl: './invoice-form.component.html',
})
export class InvoiceFormComponent {
  private readonly fb = inject(NonNullableFormBuilder);

  // Types are inferred: customerName is FormControl<string>, status is FormControl<InvoiceStatus>
  protected readonly form = this.fb.group({
    customerName: ['', Validators.required],
    paymentId: ['', [Validators.required, Validators.pattern(/^PAY-\d+$/)]],
    status: this.fb.control<InvoiceStatus>('draft'),
    lines: this.fb.array<FormGroup<LineItemForm>>([]),
  });

  addLine(): void {
    this.form.controls.lines.push(
      this.fb.group({ description: '', quantity: 1, unitPrice: 0 }),
    );
  }

  submit(): void {
    if (this.form.invalid) return;
    const draft = this.form.value;          // Partial<...>: disabled controls are excluded, so every field is optional
    const full = this.form.getRawValue();   // all fields, fully typed, so use this for the request body
    // full.status is InvoiceStatus, full.lines is { description: string; quantity: number; unitPrice: number }[]
  }
}
```

Common typed-forms mistakes:
- `new FormControl('')` without `nonNullable: true` is `FormControl<string | null>`, because `reset()` sets `null`.
- `this.form.get('customerName')` returns `AbstractControl | null`; prefer `this.form.controls.customerName`, which is fully typed.
- `UntypedFormGroup` exists only for migration; don't use it in new code.

> Angular 22 also made **Signal Forms** (`@angular/forms/signals`) stable: the form is built from a typed `signal` model, so the types come from your model directly. For new forms it's worth evaluating; see the references.

[⬆ Back to top](#table-of-contents)

### Typing Signals, computed and RxJS
```ts
import { Signal, WritableSignal, computed, linkedSignal, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class InvoiceStore {
  // Give the type explicitly when the initial value is "empty"
  private readonly _invoices = signal<Invoice[]>([]);            // without <Invoice[]> it would be never[]
  private readonly _selectedId = signal<string | null>(null);    // without the union it would be null forever

  // Expose read-only signals: consumers can read but not .set()
  readonly invoices: Signal<Invoice[]> = this._invoices.asReadonly();

  // computed infers its type from the return value
  readonly selected = computed(() => this._invoices().find(i => i.id === this._selectedId()) ?? null); // Signal<Invoice | null>
  readonly outstanding = computed(() =>
    this._invoices().filter(i => i.status !== 'paid').reduce((sum, i) => sum + i.total, 0)); // Signal<number>

  // linkedSignal: writable, but resets when its source changes
  readonly pageIndex = linkedSignal({ source: this._invoices, computation: () => 0 }); // WritableSignal<number>

  select(id: string): void { this._selectedId.set(id); }
}
```

**RxJS interop** and typing:

```ts
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { debounceTime, distinctUntilChanged, filter, switchMap } from 'rxjs';

export class InvoiceSearchComponent {
  private readonly api = inject(InvoiceApiService);
  protected readonly query = signal('');

  // Each operator infers its output type: string -> string -> Page<Invoice>
  private readonly results$ = toObservable(this.query).pipe(
    debounceTime(300),
    distinctUntilChanged(),
    switchMap(q => this.api.search(q)),        // assumes search(q: string): Observable<Page<Invoice>>
  );

  // Without initialValue: Signal<Page<Invoice> | undefined>
  // With initialValue:    Signal<Page<Invoice>>
  protected readonly results = toSignal(this.results$, { initialValue: { items: [], total: 0 } });
}

// Type guards narrow inside filter
const paid$ = invoices$.pipe(filter(isPaid));                         // Observable<PaidInvoice>
const defined$ = maybeInvoice$.pipe(filter((i): i is Invoice => i !== null)); // removes null
```

[⬆ Back to top](#table-of-contents)

### async/await vs Observables
Both are typed; they solve different problems.

| | `Promise` + `async/await` | `Observable` |
|---|---|---|
| Values | exactly one | zero, one or many over time |
| Cancellation | no (needs `AbortController`) | yes (`unsubscribe`, `switchMap`) |
| Lazy | no, starts immediately | yes, starts on subscribe |
| Best for | one-shot work: a save, reading a file, a dialog result | streams: search-as-you-type, websockets, router events |

```ts
import { firstValueFrom } from 'rxjs';

// One-shot write: async/await reads well. firstValueFrom turns Observable<Invoice> into Promise<Invoice>
async save(request: CreateInvoiceRequest): Promise<void> {
  try {
    const created = await firstValueFrom(this.api.create(request)); // created: InvoiceDto
    this.router.navigate(['/invoices', created.id]);
  } catch (error: unknown) {
    this.errorMessage.set(toMessage(error));                         // see "unknown vs any in Angular"
  }
}
```

Rule of thumb: in Angular, reads are signals (`httpResource`/`toSignal`), streams are Observables, and one-shot imperative actions can be `async/await`. Don't wrap every HTTP call in a Promise just out of habit; you lose cancellation.

[⬆ Back to top](#table-of-contents)

### unknown vs any in Angular: JSON and catch errors
The general difference is covered in [`unknown` vs `any`](#unknown-vs-any). In Angular apps it matters most for data you read from storage or the network, and for errors in `catch` blocks.

```ts
// ❌ any: compiles, crashes at runtime, and `total` is now `any` too
const data: any = JSON.parse(localStorage.getItem('draft') ?? '{}');
const total = data.invoice.totl * 2;

// ✅ unknown: you are forced to narrow first
const raw: unknown = JSON.parse(localStorage.getItem('draft') ?? '{}');
if (isInvoiceDraft(raw)) {
  raw.total;  // safe
}

function isInvoiceDraft(value: unknown): value is { total: number; paymentId: string } {
  return typeof value === 'object' && value !== null
    && 'total' in value && typeof value.total === 'number'
    && 'paymentId' in value && typeof value.paymentId === 'string';
}
```

Errors in `catch` are `unknown` under `strict`. Narrow them:

```ts
import { HttpErrorResponse } from '@angular/common/http';

export function toMessage(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    return error.status === 404 ? 'Invoice not found' : `Server error (${error.status})`;
  }
  if (error instanceof Error) return error.message;
  return 'Unexpected error';
}
```

Enforce it with the lint rule `@typescript-eslint/no-explicit-any`. `$any()` in templates is the same escape hatch: use it rarely and leave a comment why.

[⬆ Back to top](#table-of-contents)

### satisfies, as const and readonly
**`as const`** freezes literals: values become `readonly` and keep their literal types.

```ts
const STATUS_ORDER = ['draft', 'sent', 'paid'];            // string[]
const STATUS_ORDER_CONST = ['draft', 'sent', 'paid'] as const; // readonly ['draft', 'sent', 'paid']
```

**`satisfies`** checks a value against a type **without widening it**, so you get validation *and* precise inference:

```ts
interface StatusStyle { label: string; color: `#${string}`; }

// With a type annotation, the exact keys are lost to Record<InvoiceStatus, StatusStyle>
// With satisfies: every status must be present, colors must start with '#', AND the literal values are kept
export const STATUS_STYLES = {
  draft: { label: 'Draft', color: '#9e9e9e' },
  sent:  { label: 'Sent',  color: '#1976d2' },
  paid:  { label: 'Paid',  color: '#2e7d32' },
  void:  { label: 'Void',  color: '#c62828' },
} as const satisfies Record<InvoiceStatus, StatusStyle>;

STATUS_STYLES.paid.label;   // type is the literal 'Paid'
```

It's great for route definitions and config objects too:

```ts
export const invoiceRoutes = [
  { path: '', loadComponent: () => import('./invoice-list.component').then(m => m.InvoiceListComponent) },
  { path: ':id', loadComponent: () => import('./invoice-detail.component').then(m => m.InvoiceDetailComponent) },
] satisfies Routes;
```

**`readonly`** prevents accidental mutation, which matters a lot with signals (mutating an array in place doesn't notify anyone):

```ts
export class InvoiceListComponent {
  private readonly store = inject(InvoiceStore);   // field can't be reassigned
  protected readonly invoices = this.store.invoices;
}

function totalOf(invoices: readonly Invoice[]): number {
  // invoices.push(...)  ❌ Property 'push' does not exist on type 'readonly Invoice[]'
  return invoices.reduce((sum, i) => sum + i.total, 0);
}

// ❌ Mutating a signal's value: the template won't update
this._invoices().push(newInvoice);
// ✅ Produce a new array
this._invoices.update(list => [...list, newInvoice]);
```

[⬆ Back to top](#table-of-contents)

### Path Aliases and Barrel Files
**Path aliases** replace `../../../../shared/...` with `@shared/...`. In TypeScript 6, `baseUrl` is deprecated: drop it and write the folder in each `paths` entry (see [Strict Compiler Settings](#strict-compiler-settings-tsconfig)). The snippet in the Angular Wiki's [Best Practices](wiki/Angular-Wiki.md#best-practices) still uses `baseUrl`; it works in TS 6 only with `"ignoreDeprecations": "6.0"` and stops working in TS 7.

```ts
// ❌ Fragile relative import
import { Invoice } from '../../../../shared/models/invoice.model';
// ✅ Alias
import { Invoice } from '@shared/models/invoice.model';
```

**Barrel files** (`index.ts` that re-exports a folder) give tidy imports, but have real costs:

```ts
// @shared/models/index.ts
export * from './invoice.model';
export * from './customer.model';

// consumer
import { Invoice, Customer } from '@shared/models';
```

| Use barrels for | Avoid barrels for |
|---|---|
| A small, stable public API of a library or `shared/` folder | Huge folders (slower builds and editor) |
| Models and types only | Feature folders that are lazy-loaded (can pull code into the main bundle) |
| | Folders that import each other (circular dependency errors like "Cannot access X before initialization") |

Use `import type` when you only need a type: it's erased completely, documents intent, and avoids accidental runtime cycles:

```ts
import type { Invoice } from '@shared/models';
```

[⬆ Back to top](#table-of-contents)

### Common TypeScript Mistakes in Angular

| Mistake | Why it hurts | Fix |
|---|---|---|
| `any` for API responses | Bugs reach production; autocompletion lost | DTO interface + mapper; `unknown` + guard or `parse` for untrusted data |
| Trusting `http.get<T>()` as validation | It's only a cast | Validate at the edge (`httpResource` `parse`, schema library) |
| `!` everywhere (`@Input() x!: T`, `find(...)!`) | Runtime `undefined` errors | `input.required`, `viewChild.required`, explicit checks |
| `signal([])` / `signal(null)` without a type | Inferred as `never[]` / `null` | `signal<Invoice[]>([])`, `signal<Invoice \| null>(null)` |
| Numeric `enum` for API values | Accepts any number; doesn't match JSON strings | Union literal or `as const` array |
| Boolean flags for state (`isLoading`, `hasError`) | Impossible states are representable | Discriminated union |
| `\|\|` for defaults | Replaces valid `0` and `''` | `??` |
| `form.get('field')` | Returns `AbstractControl \| null` | `form.controls.field` |
| Mutating arrays inside signals | No change notification | `update(list => [...list, item])` |
| Duplicating types (`CreateInvoice` copy-pasted from `Invoice`) | Types drift apart | `Omit`, `Pick`, `Partial` |
| `strictTemplates: false` | Template bugs only found at runtime | Turn it on |

[⬆ Back to top](#table-of-contents)

### TypeScript Best Practices Checklist
- [ ] `strict`, `strictTemplates`, `noImplicitOverride` on; consider `noUncheckedIndexedAccess`.
- [ ] One model file per domain concept; DTOs separate from models; a single mapper.
- [ ] Union literals (or `as const` arrays) instead of enums.
- [ ] Derive types (`Omit`, `Pick`, `Partial`, `Record`, `typeof X[number]`) instead of duplicating them.
- [ ] Signal APIs (`input`, `output`, `model`, `viewChild`) instead of decorators in new code.
- [ ] `InjectionToken<T>` for non-class dependencies; handle `null` from `{ optional: true }`.
- [ ] Explicit generic on empty signals; expose `asReadonly()` from stores.
- [ ] `unknown` instead of `any`; narrow errors in `catch`.
- [ ] Discriminated unions + `never` exhaustiveness checks for state.
- [ ] `satisfies` for config, routes and lookup tables.
- [ ] Path aliases without `baseUrl`; barrels only for small, stable APIs; `import type` for types.
- [ ] Lint: `@typescript-eslint/no-explicit-any`, `consistent-type-definitions`, `no-non-null-assertion`.

[⬆ Back to top](#table-of-contents)

### TypeScript for Angular References
- Angular, Using TypeScript / strict mode: https://angular.dev/tools/cli/template-typecheck
- Angular, Signal inputs: https://angular.dev/guide/components/inputs
- Angular, Custom events with outputs: https://angular.dev/guide/components/outputs
- Angular, Model inputs (two-way binding): https://angular.dev/guide/components/inputs#model-inputs
- Angular, Queries (viewChild, contentChild): https://angular.dev/guide/components/queries
- Angular, Injection tokens: https://angular.dev/guide/di/defining-dependency-providers
- Angular, httpResource: https://angular.dev/guide/http/http-resource
- Angular, Typed forms: https://angular.dev/guide/forms/typed-forms
- Angular, Forms guide (reactive, typed and Signal Forms): https://angular.dev/guide/forms
- Angular, RxJS interop: https://angular.dev/ecosystem/rxjs-interop
- TypeScript Handbook, Narrowing: https://www.typescriptlang.org/docs/handbook/2/narrowing.html
- TypeScript Handbook, Generics: https://www.typescriptlang.org/docs/handbook/2/generics.html
- TypeScript, Utility Types: https://www.typescriptlang.org/docs/handbook/utility-types.html
- TypeScript 4.9, the `satisfies` operator: https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-9.html
- TypeScript 6.0 announcement (strict by default, `baseUrl` deprecation): https://devblogs.microsoft.com/typescript/announcing-typescript-6-0/

[⬆ Back to top](#table-of-contents)
