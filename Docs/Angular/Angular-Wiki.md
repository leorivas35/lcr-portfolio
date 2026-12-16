# Angular Wiki

This wiki contains information and documentation related to Angular development.

## Table of Contents
> Topics marked _(planned)_ have a placeholder section that is ready to be filled in.

1. [Getting Started](#getting-started)
   - [Create a new project](#create-a-new-project)
   - [CLI Command to create a new Angular project](#cli-command-to-create-a-new-angular-project)
   - Styling options: SCSS (recommended), CSS, Sass, Less, Tailwind CSS
2. [Folder Structure](#folder-structure)
   - Default CLI files and folders
   - Feature-driven architecture (core / shared / features / layout)
3. [References](#references)
   - [from '@angular/common'](#from-angularcommon)
     - [NgOptimizedImage](#ngoptimizedimage)
4. [Best Practices](#best-practices)
   - Lazy loading feature routes with `loadChildren` / `loadComponent`
   - Path aliases in `tsconfig.json`
5. [Performance Optimization](#performance-optimization) _(planned)_
6. [Troubleshooting](#troubleshooting) _(planned)_
7. [Components](#components) _(planned)_
8. [Directives](#directives)
   - [What is a Directive?](#what-is-a-directive)
   - [Types of Directives](#types-of-directives)
   - [Built-in Control Flow](#built-in-control-flow)
     - [@if](#if)
     - [@for](#for)
     - [@switch](#switch)
     - [@defer](#defer)
     - [Legacy Structural Directives (ngIf, ngFor, ngSwitch)](#legacy-structural-directives-ngif-ngfor-ngswitch)
   - [Built-in Attribute Directives](#built-in-attribute-directives)
     - [Class and Style Bindings vs ngClass / ngStyle](#class-and-style-bindings-vs-ngclass--ngstyle)
     - [NgOptimizedImage (ngSrc)](#ngoptimizedimage-ngsrc)
     - [ngModel](#ngmodel)
   - [Creating a Custom Attribute Directive](#creating-a-custom-attribute-directive)
     - [Inputs and Outputs](#inputs-and-outputs)
     - [Host Bindings and Listeners](#host-bindings-and-listeners)
     - [Exporting a Directive (exportAs)](#exporting-a-directive-exportas)
   - [Creating a Custom Structural Directive](#creating-a-custom-structural-directive)
   - [Directive Composition (hostDirectives)](#directive-composition-hostdirectives)
   - [Dependency Injection in Directives](#dependency-injection-in-directives)
   - [Testing a Directive](#testing-a-directive)
   - [Directive Best Practices](#directive-best-practices)
   - [Directive References](#directive-references)
9. [Custom Pipes](#custom-pipes)
   - [What is a Pipe?](#what-is-a-pipe)
   - [Generating a Pipe](#generating-a-pipe)
   - [Example: Filtering Invoices by Payment ID](#example-filtering-invoices-by-payment-id)
   - [Using the Pipe in a Template](#using-the-pipe-in-a-template)
   - [Pure vs Impure Pipes](#pure-vs-impure-pipes)
   - [Pipes vs computed() Signals vs Server-side Filtering](#pipes-vs-computed-signals-vs-server-side-filtering)
   - [Testing a Pipe](#testing-a-pipe)
   - [Pipe Best Practices](#pipe-best-practices)
   - [Pipe References](#pipe-references)
10. [TypeScript: interface vs type](#typescript-interface-vs-type)
   - [The Short Answer](#the-short-answer)
   - [When to Use interface](#when-to-use-interface)
   - [When to Use type](#when-to-use-type)
   - [Gotchas](#gotchas)
   - [Angular Tie-in](#angular-tie-in)
   - [Quick Comparison Table](#quick-comparison-table)
   - [interface vs type References](#interface-vs-type-references)
11. [TypeScript for Angular Development](#typescript-for-angular-development)
   - [Why TypeScript Matters in Angular](#why-typescript-matters-in-angular)
   - [Strict Compiler Settings (tsconfig)](#strict-compiler-settings-tsconfig)
   - [Typing Models, DTOs and Enums](#typing-models-dtos-and-enums)
   - [Generics in Services, Utilities and Components](#generics-in-services-utilities-and-components)
   - [Utility Types](#utility-types)
   - [Type Narrowing and Discriminated Unions](#type-narrowing-and-discriminated-unions)
   - [Handling null and undefined](#handling-null-and-undefined)
   - [Typed Signal APIs: input, output, model, viewChild](#typed-signal-apis-input-output-model-viewchild)
   - [Typed Dependency Injection (inject and InjectionToken)](#typed-dependency-injection-inject-and-injectiontoken)
   - [Typed HTTP: HttpClient and httpResource](#typed-http-httpclient-and-httpresource)
   - [Typed Reactive Forms](#typed-reactive-forms)
   - [Typing Signals, computed and RxJS](#typing-signals-computed-and-rxjs)
   - [async/await vs Observables](#asyncawait-vs-observables)
   - [unknown vs any](#unknown-vs-any)
   - [satisfies, as const and readonly](#satisfies-as-const-and-readonly)
   - [Path Aliases and Barrel Files](#path-aliases-and-barrel-files)
   - [Common TypeScript Mistakes in Angular](#common-typescript-mistakes-in-angular)
   - [TypeScript Best Practices Checklist](#typescript-best-practices-checklist)
   - [TypeScript for Angular References](#typescript-for-angular-references)
12. [Services](#services) _(planned)_
13. [Routing](#routing) _(planned)_
14. [Forms](#forms) _(planned)_
15. [HTTP Client](#http-client) _(planned)_
16. [State Management](#state-management) _(planned)_
17. [Testing](#testing) _(planned)_
18. [Deployment](#deployment) _(planned)_
19. [Security](#security) _(planned)_

---
## Getting Started
### Create a new project
To create a new Angular project, you need to have Node.js and Angular CLI installed on your system. Once installed, you can use the Angular CLI to generate a new project with your preferred configuration.

References:
- Angular CLI documentation: https://angular.dev/cli
- Angular getting started guide: https://angular.dev/start
- Angular workspace configuration: https://angular.dev/guide/workspace-config

Example setup:

```bash
npm install -g @angular/cli
ng new my-project --style=scss
cd my-project
ng serve
```
### CLI Command to create a new Angular project

The command used to create a new Angular project is:

```bash
ng new my-project --style=scss
```

- `my-project` is the name of your project.
- `--style=scss` sets SCSS as the default styling format.

For a new Angular project, SCSS (SASS) is the most widely recommended and industry-standard choice.

Here is how the main options compare to help you decide based on your project's needs:

1. SCSS (SASS) — Recommended
Why choose it: It provides all standard CSS features plus powerful extensions like variables, mixins, nesting, functions, and file modularity (@use / @forward).

Angular Ecosystem Support: Most major Angular component libraries (like Angular Material, PrimeNG, and Bootstrap) are built using SCSS, making integration, theme customization, and global styling seamless.

Build Integration: Angular CLI natively compiles SCSS using standard tools without requiring extra setup.

2. Standard CSS
Why choose it: Modern CSS has evolved significantly, now offering native CSS variables (custom properties), native nesting, and modern layout systems (Flexbox and Grid).

When to use: Ideal for smaller applications, lightweight projects, or teams that want to avoid preprocessor build steps and stick purely to native browser standards.

3. Sass (Indented Syntax)
Why choose it: Uses indentation instead of curly braces {} and semicolons ;.

When to use: Only recommended if your team already prefers Python-like strict indentation syntaxes, though it is less common in the Angular community than SCSS.

4. Less
Why choose it: Similar preprocessor features to SCSS.

When to use: Generally not recommended for new Angular projects unless you are maintaining legacy codebases or integrating with legacy Less-based UI frameworks.

Alternative / Utility-First Approaches
If you prefer a utility-first workflow:

Tailwind CSS: You can pair Tailwind with either SCSS or standard CSS in Angular. Tailwind handles utility classes for component layouts, while your primary stylesheet (SCSS/CSS) manages global resets, custom typography, and third-party UI library overrides.

Recommendation
Unless you have a strict requirement for vanilla CSS, select SCSS when running ng new my-project. It offers the greatest flexibility, ecosystem compatibility, and maintainability for modern Angular applications.

[Back to Top](#table-of-contents)


## Folder Structure

When you create a new Angular project, the Angular CLI generates a standard folder structure. Here is an overview of the main folders and files:

- `src/app`: Contains the main application code, including components, services, and modules.
- `src/assets`: Stores static assets like images, fonts, and other files.
- `src/environments`: Contains environment-specific configuration files.
- `angular.json`: Angular workspace configuration file.
- `package.json`: Lists project dependencies and scripts.
- `tsconfig.json`: TypeScript configuration file.
- `README.md`: Project documentation file.

Understanding this structure helps you organize your code effectively and follow Angular best practices.

The industry best practice is a Feature-Driven Architecture combined with a clear separation of Core (global/singleton) and Shared (reusable UI) concerns.

```text
src/
├── app/
│   ├── core/                  # Global singletons, guards, interceptors, services
│   │   ├── guards/            # Route guards (auth.guard.ts)
│   │   ├── interceptors/      # HTTP interceptors (auth.interceptor.ts)
│   │   ├── services/          # Global services (auth.service.ts, theme.service.ts)
│   │   └── models/            # Global data models/interfaces (user.model.ts)
│   │
│   ├── shared/                # Reusable UI components, directives, pipes
│   │   ├── components/        # Presentational components (button, card, modal)
│   │   ├── directives/        # Custom directives (autofocus.directive.ts)
│   │   ├── pipes/             # Custom pipes (format-date.pipe.ts)
│   │   └── ui/                # UI design system tokens or helpers
│   │
│   ├── features/              # Feature modules / domain-driven folders
│   │   ├── models/            # Global data models/interfaces (user.model.ts, product.model.ts)
│   │   ├── auth/              # Auth domain feature
│   │   │   ├── components/    # Feature-specific UI (login-form)
│   │   │   ├── pages/         # Route level page views (login-page)
│   │   │   ├── services/      # Feature-specific state/data services
│   │   │   └── auth.routes.ts # Feature route definitions
│   │   │
│   │   └── dashboard/         # Dashboard domain feature
│   │       ├── components/
│   │       ├── pages/
│   │       └── dashboard.routes.ts
│   │
│   ├── layout/                # Main app layout shells
│   │   ├── header/            # Header component
│   │   ├── sidebar/           # Sidebar navigation
│   │   └── footer/            # Footer component
│   │
│   ├── app.config.ts          # Application providers (router, http, animations)
│   ├── app.routes.ts          # Top-level route configuration
│   └── app.component.ts       # Root app container component
│
├── assets/                    # Static media, icons, and i18n JSON files
└── styles/                    # Global SCSS files (variables, mixins, themes)
```

[Back to Top](#table-of-contents)


## References
### from '@angular/common'
[NgOptimizedImage Documentation](https://angular.dev/api/common/NgOptimizedImage)
#### NgOptimizedImage

The `NgOptimizedImage` directive is used to optimize image loading in Angular applications. It provides features like automatic lazy loading, responsive image handling, and improved performance by leveraging modern image formats and browser capabilities.

Example usage:

```html
<img ngSrc="example.jpg" width="600" height="400" alt="Example image">
```

> Note: the directive is activated by the `ngSrc` attribute (not `src`), and `NgOptimizedImage` must be added to the component's `imports`. See [NgOptimizedImage (ngSrc)](#ngoptimizedimage-ngsrc) in the Directives section for a full example.
[Back to Top](#table-of-contents)

## Best Practices
Use app.routes.ts with loadChildren or loadComponent for lazy loading feature routes:

```ts
// app.routes.ts
import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes').then(m => m.authRoutes)
  },
  {
    path: 'dashboard',
    loadChildren: () => import('./features/dashboard/dashboard.routes').then(m => m.dashboardRoutes)
  }
];
```
Configure path aliases in your tsconfig.json to prevent long relative imports (../../../../):

```json
{
  "compilerOptions": {
    "baseUrl": "./",
    "paths": {
      "@core/*": ["src/app/core/*"],
      "@shared/*": ["src/app/shared/*"],
      "@features/*": ["src/app/features/*"],
      "@env/*": ["src/environments/*"]
    }
  }
}
```
[Back to Top](#table-of-contents)

## Performance Optimization

_To be documented._

[Back to Top](#table-of-contents)


## Troubleshooting

_To be documented._

[Back to Top](#table-of-contents)


## Components

_To be documented._

[Back to Top](#table-of-contents)


## Directives

### What is a Directive?
A directive is a class decorated with `@Directive` that adds behavior to elements in your templates. Directives let you change the appearance, behavior, or structure of the DOM without writing that logic inside every component.

Like components, modern directives are **standalone by default** (Angular v19+), so you import them directly into the `imports` array of the component that uses them. No `NgModule` is required.

References:
- Directives overview: https://angular.dev/guide/directives
- Attribute directives: https://angular.dev/guide/directives/attribute-directives
- Structural directives: https://angular.dev/guide/directives/structural-directives
- Directive composition API: https://angular.dev/guide/directives/directive-composition-api

[Back to Top](#table-of-contents)

### Types of Directives
Angular has three kinds of directives:

| Type | What it does | Examples |
|------|--------------|----------|
| **Components** | Directives with a template. Every component is a directive. | `AppComponent`, `HeaderComponent` |
| **Attribute directives** | Change the appearance or behavior of an existing element, component, or another directive. | `NgClass`, `NgStyle`, `NgModel`, `NgOptimizedImage`, custom `appHighlight` |
| **Structural directives** | Change the DOM layout by adding or removing elements, usually via `<ng-template>` and the `*` prefix. | `*ngIf`, `*ngFor`, custom `*appHasRole` |

Since Angular v17 the most common structural use cases are covered by **built-in control flow blocks** (`@if`, `@for`, `@switch`, `@defer`). These are part of the template syntax, not directives, so they need no imports.

[Back to Top](#table-of-contents)

### Built-in Control Flow
Control flow blocks are the recommended way to conditionally render or repeat content. They are type-safe, faster than the legacy directives, and need nothing in the component's `imports`.

You can migrate an existing project automatically:

```bash
ng generate @angular/core:control-flow
```

#### @if
Renders content when a condition is true. Use `as` to store the result of the expression in a local variable.

```ts
// user-badge.component.ts
import { Component, input } from '@angular/core';
import { User } from '@core/models/user.model';

@Component({
  selector: 'app-user-badge',
  template: `
    @if (user(); as u) {
      <span>Welcome, {{ u.name }}</span>
    } @else if (loading()) {
      <span>Loading...</span>
    } @else {
      <a routerLink="/auth/login">Sign in</a>
    }
  `
})
export class UserBadgeComponent {
  user = input<User | null>(null);
  loading = input(false);
}
```

#### @for
Repeats content for each item in a collection. The `track` expression is **required** and helps Angular reuse DOM nodes. Use `@empty` for an empty list.

```html
<ul>
  @for (product of products(); track product.id; let i = $index, last = $last) {
    <li [class.last]="last">{{ i + 1 }}. {{ product.name }}</li>
  } @empty {
    <li>No products found.</li>
  }
</ul>
```

Implicit variables available inside `@for`: `$index`, `$count`, `$first`, `$last`, `$even`, `$odd`.

> Tip: track by a stable unique id (`product.id`). Use `track $index` only for static lists that never reorder.

#### @switch
Renders one of several blocks based on a value. Matching uses strict equality (`===`) and there is no fall-through.

```html
@switch (order().status) {
  @case ('pending') { <span class="badge warn">Pending</span> }
  @case ('shipped') { <span class="badge info">Shipped</span> }
  @case ('delivered') { <span class="badge ok">Delivered</span> }
  @default { <span class="badge">Unknown</span> }
}
```

#### @defer
Lazy loads a section of the template, including its components, directives, and pipes, which are split into a separate JavaScript chunk. This is a key tool for reducing the initial bundle size.

```html
@defer (on viewport; prefetch on idle) {
  <app-sales-chart [data]="sales()" />
} @placeholder (minimum 500ms) {
  <div class="chart-skeleton"></div>
} @loading (after 100ms; minimum 1s) {
  <app-spinner />
} @error {
  <p>Could not load the chart.</p>
}
```

Common triggers: `on idle` (default), `on viewport`, `on interaction`, `on hover`, `on immediate`, `on timer(2s)`, and `when condition()`.

> Note: dependencies inside `@defer` are only lazy loaded if they are standalone and are not referenced anywhere else in the same file outside the `@defer` block.

#### Legacy Structural Directives (ngIf, ngFor, ngSwitch)
You will still see these in older codebases. `*ngIf`, `*ngFor`, and `*ngSwitch` are **deprecated since Angular v20** and are planned for removal in a future major version, so prefer control flow in new code.

```ts
import { Component } from '@angular/core';
import { NgIf, NgFor, NgSwitch, NgSwitchCase, NgSwitchDefault } from '@angular/common';

@Component({
  selector: 'app-legacy-list',
  imports: [NgIf, NgFor, NgSwitch, NgSwitchCase, NgSwitchDefault],
  template: `
    <p *ngIf="user; else signIn">Welcome, {{ user.name }}</p>
    <ng-template #signIn><a routerLink="/auth/login">Sign in</a></ng-template>

    <li *ngFor="let product of products; trackBy: trackById; let i = index">
      {{ i + 1 }}. {{ product.name }}
    </li>

    <div [ngSwitch]="status">
      <span *ngSwitchCase="'pending'">Pending</span>
      <span *ngSwitchDefault>Unknown</span>
    </div>
  `
})
export class LegacyListComponent { /* ... */ }
```

Mapping from legacy to modern syntax:

| Legacy | Modern |
|--------|--------|
| `*ngIf="cond; else tpl"` | `@if (cond) { } @else { }` |
| `*ngFor="let x of xs; trackBy: fn"` | `@for (x of xs; track x.id) { }` |
| `[ngSwitch]` / `*ngSwitchCase` / `*ngSwitchDefault` | `@switch` / `@case` / `@default` |

[Back to Top](#table-of-contents)

### Built-in Attribute Directives

#### Class and Style Bindings vs ngClass / ngStyle
Angular recommends native `[class]` and `[style]` bindings over `NgClass` and `NgStyle`. They need no import, work with signals, and cover nearly every case.

```ts
import { Component, computed, signal } from '@angular/core';

@Component({
  selector: 'app-alert',
  template: `
    <!-- Single class / single style -->
    <div [class.active]="isActive()" [style.width.px]="width()"></div>

    <!-- Multiple classes / styles from an object -->
    <div [class]="classes()" [style]="styles()">Alert</div>
  `
})
export class AlertComponent {
  isActive = signal(true);
  width = signal(320);
  level = signal<'info' | 'error'>('info');

  classes = computed(() => ({
    alert: true,
    'alert-error': this.level() === 'error'
  }));

  styles = computed(() => ({ 'font-weight': this.level() === 'error' ? 'bold' : 'normal' }));
}
```

The legacy equivalents, still supported:

```html
<!-- Requires imports: [NgClass, NgStyle] from '@angular/common' -->
<div [ngClass]="{ 'alert-error': level === 'error' }" [ngStyle]="{ 'font-weight': 'bold' }"></div>
```

#### NgOptimizedImage (ngSrc)
`NgOptimizedImage` enforces image best practices: lazy loading by default, `fetchpriority` for important images, `srcset` generation, and warnings for missing dimensions.

```ts
import { Component } from '@angular/core';
import { NgOptimizedImage } from '@angular/common';

@Component({
  selector: 'app-hero',
  imports: [NgOptimizedImage],
  template: `
    <!-- Above-the-fold (LCP) image: load eagerly with high priority -->
    <img ngSrc="hero.jpg" width="1200" height="600" priority alt="Hero banner" />

    <!-- Fills its parent container (parent must be position: relative) -->
    <div class="thumb">
      <img ngSrc="product.jpg" fill alt="Product photo" />
    </div>
  `,
  styles: `.thumb { position: relative; width: 200px; height: 200px; }`
})
export class HeroComponent {}
```

#### ngModel
`NgModel` (from `FormsModule`) provides two-way binding for form controls in template-driven forms.

```ts
import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-search',
  imports: [FormsModule],
  template: `
    <input [(ngModel)]="query" name="query" placeholder="Search..." />
    <p>Searching for: {{ query() }}</p>
  `
})
export class SearchComponent {
  query = signal('');
}
```

> `[(ngModel)]` works directly with a writable signal. For larger forms, prefer Reactive Forms (`ReactiveFormsModule`) or the newer Signal Forms; see [Forms](#forms).

[Back to Top](#table-of-contents)

### Creating a Custom Attribute Directive
Generate a directive with the CLI (it is placed in `shared/directives` to match the [Folder Structure](#folder-structure)):

```bash
ng generate directive shared/directives/highlight
```

A minimal standalone attribute directive:

```ts
// shared/directives/highlight.directive.ts
import { Directive, ElementRef, inject } from '@angular/core';

@Directive({
  selector: '[appHighlight]'
})
export class HighlightDirective {
  private el = inject(ElementRef<HTMLElement>);

  constructor() {
    this.el.nativeElement.style.backgroundColor = 'yellow';
  }
}
```

Using it in a component:

```ts
import { Component } from '@angular/core';
import { HighlightDirective } from '@shared/directives/highlight.directive';

@Component({
  selector: 'app-root',
  imports: [HighlightDirective],
  template: `<p appHighlight>Highlighted text</p>`
})
export class AppComponent {}
```

> Prefix custom selectors (for example `app`) to avoid clashes with native attributes and third-party libraries.

#### Inputs and Outputs
Use the signal-based `input()` and `output()` functions. An input with the **same name as the selector** lets you pass a value directly to the directive attribute.

```ts
import { Directive, input, output, signal } from '@angular/core';

@Directive({
  selector: '[appHighlight]',
  host: {
    '[style.backgroundColor]': 'active() ? appHighlight() : null',
    '(mouseenter)': 'toggle(true)',
    '(mouseleave)': 'toggle(false)'
  }
})
export class HighlightDirective {
  appHighlight = input('yellow');            // <p appHighlight="lightblue">
  highlightChange = output<boolean>();      // (highlightChange)="onChange($event)"

  protected active = signal(false);

  protected toggle(state: boolean) {
    this.active.set(state);
    this.highlightChange.emit(state);
  }
}
```

```html
<p appHighlight="lightblue" (highlightChange)="hovered = $event">Hover me</p>
```

Useful input options: `input.required<T>()`, `input(value, { alias: 'color' })`, and `input(false, { transform: booleanAttribute })`.

#### Host Bindings and Listeners
Angular recommends the `host` property in the decorator over the `@HostBinding` / `@HostListener` decorators. Host bindings can read signals directly.

```ts
// shared/directives/autofocus.directive.ts
import { Directive, ElementRef, afterNextRender, booleanAttribute, inject, input, signal } from '@angular/core';

@Directive({
  selector: '[appAutofocus]',
  host: {
    'class': 'app-autofocus',                 // static class
    '[class.is-focused]': 'focused()',        // property / class binding
    '[attr.aria-busy]': 'false',              // attribute binding
    '(focus)': 'focused.set(true)',           // event listener
    '(blur)': 'focused.set(false)',
    '(document:keydown.escape)': 'blur()'     // global target: window, document, body
  }
})
export class AutofocusDirective {
  private el = inject(ElementRef<HTMLElement>);
  enabled = input(true, { alias: 'appAutofocus', transform: booleanAttribute });
  protected focused = signal(false);

  constructor() {
    afterNextRender(() => {
      if (this.enabled()) this.el.nativeElement.focus();
    });
  }

  protected blur() {
    this.el.nativeElement.blur();
  }
}
```

The equivalent decorator style, which you will see in older code:

```ts
import { Directive, HostBinding, HostListener } from '@angular/core';

@Directive({ selector: '[appLegacyFocus]' })
export class LegacyFocusDirective {
  @HostBinding('class.is-focused') focused = false;

  @HostListener('focus') onFocus() { this.focused = true; }
  @HostListener('blur') onBlur() { this.focused = false; }
}
```

> Use `afterNextRender` (instead of `ngAfterViewInit`) for DOM work that must only run in the browser. It is skipped during server-side rendering.

#### Exporting a Directive (exportAs)
`exportAs` lets a template reference the directive instance through a template variable.

```ts
import { Directive, signal } from '@angular/core';

@Directive({
  selector: '[appToggle]',
  exportAs: 'appToggle',
  host: { '(click)': 'toggle()' }
})
export class ToggleDirective {
  open = signal(false);
  toggle() { this.open.update(v => !v); }
}
```

```html
<button appToggle #menu="appToggle">Menu</button>
@if (menu.open()) {
  <nav>...</nav>
}
```

[Back to Top](#table-of-contents)

### Creating a Custom Structural Directive
Built-in control flow covers most needs, but custom structural directives are still useful for reusable rules, such as showing content only for certain user roles. The `*` prefix is shorthand that wraps the element in an `<ng-template>`.

```ts
// shared/directives/has-role.directive.ts
import { Directive, TemplateRef, ViewContainerRef, effect, inject, input } from '@angular/core';
import { AuthService } from '@core/services/auth.service';

@Directive({
  selector: '[appHasRole]'
})
export class HasRoleDirective {
  private templateRef = inject(TemplateRef<unknown>);
  private viewContainer = inject(ViewContainerRef);
  private auth = inject(AuthService);

  appHasRole = input.required<string | string[]>();
  appHasRoleElse = input<TemplateRef<unknown> | null>(null);

  constructor() {
    effect(() => {
      const roles = [this.appHasRole()].flat();
      const allowed = roles.some(role => this.auth.hasRole(role)); // hasRole reads a signal

      this.viewContainer.clear();
      if (allowed) {
        this.viewContainer.createEmbeddedView(this.templateRef);
      } else if (this.appHasRoleElse()) {
        this.viewContainer.createEmbeddedView(this.appHasRoleElse()!);
      }
    });
  }
}
```

```html
<button *appHasRole="'admin'; else noAccess">Delete user</button>
<ng-template #noAccess><span>Read only</span></ng-template>

<!-- Desugared form of the line above -->
<ng-template [appHasRole]="'admin'" [appHasRoleElse]="noAccess">
  <button>Delete user</button>
</ng-template>
```

The microsyntax `*appHasRole="'admin'; else noAccess"` maps `else` to the input named `appHasRoleElse` (selector + capitalized keyword).

For strict template type checking, add a static `ngTemplateContextGuard` when your directive passes a context object to the template.

[Back to Top](#table-of-contents)

### Directive Composition (hostDirectives)
`hostDirectives` applies other standalone directives to a component or directive's host element, as if they were written in its template. This is composition instead of inheritance: you build behavior from small, reusable pieces.

```ts
// shared/directives/tooltip.directive.ts
import { Directive, input } from '@angular/core';

@Directive({
  selector: '[appTooltip]',
  host: { '[attr.title]': 'appTooltip()' }
})
export class TooltipDirective {
  appTooltip = input('');
}
```

```ts
// shared/components/button/button.component.ts
import { Component } from '@angular/core';
import { HighlightDirective } from '@shared/directives/highlight.directive';
import { TooltipDirective } from '@shared/directives/tooltip.directive';

@Component({
  selector: 'app-button',
  hostDirectives: [
    TooltipDirective,                       // no inputs/outputs exposed
    {
      directive: HighlightDirective,
      inputs: ['appHighlight: color'],      // expose and alias an input
      outputs: ['highlightChange']          // expose an output
    }
  ],
  template: `<ng-content />`
})
export class ButtonComponent {}
```

```html
<app-button color="lightgreen" (highlightChange)="log($event)">Save</app-button>
```

Rules to remember:
- Host directives must be standalone.
- Their selectors are ignored; they always apply to the host.
- Inputs and outputs are **not** exposed unless you list them.
- Host directives run before the host component, and the host can `inject()` them (for example `inject(HighlightDirective)`).

[Back to Top](#table-of-contents)

### Dependency Injection in Directives
Directives use the same `inject()` function as components and services. Commonly injected tokens:

| Token | Use |
|-------|-----|
| `ElementRef` | Access the host DOM element. |
| `Renderer2` | Change the DOM in a platform-safe way (works with SSR). |
| `TemplateRef` / `ViewContainerRef` | Create and remove views in structural directives. |
| `DestroyRef` | Run cleanup with `inject(DestroyRef).onDestroy(...)` instead of `ngOnDestroy`. |
| Parent component or directive | Communicate with a host, for example `inject(NgControl, { optional: true })`. |

```ts
import { Directive, DestroyRef, ElementRef, Renderer2, inject } from '@angular/core';

@Directive({ selector: '[appClickOutside]' })
export class ClickOutsideDirective {
  private el = inject(ElementRef<HTMLElement>);
  private renderer = inject(Renderer2);

  constructor() {
    const unlisten = this.renderer.listen('document', 'click', (e: MouseEvent) => {
      if (!this.el.nativeElement.contains(e.target as Node)) {
        console.log('Clicked outside');
      }
    });
    inject(DestroyRef).onDestroy(unlisten);
  }
}
```

[Back to Top](#table-of-contents)

### Testing a Directive
Test a directive through a small host component so you exercise it the way a real template does.

```ts
// highlight.directive.spec.ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { HighlightDirective } from './highlight.directive';

@Component({
  imports: [HighlightDirective],
  template: `<p appHighlight="lightblue">Test</p>`
})
class TestHostComponent {}

describe('HighlightDirective', () => {
  it('applies the color on mouseenter', async () => {
    const fixture = TestBed.createComponent(TestHostComponent);
    await fixture.whenStable();

    const p = fixture.debugElement.query(By.directive(HighlightDirective));
    p.triggerEventHandler('mouseenter');
    await fixture.whenStable();

    expect(p.nativeElement.style.backgroundColor).toBe('lightblue');
  });
});
```

[Back to Top](#table-of-contents)

### Directive Best Practices
- Prefer built-in control flow (`@if`, `@for`, `@switch`) over `*ngIf`, `*ngFor`, and `ngSwitch` in new code.
- Prefer `[class]` / `[style]` bindings over `NgClass` / `NgStyle`.
- Use the `host` property instead of `@HostBinding` / `@HostListener`.
- Use `input()`, `output()`, and `inject()` instead of `@Input()`, `@Output()`, and constructor injection.
- Give custom selectors an app prefix (`appHighlight`) and keep each directive focused on one behavior.
- Keep shared directives in `src/app/shared/directives/` and import them via the `@shared/*` path alias.
- Use `Renderer2` or `afterNextRender` for DOM access so directives stay safe for server-side rendering.
- Reach for `hostDirectives` to compose behavior instead of class inheritance.

### Directive References
- Directives overview: https://angular.dev/guide/directives
- Attribute directives: https://angular.dev/guide/directives/attribute-directives
- Structural directives: https://angular.dev/guide/directives/structural-directives
- Directive composition API: https://angular.dev/guide/directives/directive-composition-api
- Control flow: https://angular.dev/guide/templates/control-flow
- Deferred loading with `@defer`: https://angular.dev/guide/templates/defer
- Host elements and bindings: https://angular.dev/guide/components/host-elements
- Class and style bindings: https://angular.dev/guide/templates/binding#css-class-and-style-property-bindings
- NgOptimizedImage: https://angular.dev/guide/image-optimization
- Angular style guide: https://angular.dev/style-guide

[Back to Top](#table-of-contents)


## Custom Pipes

### What is a Pipe?
A pipe transforms a value for display in a template, using the `|` operator: `{{ total | currency }}`. Angular ships built-in pipes (`DatePipe`, `CurrencyPipe`, `AsyncPipe`, `JsonPipe`, and others), and you can write your own when you need reusable, display-only logic such as filtering or formatting.

[Back to Top](#table-of-contents)

### Generating a Pipe
Use the Angular CLI. It creates the pipe class and a spec file:

```bash
ng generate pipe invoice-payment-filter
# short form
ng g p invoice-payment-filter
```

This produces `invoice-payment-filter.pipe.ts` and `invoice-payment-filter.pipe.spec.ts`.

[Back to Top](#table-of-contents)

### Example: Filtering Invoices by Payment ID
A pure, standalone pipe that filters a list of invoices by a (case-insensitive) payment ID search term.

```ts
// invoice-payment-filter.pipe.ts
import { Pipe, PipeTransform } from '@angular/core';

export interface Invoice {
  id: string;
  paymentId: string;
  amount: number;
}

@Pipe({
  name: 'invoicePaymentFilter',
  pure: true // the default; shown here for clarity
})
export class InvoicePaymentFilterPipe implements PipeTransform {
  transform(invoices: Invoice[] | null | undefined, paymentId: string | null): Invoice[] {
    if (!invoices) {
      return [];
    }

    const term = (paymentId ?? '').trim().toLowerCase();
    if (!term) {
      return invoices;
    }

    return invoices.filter(inv => inv.paymentId.toLowerCase().includes(term));
  }
}
```

How it behaves:
- `null` or `undefined` input returns an empty array, so the template never breaks while data is loading.
- An empty (or whitespace-only) search term returns all invoices.
- Otherwise it returns invoices whose `paymentId` contains the trimmed term, ignoring case.

[Back to Top](#table-of-contents)

### Using the Pipe in a Template
Add the pipe to the component's `imports` array (standalone components are the default):

```ts
// invoice-list.component.ts
import { Component, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Invoice, InvoicePaymentFilterPipe } from '@shared/pipes/invoice-payment-filter.pipe';

@Component({
  selector: 'app-invoice-list',
  imports: [FormsModule, CurrencyPipe, InvoicePaymentFilterPipe],
  template: `
    <input placeholder="Search by payment ID" [(ngModel)]="paymentId" />

    <ul>
      @for (inv of invoices() | invoicePaymentFilter: paymentId; track inv.id) {
        <li>{{ inv.paymentId }}: {{ inv.amount | currency }}</li>
      } @empty {
        <li>No matching invoices.</li>
      }
    </ul>
  `
})
export class InvoiceListComponent {
  invoices = signal<Invoice[]>([]);
  paymentId = '';
}
```

In an older NgModule-based app, mark the pipe `standalone: false` and add it to the module's `declarations` instead (or keep it standalone and add it to the module's `imports`).

Pipe arguments follow a colon, and you can chain pipes: `{{ value | myPipe: arg1 : arg2 | uppercase }}`.

[Back to Top](#table-of-contents)

### Pure vs Impure Pipes
- A **pure** pipe (the default) reruns only when its input value or arguments change **by reference** (or a primitive value changes). That makes it cheap and cacheable.
- Mutating an array in place (`invoices.push(...)`) does **not** change the reference, so a pure pipe will not rerun. Replace the array instead:

```ts
// Good: new reference, the pipe reruns
this.invoices.update(list => [...list, newInvoice]);

// Bad: same reference, the pipe output goes stale
this.invoices().push(newInvoice);
```

- Signals make this natural, since `update()` / `set()` with a new array always produces a new reference.
- Avoid `pure: false`. An impure pipe runs on every change detection cycle, which gets expensive fast, especially with filtering on large lists.

[Back to Top](#table-of-contents)

### Pipes vs computed() Signals vs Server-side Filtering
A pipe is great for small, reusable, display-only transforms. For other cases:

| Situation | Better choice |
|-----------|---------------|
| Filter logic used in one component, or the result is needed in TypeScript too | A `computed()` signal |
| Large lists or data that lives on the server | Filter on the API, for example `GET /orders/{id}/invoices?paymentId=...` |
| Reusable display formatting across many templates | A pipe |

```ts
// The same filter as a computed() signal
invoices = signal<Invoice[]>([]);
paymentId = signal('');

filteredInvoices = computed(() => {
  const term = this.paymentId().trim().toLowerCase();
  return term
    ? this.invoices().filter(inv => inv.paymentId.toLowerCase().includes(term))
    : this.invoices();
});
```

```html
@for (inv of filteredInvoices(); track inv.id) {
  <li>{{ inv.paymentId }}</li>
}
```

[Back to Top](#table-of-contents)

### Testing a Pipe
A pipe is just a class with a `transform` method, so you can test it by instantiating it directly, with no `TestBed` needed.

```ts
// invoice-payment-filter.pipe.spec.ts
import { InvoicePaymentFilterPipe, Invoice } from './invoice-payment-filter.pipe';

describe('InvoicePaymentFilterPipe', () => {
  const pipe = new InvoicePaymentFilterPipe();
  const invoices: Invoice[] = [
    { id: '1', paymentId: 'PAY-ABC-001', amount: 100 },
    { id: '2', paymentId: 'PAY-XYZ-002', amount: 250 }
  ];

  it('returns [] for null input', () => {
    expect(pipe.transform(null, 'abc')).toEqual([]);
  });

  it('returns all invoices for an empty term', () => {
    expect(pipe.transform(invoices, '  ')).toEqual(invoices);
  });

  it('filters case-insensitively', () => {
    expect(pipe.transform(invoices, ' xyz ').map(i => i.id)).toEqual(['2']);
  });
});
```

[Back to Top](#table-of-contents)

### Pipe Best Practices
- Keep pipes **pure and side-effect free**: no HTTP calls, no state changes, no logging in `transform`.
- Return a safe default (like `[]` or `''`) for `null` / `undefined` input.
- Replace arrays and objects instead of mutating them, or use signals, so pure pipes rerun.
- Don't use `pure: false` to work around mutation; fix the data flow instead.
- Prefer a `computed()` signal for one-off logic, and server-side filtering for large datasets.
- Give pipes a clear camelCase name (`invoicePaymentFilter`) and keep shared pipes in `src/app/shared/pipes/`, imported via the `@shared/*` path alias.

### Pipe References
- Pipes overview: https://angular.dev/guide/templates/pipes
- Creating custom pipes: https://angular.dev/guide/templates/pipes#creating-custom-pipes
- Built-in pipes API: https://angular.dev/api#common
- Signals and `computed()`: https://angular.dev/guide/signals

[Back to Top](#table-of-contents)


## TypeScript: interface vs type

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)


## TypeScript for Angular Development
> A practical tour of the TypeScript features you use every day in Angular. For the `interface` vs `type` decision, see [TypeScript: interface vs type](#typescript-interface-vs-type); this section builds on it and does not repeat it.
>
> Versions: Angular 22 requires **TypeScript 6**, which turned `strict` on by default and deprecated `baseUrl` in `tsconfig.json`. The examples below assume both.

### Why TypeScript Matters in Angular
Angular isn't just *written* in TypeScript, it *relies* on it:
- **The template compiler type-checks your HTML.** With `strictTemplates`, a typo like `{{ invoice().totl }}` is a build error, not a blank cell in production.
- **Dependency injection is type-driven.** `inject(InvoiceService)` returns an `InvoiceService`; `inject(APP_CONFIG)` returns whatever the `InjectionToken<T>` says.
- **Signal APIs are generic.** `input<Invoice>()`, `signal<Invoice[]>([])`, and `httpResource<Invoice>()` carry their types all the way into the template.

The mindset shift for a mid-level engineer: **types are a design tool, not paperwork.** If you model the data correctly, the compiler finds whole categories of bugs for you.

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

### Type Narrowing and Discriminated Unions
**Narrowing** is how TypeScript refines a broad type to a specific one inside a branch.

```ts
function format(value: string | number | Date): string {
  if (typeof value === 'string') return value;              // typeof
  if (value instanceof Date) return value.toISOString();     // instanceof
  return value.toFixed(2);                                    // only number is left
}

function hasPaidAt(inv: Invoice | InvoiceDto): boolean {
  return 'paidAt' in inv && inv.paidAt !== null;              // `in` operator
}
```

**Custom type guards** (`x is T`) package a check so you can reuse it, including in RxJS `filter` and `Array.filter`:

```ts
export interface PaidInvoice extends Invoice { status: 'paid'; paidAt: Date; }

export function isPaid(inv: Invoice): inv is PaidInvoice {
  return inv.status === 'paid' && inv.paidAt !== null;
}

const paid = invoices.filter(isPaid);  // PaidInvoice[], so paid[0].paidAt is Date, not Date | null
```

**Discriminated unions** model UI state far better than a bag of booleans (`isLoading`, `hasError`, `data?`) that can contradict each other:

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
      const unreachable: never = state;   // exhaustiveness check: a new status breaks the build here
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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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
    this.errorMessage.set(toMessage(error));                         // see "unknown vs any"
  }
}
```

Rule of thumb: in Angular, reads are signals (`httpResource`/`toSignal`), streams are Observables, and one-shot imperative actions can be `async/await`. Don't wrap every HTTP call in a Promise just out of habit; you lose cancellation.

[Back to Top](#table-of-contents)

### unknown vs any
`any` **turns the type checker off** and spreads silently. `unknown` means "I don't know yet, so you must check before using it".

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

### Path Aliases and Barrel Files
**Path aliases** replace `../../../../shared/...` with `@shared/...`. In TypeScript 6, `baseUrl` is deprecated: drop it and write the folder in each `paths` entry (see [Strict Compiler Settings](#strict-compiler-settings-tsconfig)). The snippet in [Best Practices](#best-practices) still uses `baseUrl`; it works in TS 6 only with `"ignoreDeprecations": "6.0"` and stops working in TS 7.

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)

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

[Back to Top](#table-of-contents)


## Services

_To be documented._

[Back to Top](#table-of-contents)


## Routing

_To be documented._

[Back to Top](#table-of-contents)


## Forms

_To be documented._

[Back to Top](#table-of-contents)


## HTTP Client

_To be documented._

[Back to Top](#table-of-contents)


## State Management

_To be documented._

[Back to Top](#table-of-contents)


## Testing

_To be documented._

[Back to Top](#table-of-contents)


## Deployment

_To be documented._

[Back to Top](#table-of-contents)


## Security

_To be documented._

[Back to Top](#table-of-contents)
