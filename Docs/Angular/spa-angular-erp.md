# SPA (Single Page Application) Development with Angular

> Living reference for all Angular material. Running example: an **ERP (Enterprise Resource Planning)** front end. In this document, **SPA** = Single Page Application.

> Stack used in this guide: **Angular 22** (standalone components, signals, zoneless, strict TypeScript), **ASP.NET Core 10** Web API (minimal APIs + EF Core), **SQL Server 2022**, all running in **Docker / docker-compose**.
> Versions current as of December 2026.


## Table of contents

- [1. Overview](#1-overview)
- [2. Key concepts](#2-key-concepts)
   - [2.1 Modern Angular building blocks (v20–v22)](#21-modern-angular-building-blocks-v20v22)
   - [2.2 ERP front-end architecture](#22-erp-front-end-architecture)
   - [2.3 State management levels](#23-state-management-levels)
   - [2.4 Security model](#24-security-model)
- [3. When to use](#3-when-to-use)
- [4. Practical example: Inventory module](#4-practical-example-inventory-module)
   - [4.1 Angular: application bootstrap](#41-angular-application-bootstrap)
   - [4.2 Routing: lazy feature areas + role guards](#42-routing-lazy-feature-areas--role-guards)
   - [4.3 Auth service, guards and permission directive](#43-auth-service-guards-and-permission-directive)
   - [4.4 HTTP interceptors: auth + errors](#44-http-interceptors-auth--errors)
   - [4.5 Shared contracts](#45-shared-contracts)
   - [4.6 Feature data layer: API service + signal store](#46-feature-data-layer-api-service--signal-store)
   - [4.7 Product list: paging, search (debounced), sort](#47-product-list-paging-search-debounced-sort)
   - [4.8 Product edit: typed reactive form, async validation, concurrency](#48-product-edit-typed-reactive-form-async-validation-concurrency)
   - [4.9 Backend: ASP.NET Core 10 minimal API](#49-backend-aspnet-core-10-minimal-api)
   - [4.10 Containers](#410-containers)
- [5. Common pitfalls](#5-common-pitfalls)
- [6. Quick checklist](#6-quick-checklist)
- [7. NgRx SignalStore](#7-ngrx-signalstore)
   - [7.1 What it is](#71-what-it-is)
   - [7.2 Installation](#72-installation)
   - [7.3 Core building blocks](#73-core-building-blocks)
   - [7.4 Side effects: `rxMethod` and `signalMethod`](#74-side-effects-rxmethod-and-signalmethod)
   - [7.5 Entities](#75-entities)
   - [7.6 Custom features (reuse across ERP modules)](#76-custom-features-reuse-across-erp-modules)
   - [7.7 Inventory example: replacing the hand-written store](#77-inventory-example-replacing-the-hand-written-store)
   - [7.8 Optional: event-driven style (`@ngrx/signals/events`)](#78-optional-event-driven-style-ngrxsignalsevents)
   - [7.9 Testing](#79-testing)
   - [7.10 SignalStore pitfalls](#710-signalstore-pitfalls)
   - [7.11 SignalStore checklist](#711-signalstore-checklist)
- [References](#references)

---

## 1. Overview

A **Single Page Application (SPA)** loads one HTML shell once, then the browser runs a JavaScript application that renders views, handles navigation on the client (History API), and talks to the server only for **data** (usually JSON over HTTP). The server stops being responsible for rendering pages and becomes an **API**.

An **Enterprise Resource Planning (ERP)** system is the classic case where a SPA shines and also where it gets hard:

| ERP characteristic | What it means for the SPA |
|---|---|
| Many business domains (inventory, sales, purchasing, finance, HR) | Split into **lazy-loaded feature areas**, each owned by a team, with clear boundaries |
| Many user roles with different permissions | **Role/permission-based routing, menus and UI actions**; the API stays the real gatekeeper |
| Data-heavy screens (thousands of SKUs, invoices, ledger lines) | **Server-side paging, sorting, filtering**; virtual scrolling; careful change detection |
| Complex data entry with business rules | **Typed forms**, sync + async validation, cross-field rules, "unsaved changes" protection |
| Concurrent users editing the same records | **Optimistic concurrency** (row versions, HTTP 409 handling) |
| Long working sessions | Token refresh, global error handling, state that survives navigation |
| Auditable, consistent UX | Shared design system, shared table/form components, consistent error messages |

The architecture this guide builds toward:

```
 Browser ──► nginx (container "web")
               ├── /            → Angular static bundle (SPA, index.html fallback)
               └── /api/*       → reverse proxy ──► ASP.NET Core API (container "api")
                                                         └──► SQL Server (container "db")
```

Serving the SPA and proxying the API from the **same origin** avoids CORS entirely in production and keeps cookies/tokens simple.

---

## 2. Key concepts

### 2.1 Modern Angular building blocks (v20–v22)

| Concept | What it is | ERP relevance |
|---|---|---|
| **Standalone components** | Components declare their own `imports`; NgModules are no longer needed | Feature areas are just folders of routes + components; lazy loading is trivial |
| **Signals** (`signal`, `computed`, `effect`, `linkedSignal`) | Fine-grained reactive state primitives | Local and feature state without boilerplate; precise re-rendering on big screens |
| **Zoneless change detection** | Default for new apps since v21; no `zone.js`. Re-render is driven by signals, events and `async` pipe | Smaller bundle, predictable performance on data-heavy grids |
| **`OnPush` by default** (v22) | Components only re-check when inputs/signals/events change | Write code assuming this; mutate state via signals, never in place |
| **`resource` / `httpResource`** (stable in v22) | Signal-based async data loading with `value()`, `isLoading()`, `error()`, `reload()` | Lists that re-fetch automatically when filter/page signals change |
| **Functional router guards & resolvers** | `CanMatchFn`, `CanActivateFn`, `CanDeactivateFn` as plain functions using `inject()` | Role checks, unsaved-changes prompts |
| **Functional HTTP interceptors** | `HttpInterceptorFn` registered via `withInterceptors([...])` | Attach tokens, map errors to ProblemDetails, show global toasts, correlation IDs |
| **Component input binding** | `withComponentInputBinding()` binds route params to `input()` signals | `/inventory/products/:id` → `id = input<string>()` |
| **Typed Reactive Forms / Signal Forms** | Strongly typed forms; Signal Forms (`@angular/forms/signals`) became stable in v22 | Validated data entry with compile-time safety |
| **Deferrable views** (`@defer`) | Lazy-load parts of a template on viewport/interaction/idle | Heavy charts or side panels on dashboards |
| **Control flow** (`@if`, `@for`, `@switch`) | Built-in template syntax; `@for` requires `track` | Efficient large lists |

### 2.2 ERP front-end architecture

**Folder structure by domain, not by technical type:**

```
src/app/
├── core/                    # singletons, loaded once
│   ├── auth/                # AuthService, authInterceptor, role guards
│   ├── http/                # errorInterceptor, ProblemDetails mapping
│   ├── layout/              # shell, nav menu (filtered by role)
│   └── notifications/       # toast service
├── shared/                  # reusable, dumb UI pieces
│   ├── data-table/          # generic server-paged table
│   ├── form-field-errors/   # consistent validation messages
│   └── models/              # PagedResult<T>, ProblemDetails
├── features/
│   ├── inventory/           # lazy-loaded
│   │   ├── inventory.routes.ts
│   │   ├── data/            # API service + feature store
│   │   ├── product-list/
│   │   └── product-edit/
│   ├── sales/               # lazy-loaded
│   └── finance/             # lazy-loaded
├── app.config.ts
└── app.routes.ts
```

Rules that keep an ERP codebase healthy:

1. **Features never import from other features.** Shared things move to `shared/` or `core/`. (Enforce with ESLint `@nx/enforce-module-boundaries` or `eslint-plugin-boundaries` if you use Nx or a monorepo.)
2. **Smart vs presentational components.** Pages (route components) fetch data and own state; children receive `input()` and emit `output()`.
3. **One API service per aggregate** (`ProductsApi`, `SalesOrdersApi`), mirroring backend endpoints.
4. **Typed contracts end to end.** Generate TypeScript DTOs from the API's OpenAPI document (e.g. `openapi-typescript`, NSwag or Kiota) so a backend rename breaks the build, not production.

### 2.3 State management levels

| Level | Tool | Example |
|---|---|---|
| Component state | `signal()` in the component | "Is the side panel open?" |
| Feature state | Injectable store service with signals (or NgRx **SignalStore**) | Inventory list filters, current page, selection |
| App/global state | Root services with signals | Current user, permissions, tenant/company, locale |
| Server cache | `httpResource` / `resource` (or TanStack Query for Angular) | Product list, lookups (warehouses, units of measure) |
| URL state | Router query params | `?page=3&search=bolt` so links are shareable and back button works |

Start with plain signal-based services. Reach for NgRx SignalStore (see [section 7](#7-ngrx-signalstore)) when you need standardized patterns across many teams (entities, devtools, plugins). Classic NgRx Store (actions/reducers/effects) is still valid for very large apps with complex cross-feature event flows, but it is rarely the starting point anymore.

### 2.4 Security model

- **Authentication:** OpenID Connect (Entra ID, Keycloak, Duende IdentityServer). For SPAs the current best practice is the **BFF pattern** (backend sets an HttpOnly, SameSite cookie; tokens never reach JavaScript) or, if tokens must live in the browser, Authorization Code + PKCE with in-memory tokens.
- **Authorization:** Roles/permissions come from the token or a `/api/me` endpoint. The SPA uses them to **hide** menus/buttons and **block** routes, but **every API endpoint enforces the same policy**. Client-side checks are UX, not security.

---

## 3. When to use

**A SPA (Angular) is a good fit for an ERP when:**

- Users are authenticated employees working for hours in the app (load cost is paid once).
- Screens are interactive: grids with inline editing, master-detail, multi-step documents (sales order → delivery → invoice).
- You want one API serving the web UI, mobile apps, integrations and reports.
- Several teams work on separate domains (Angular's opinionated structure, DI and strict typing help here more than in lighter frameworks).

**Consider alternatives when:**

- Pages are public and SEO-critical (marketing, product catalog) → use **SSR/SSG** (Angular SSR with hydration) or a server-rendered framework.
- The app is mostly simple CRUD forms for few users → server-rendered Razor Pages or Blazor might be cheaper to build and maintain.
- Teams must deploy domains independently on different release trains → consider **micro frontends** (Native Federation) but only once the monolith's pain is real; they add significant complexity.

---

## 4. Practical example: Inventory module

We build a slice of the ERP: an **Inventory** feature with a **product list** (server-side paging, search, sort) and a **product edit form** (validation, optimistic concurrency, unsaved-changes guard), protected by roles, backed by a .NET API and SQL Server, running in Docker.

### 4.1 Angular: application bootstrap

```ts
// src/app/app.config.ts
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding, withViewTransitions } from '@angular/router';
import { provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';
import { routes } from './app.routes';
import { authInterceptor } from './core/auth/auth.interceptor';
import { errorInterceptor } from './core/http/error.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    // Zoneless is the default since v21: no provideZoneChangeDetection(), no zone.js polyfill.
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding(), withViewTransitions()),
    provideHttpClient(withFetch(), withInterceptors([authInterceptor, errorInterceptor])),
  ],
};
```

### 4.2 Routing: lazy feature areas + role guards

```ts
// src/app/app.routes.ts
import { Routes } from '@angular/router';
import { authGuard, roleGuard } from './core/auth/guards';
import { ShellComponent } from './core/layout/shell.component';

export const routes: Routes = [
  {
    path: '',
    component: ShellComponent,
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', loadComponent: () => import('./features/dashboard/dashboard.component') },
      {
        path: 'inventory',
        canMatch: [roleGuard],                     // canMatch: the chunk is not even downloaded if denied
        data: { roles: ['Inventory.Read'] },
        loadChildren: () => import('./features/inventory/inventory.routes'),
      },
      {
        path: 'sales',
        canMatch: [roleGuard],
        data: { roles: ['Sales.Read'] },
        loadChildren: () => import('./features/sales/sales.routes'),
      },
      {
        path: 'finance',
        canMatch: [roleGuard],
        data: { roles: ['Finance.Read'] },
        loadChildren: () => import('./features/finance/finance.routes'),
      },
    ],
  },
  { path: 'forbidden', loadComponent: () => import('./core/layout/forbidden.component') },
  { path: '**', loadComponent: () => import('./core/layout/not-found.component') },
];
```

```ts
// src/app/features/inventory/inventory.routes.ts
import { Routes } from '@angular/router';
import { roleGuard, unsavedChangesGuard } from '../../core/auth/guards';

export default [
  { path: '', pathMatch: 'full', redirectTo: 'products' },
  { path: 'products', loadComponent: () => import('./product-list/product-list.component') },
  {
    path: 'products/:id',                          // ":id" = "new" or a GUID
    canMatch: [roleGuard],
    data: { roles: ['Inventory.Write'] },
    canDeactivate: [unsavedChangesGuard],
    loadComponent: () => import('./product-edit/product-edit.component'),
  },
] satisfies Routes;
```

> Using `export default` lets `loadComponent`/`loadChildren` skip the `.then(m => m.X)` step. Components must then be `export default class ...`.

### 4.3 Auth service, guards and permission directive

```ts
// src/app/core/auth/auth.service.ts
import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

export interface CurrentUser { id: string; name: string; roles: string[]; }

@Injectable({ providedIn: 'root' })   // in v22 you can write @Service() instead
export class AuthService {
  private http = inject(HttpClient);
  private readonly _user = signal<CurrentUser | null>(null);
  private readonly _token = signal<string | null>(null);   // in memory only; never localStorage

  readonly user = this._user.asReadonly();
  readonly token = this._token.asReadonly();
  readonly isAuthenticated = computed(() => this._user() !== null);

  hasAnyRole(roles: readonly string[]): boolean {
    const mine = this._user()?.roles ?? [];
    return roles.length === 0 || roles.some(r => mine.includes(r));
  }

  /** With a BFF/cookie setup this just asks the backend who we are. */
  async loadSession(): Promise<void> {
    try {
      const me = await firstValueFrom(this.http.get<CurrentUser>('/api/me'));
      this._user.set(me);
    } catch {
      this._user.set(null);
    }
  }

  setToken(token: string | null) { this._token.set(token); }
}
```

```ts
// src/app/core/auth/guards.ts
import { inject } from '@angular/core';
import { CanActivateFn, CanDeactivateFn, CanMatchFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = async () => {
  const auth = inject(AuthService);
  if (!auth.isAuthenticated()) await auth.loadSession();
  return auth.isAuthenticated() ? true : inject(Router).parseUrl('/login');
};

export const roleGuard: CanMatchFn = (route) => {
  const roles = (route.data?.['roles'] as string[] | undefined) ?? [];
  return inject(AuthService).hasAnyRole(roles) ? true : inject(Router).parseUrl('/forbidden');
};

export interface HasUnsavedChanges { hasUnsavedChanges(): boolean; }

export const unsavedChangesGuard: CanDeactivateFn<HasUnsavedChanges> = (component) =>
  !component.hasUnsavedChanges() || confirm('You have unsaved changes. Leave this page?');
```

```ts
// src/app/core/auth/has-role.directive.ts — hide buttons/menu items the user can't use
import { Directive, TemplateRef, ViewContainerRef, effect, inject, input } from '@angular/core';
import { AuthService } from './auth.service';

@Directive({ selector: '[hasRole]' })
export class HasRoleDirective {
  private auth = inject(AuthService);
  private tpl = inject(TemplateRef);
  private vcr = inject(ViewContainerRef);
  readonly hasRole = input.required<string | string[]>();

  constructor() {
    effect(() => {
      const roles = ([] as string[]).concat(this.hasRole());
      this.vcr.clear();
      if (this.auth.hasAnyRole(roles)) this.vcr.createEmbeddedView(this.tpl);
    });
  }
}
// usage: <button *hasRole="'Inventory.Write'">New product</button>
```

### 4.4 HTTP interceptors: auth + errors

```ts
// src/app/core/auth/auth.interceptor.ts
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from './auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  if (!req.url.startsWith('/api')) return next(req);         // never leak tokens to third parties
  const token = inject(AuthService).token();
  const headers: Record<string, string> = { 'X-Correlation-Id': crypto.randomUUID() };
  if (token) headers['Authorization'] = `Bearer ${token}`;
  return next(req.clone({ setHeaders: headers, withCredentials: true }));
};
```

```ts
// src/app/core/http/error.interceptor.ts
import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { NotificationService } from '../notifications/notification.service';

export interface ProblemDetails {
  type?: string; title?: string; status?: number; detail?: string;
  errors?: Record<string, string[]>;   // validation errors from ASP.NET Core
}

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const notify = inject(NotificationService);
  const router = inject(Router);

  return next(req).pipe(
    catchError((err: HttpErrorResponse) => {
      const problem = (err.error ?? {}) as ProblemDetails;
      switch (err.status) {
        case 0:   notify.error('Cannot reach the server. Check your connection.'); break;
        case 401: router.navigateByUrl('/login'); break;
        case 403: notify.error('You do not have permission for this action.'); break;
        case 400:
        case 409:
        case 422: break;   // let the screen handle validation/concurrency itself
        default:  notify.error(problem.title ?? 'Unexpected error. Please try again.');
      }
      return throwError(() => err);
    }),
  );
};
```

### 4.5 Shared contracts

```ts
// src/app/shared/models/paging.ts
export interface PagedResult<T> { items: T[]; totalCount: number; page: number; pageSize: number; }

export interface PageQuery {
  page: number; pageSize: number;
  search?: string; sortBy?: string; sortDir?: 'asc' | 'desc';
}

// src/app/features/inventory/data/product.models.ts
export interface ProductListItem {
  id: string; sku: string; name: string; category: string;
  quantityOnHand: number; reorderLevel: number; unitPrice: number; isActive: boolean;
}

export interface ProductDetail extends ProductListItem {
  description: string | null;
  rowVersion: string;           // base64 of SQL Server rowversion, for optimistic concurrency
}

export type ProductUpsert = Omit<ProductDetail, 'id' | 'rowVersion'> & { rowVersion?: string };
```

### 4.6 Feature data layer: API service + signal store

```ts
// src/app/features/inventory/data/products.api.ts
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ProductDetail, ProductUpsert } from './product.models';

@Injectable({ providedIn: 'root' })
export class ProductsApi {
  private http = inject(HttpClient);
  private base = '/api/inventory/products';

  get(id: string)                      { return this.http.get<ProductDetail>(`${this.base}/${id}`); }
  create(body: ProductUpsert)          { return this.http.post<ProductDetail>(this.base, body); }
  update(id: string, b: ProductUpsert) { return this.http.put<ProductDetail>(`${this.base}/${id}`, b); }
  checkSkuAvailable(sku: string, excludeId?: string) {
    return this.http.get<boolean>(`${this.base}/sku-available`, { params: { sku, excludeId: excludeId ?? '' } });
  }
}
```

```ts
// src/app/features/inventory/data/product-list.store.ts
import { Injectable, computed, signal } from '@angular/core';
import { httpResource } from '@angular/common/http';
import { PagedResult, PageQuery } from '../../../shared/models/paging';
import { ProductListItem } from './product.models';

/** Feature-scoped store: provided in the list component so state resets when the feature is left,
 *  or providedIn: 'root' if you want filters to survive navigation. */
@Injectable()
export class ProductListStore {
  readonly query = signal<PageQuery>({ page: 1, pageSize: 25, sortBy: 'name', sortDir: 'asc' });

  /** Re-fetches automatically whenever query() changes; cancels the previous in-flight request. */
  readonly products = httpResource<PagedResult<ProductListItem>>(() => {
    const q = this.query();
    return {
      url: '/api/inventory/products',
      params: {
        page: q.page, pageSize: q.pageSize,
        search: q.search ?? '', sortBy: q.sortBy ?? '', sortDir: q.sortDir ?? 'asc',
      },
    };
  });

  readonly rows       = computed(() => this.products.value()?.items ?? []);
  readonly total      = computed(() => this.products.value()?.totalCount ?? 0);
  readonly totalPages = computed(() => Math.max(1, Math.ceil(this.total() / this.query().pageSize)));
  readonly lowStock   = computed(() => this.rows().filter(p => p.quantityOnHand <= p.reorderLevel).length);

  setSearch(search: string) { this.query.update(q => ({ ...q, search, page: 1 })); }
  setPage(page: number)     { this.query.update(q => ({ ...q, page })); }
  sort(sortBy: string) {
    this.query.update(q => ({
      ...q, sortBy, page: 1,
      sortDir: q.sortBy === sortBy && q.sortDir === 'asc' ? 'desc' : 'asc',
    }));
  }
}
```

### 4.7 Product list: paging, search (debounced), sort

```ts
// src/app/features/inventory/product-list/product-list.component.ts
import { Component, effect, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { ProductListStore } from '../data/product-list.store';
import { HasRoleDirective } from '../../../core/auth/has-role.directive';

@Component({
  selector: 'erp-product-list',
  imports: [RouterLink, CurrencyPipe, HasRoleDirective],
  providers: [ProductListStore],
  templateUrl: './product-list.component.html',
})
export default class ProductListComponent {
  protected store = inject(ProductListStore);

  // Debounce typing so we don't hit the API on every keystroke.
  protected searchText = signal('');
  private debounced = toSignal(
    toObservable(this.searchText).pipe(debounceTime(300), distinctUntilChanged()),
    { initialValue: '' },
  );

  constructor() {
    effect(() => this.store.setSearch(this.debounced()));
  }
}
```

```html
<!-- src/app/features/inventory/product-list/product-list.component.html -->
<header class="toolbar">
  <h1>Products</h1>
  <input type="search" placeholder="Search SKU or name"
         [value]="searchText()" (input)="searchText.set($any($event.target).value)" />
  <a *hasRole="'Inventory.Write'" routerLink="new" class="btn-primary">New product</a>
</header>

@if (store.lowStock() > 0) {
  <p class="warning">{{ store.lowStock() }} product(s) on this page are at or below reorder level.</p>
}

@if (store.products.error()) {
  <p class="error">Could not load products. <button (click)="store.products.reload()">Retry</button></p>
}

<table [attr.aria-busy]="store.products.isLoading()">
  <thead>
    <tr>
      <th (click)="store.sort('sku')">SKU</th>
      <th (click)="store.sort('name')">Name</th>
      <th>Category</th>
      <th (click)="store.sort('quantityOnHand')" class="num">On hand</th>
      <th (click)="store.sort('unitPrice')" class="num">Price</th>
      <th></th>
    </tr>
  </thead>
  <tbody>
    @for (p of store.rows(); track p.id) {
      <tr [class.low-stock]="p.quantityOnHand <= p.reorderLevel" [class.inactive]="!p.isActive">
        <td>{{ p.sku }}</td>
        <td>{{ p.name }}</td>
        <td>{{ p.category }}</td>
        <td class="num">{{ p.quantityOnHand }}</td>
        <td class="num">{{ p.unitPrice | currency }}</td>
        <td><a *hasRole="'Inventory.Write'" [routerLink]="p.id">Edit</a></td>
      </tr>
    } @empty {
      <tr><td colspan="6">{{ store.products.isLoading() ? 'Loading…' : 'No products found.' }}</td></tr>
    }
  </tbody>
</table>

<nav class="pager">
  <button [disabled]="store.query().page <= 1" (click)="store.setPage(store.query().page - 1)">Previous</button>
  <span>Page {{ store.query().page }} of {{ store.totalPages() }} · {{ store.total() }} items</span>
  <button [disabled]="store.query().page >= store.totalPages()" (click)="store.setPage(store.query().page + 1)">Next</button>
</nav>
```

> In a real ERP, extract the table + pager into a generic `shared/data-table` component (`input()` for columns/rows/total, `output()` for page/sort events) or use **Angular Material `mat-table` + `mat-paginator` + `mat-sort`** in server-side mode. For 10k+ rows on one screen, use **CDK virtual scroll** (`cdk-virtual-scroll-viewport`).
> Bonus: sync `query()` to the URL query params (`router.navigate([], { queryParams, replaceUrl: true })`) so a filtered page can be bookmarked and shared.

### 4.8 Product edit: typed reactive form, async validation, concurrency

```ts
// src/app/features/inventory/product-edit/product-edit.component.ts
import { Component, DestroyRef, effect, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  AbstractControl, AsyncValidatorFn, NonNullableFormBuilder, ReactiveFormsModule,
  ValidationErrors, ValidatorFn, Validators,
} from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { map, of, switchMap, timer } from 'rxjs';
import { ProductsApi } from '../data/products.api';
import { ProductUpsert } from '../data/product.models';
import { HasUnsavedChanges } from '../../../core/auth/guards';
import { ProblemDetails } from '../../../core/http/error.interceptor';

/** Cross-field rule: an inactive product cannot have stock on hand. */
const inactiveNeedsZeroStock: ValidatorFn = (g: AbstractControl): ValidationErrors | null =>
  !g.get('isActive')?.value && (g.get('quantityOnHand')?.value ?? 0) > 0
    ? { inactiveWithStock: true } : null;

@Component({
  selector: 'erp-product-edit',
  imports: [ReactiveFormsModule],
  templateUrl: './product-edit.component.html',
})
export default class ProductEditComponent implements HasUnsavedChanges {
  private fb = inject(NonNullableFormBuilder);
  private api = inject(ProductsApi);
  private router = inject(Router);
  private destroyRef = inject(DestroyRef);

  /** Bound from the route param ":id" thanks to withComponentInputBinding(). */
  readonly id = input.required<string>();

  protected saving = signal(false);
  protected serverError = signal<string | null>(null);
  private rowVersion: string | undefined;

  protected form = this.fb.group({
    sku:            ['', [Validators.required, Validators.pattern(/^[A-Z0-9-]{3,20}$/)], [this.skuAvailable()]],
    name:           ['', [Validators.required, Validators.maxLength(120)]],
    description:    this.fb.control<string | null>(null),
    category:       ['', Validators.required],
    unitPrice:      [0, [Validators.required, Validators.min(0)]],
    quantityOnHand: [0, [Validators.required, Validators.min(0)]],
    reorderLevel:   [0, [Validators.required, Validators.min(0)]],
    isActive:       [true],
  }, { validators: inactiveNeedsZeroStock, updateOn: 'blur' });

  get isNew() { return this.id() === 'new'; }

  constructor() {
    // Load the record whenever the id changes (also handles navigating between records).
    effect(() => {
      const id = this.id();
      if (id === 'new') return;
      this.api.get(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe(p => {
        this.rowVersion = p.rowVersion;
        this.form.reset(p);                 // reset → pristine, so the unsaved guard stays quiet
      });
    });
  }

  hasUnsavedChanges() { return this.form.dirty && !this.saving(); }

  save() {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.form.pending) return;

    const body: ProductUpsert = { ...this.form.getRawValue(), rowVersion: this.rowVersion };
    const request$ = this.isNew ? this.api.create(body) : this.api.update(this.id(), body);

    this.saving.set(true);
    this.serverError.set(null);
    request$.subscribe({
      next: () => { this.form.markAsPristine(); this.router.navigate(['/inventory/products']); },
      error: (err: HttpErrorResponse) => {
        this.saving.set(false);
        const problem = err.error as ProblemDetails;
        if (err.status === 409) {
          this.serverError.set('Someone else changed this product. Reload to see the latest version.');
        } else if (err.status === 400 && problem?.errors) {
          // Map server-side validation errors onto the matching controls.
          for (const [field, messages] of Object.entries(problem.errors)) {
            const key = field.charAt(0).toLowerCase() + field.slice(1);
            this.form.get(key)?.setErrors({ server: messages.join(' ') });
          }
        }
      },
    });
  }

  private skuAvailable(): AsyncValidatorFn {
    return (ctrl: AbstractControl) =>
      !ctrl.value ? of(null) : timer(300).pipe(
        switchMap(() => this.api.checkSkuAvailable(ctrl.value, this.isNew ? undefined : this.id())),
        map(ok => (ok ? null : { skuTaken: true })),
      );
  }
}
```

```html
<!-- src/app/features/inventory/product-edit/product-edit.component.html -->
<h1>{{ isNew ? 'New product' : 'Edit product' }}</h1>

@if (serverError(); as msg) { <p class="error" role="alert">{{ msg }}</p> }

<form [formGroup]="form" (ngSubmit)="save()" novalidate>
  <label>SKU
    <input formControlName="sku" autocomplete="off" />
  </label>
  @let sku = form.controls.sku;
  @if (sku.touched && sku.errors; as e) {
    <small class="error">
      @if (e['required']) { SKU is required. }
      @if (e['pattern']) { Use 3–20 uppercase letters, digits or dashes. }
      @if (e['skuTaken']) { This SKU already exists. }
      @if (e['server']) { {{ e['server'] }} }
    </small>
  }
  @if (sku.pending) { <small>Checking SKU…</small> }

  <label>Name <input formControlName="name" /></label>
  <label>Category <input formControlName="category" /></label>
  <label>Unit price <input type="number" step="0.01" formControlName="unitPrice" /></label>
  <label>On hand <input type="number" formControlName="quantityOnHand" /></label>
  <label>Reorder level <input type="number" formControlName="reorderLevel" /></label>
  <label><input type="checkbox" formControlName="isActive" /> Active</label>
  <label>Description <textarea formControlName="description"></textarea></label>

  @if (form.errors?.['inactiveWithStock']) {
    <p class="error">An inactive product must have zero stock on hand.</p>
  }

  <button type="submit" [disabled]="saving()">{{ saving() ? 'Saving…' : 'Save' }}</button>
</form>
```

> In a real ERP, wrap the error block into a reusable `<erp-field-errors [control]="...">` component with a central message dictionary (and i18n), so every screen speaks the same language.

**Signal Forms alternative (stable since v22).** New code can use `@angular/forms/signals`, where the model *is* a signal and validation is a schema:

```ts
import { form, FormField, required, min } from '@angular/forms/signals';

protected model = signal({ sku: '', name: '', unitPrice: 0 });
protected productForm = form(this.model, (p) => {
  required(p.sku,  { message: 'SKU is required' });
  required(p.name, { message: 'Name is required' });
  min(p.unitPrice, 0);
});
// template: <input [formField]="productForm.sku" />
//           @if (productForm.sku().invalid() && productForm.sku().touched()) { ... }
```

Typed Reactive Forms remain fully supported and are what most existing ERP codebases use, so you should know both. Pick one per project to keep things consistent.

### 4.9 Backend: ASP.NET Core 10 minimal API

```csharp
// Api/Program.cs
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ErpDb>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Erp")));
builder.Services.AddProblemDetails();            // RFC 7807 errors the SPA can parse
builder.Services.AddOpenApi();                   // /openapi/v1.json → generate TS clients from it
builder.Services.AddValidation();                // .NET 10 built-in DataAnnotations validation for minimal APIs
builder.Services.AddAuthentication().AddJwtBearer();   // configure Authority/Audience via appsettings / env
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Inventory.Read",  p => p.RequireRole("Inventory.Read", "Inventory.Write"))
    .AddPolicy("Inventory.Write", p => p.RequireRole("Inventory.Write"));
builder.Services.AddHealthChecks().AddDbContextCheck<ErpDb>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.MapHealthChecks("/health");

var products = app.MapGroup("/api/inventory/products").RequireAuthorization("Inventory.Read");

products.MapGet("/", async (ErpDb db, int page = 1, int pageSize = 25,
                            string? search = null, string? sortBy = "name", string? sortDir = "asc") =>
{
    pageSize = Math.Clamp(pageSize, 1, 200);                // never trust the client's page size
    var q = db.Products.AsNoTracking();

    if (!string.IsNullOrWhiteSpace(search))
        q = q.Where(p => p.Sku.Contains(search) || p.Name.Contains(search));

    var desc = sortDir == "desc";
    q = sortBy switch                                       // whitelist sortable columns
    {
        "sku"            => desc ? q.OrderByDescending(p => p.Sku)            : q.OrderBy(p => p.Sku),
        "quantityOnHand" => desc ? q.OrderByDescending(p => p.QuantityOnHand) : q.OrderBy(p => p.QuantityOnHand),
        "unitPrice"      => desc ? q.OrderByDescending(p => p.UnitPrice)      : q.OrderBy(p => p.UnitPrice),
        _                => desc ? q.OrderByDescending(p => p.Name)           : q.OrderBy(p => p.Name),
    };

    var total = await q.CountAsync();
    var items = await q.Skip((page - 1) * pageSize).Take(pageSize)
        .Select(p => new ProductListItem(p.Id, p.Sku, p.Name, p.Category,
                                         p.QuantityOnHand, p.ReorderLevel, p.UnitPrice, p.IsActive))
        .ToListAsync();

    return new PagedResult<ProductListItem>(items, total, page, pageSize);
});

products.MapGet("/{id:guid}", async Task<Results<Ok<ProductDetail>, NotFound>> (Guid id, ErpDb db) =>
    await db.Products.AsNoTracking().Where(p => p.Id == id).Select(p => p.ToDetail()).FirstOrDefaultAsync()
        is { } dto ? TypedResults.Ok(dto) : TypedResults.NotFound());

products.MapGet("/sku-available", async (string sku, Guid? excludeId, ErpDb db) =>
    !await db.Products.AnyAsync(p => p.Sku == sku && p.Id != excludeId));

products.MapPost("/", async (ProductUpsert dto, ErpDb db) =>
{
    var entity = new Product { Id = Guid.NewGuid() };
    dto.ApplyTo(entity);
    db.Products.Add(entity);
    await db.SaveChangesAsync();
    return TypedResults.Created($"/api/inventory/products/{entity.Id}", entity.ToDetail());
}).RequireAuthorization("Inventory.Write");

products.MapPut("/{id:guid}", async Task<Results<Ok<ProductDetail>, NotFound, Conflict<ProblemDetailsLite>>>
    (Guid id, ProductUpsert dto, ErpDb db) =>
{
    var entity = await db.Products.FindAsync(id);
    if (entity is null) return TypedResults.NotFound();

    // Tell EF which version the client saw; SaveChanges adds "WHERE RowVersion = @original".
    db.Entry(entity).Property(p => p.RowVersion).OriginalValue = Convert.FromBase64String(dto.RowVersion ?? "");
    dto.ApplyTo(entity);

    try { await db.SaveChangesAsync(); }
    catch (DbUpdateConcurrencyException)
    {
        return TypedResults.Conflict(new ProblemDetailsLite("Concurrency conflict", 409,
            "The product was modified by another user."));
    }
    return TypedResults.Ok(entity.ToDetail());
}).RequireAuthorization("Inventory.Write");

app.MapGet("/api/me", (System.Security.Claims.ClaimsPrincipal u) => new
{
    id    = u.FindFirst("sub")?.Value,
    name  = u.Identity?.Name,
    roles = u.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value),
}).RequireAuthorization();

app.Run();
```

```csharp
// Api/Inventory.cs — entity, DbContext, DTOs
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

public class Product
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Category { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int QuantityOnHand { get; set; }
    public int ReorderLevel { get; set; }
    public bool IsActive { get; set; } = true;
    [Timestamp] public byte[] RowVersion { get; set; } = [];       // SQL Server rowversion
}

public class ErpDb(DbContextOptions<ErpDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Product>(e =>
        {
            e.ToTable("Products", "inventory");                  // one schema per ERP domain
            e.HasIndex(p => p.Sku).IsUnique();
            e.HasIndex(p => p.Name);                             // supports search + sort
            e.Property(p => p.Sku).HasMaxLength(20);
            e.Property(p => p.Name).HasMaxLength(120);
            e.Property(p => p.UnitPrice).HasPrecision(18, 2);
        });
    }
}

public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize);
public record ProductListItem(Guid Id, string Sku, string Name, string Category,
                              int QuantityOnHand, int ReorderLevel, decimal UnitPrice, bool IsActive);
public record ProductDetail(Guid Id, string Sku, string Name, string? Description, string Category,
                            int QuantityOnHand, int ReorderLevel, decimal UnitPrice, bool IsActive, string RowVersion);
public record ProblemDetailsLite(string Title, int Status, string Detail);

public record ProductUpsert(
    [Required, RegularExpression("^[A-Z0-9-]{3,20}$")] string Sku,
    [Required, MaxLength(120)] string Name,
    string? Description,
    [Required] string Category,
    [Range(0, double.MaxValue)] decimal UnitPrice,
    [Range(0, int.MaxValue)] int QuantityOnHand,
    [Range(0, int.MaxValue)] int ReorderLevel,
    bool IsActive,
    string? RowVersion)
{
    public void ApplyTo(Product p)
    {
        p.Sku = Sku; p.Name = Name; p.Description = Description; p.Category = Category;
        p.UnitPrice = UnitPrice; p.QuantityOnHand = QuantityOnHand;
        p.ReorderLevel = ReorderLevel; p.IsActive = IsActive;
    }
}

public static class ProductMapping
{
    public static ProductDetail ToDetail(this Product p) => new(p.Id, p.Sku, p.Name, p.Description, p.Category,
        p.QuantityOnHand, p.ReorderLevel, p.UnitPrice, p.IsActive, Convert.ToBase64String(p.RowVersion));
}
```

> ASP.NET Core serializes to **camelCase** JSON by default, which matches the TypeScript interfaces. Validation failures from `AddValidation()` come back as a 400 `ValidationProblemDetails` with an `errors` dictionary, which the edit form maps onto controls.
> In a production ERP, put stock **movements** in their own table (receipts, issues, transfers, adjustments) and derive `QuantityOnHand` from them, instead of letting users edit stock directly. It is editable here only to keep the example small.

### 4.10 Containers

**Angular image (build with Node, serve with nginx):**

```dockerfile
# web/Dockerfile
FROM node:24-alpine AS build
WORKDIR /src
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
RUN npx ng build --configuration production

FROM nginx:1.27-alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /src/dist/erp-web/browser /usr/share/nginx/html
EXPOSE 80
```

```nginx
# web/nginx.conf
server {
  listen 80;
  root /usr/share/nginx/html;

  # API → .NET container (same origin, no CORS)
  location /api/ {
    proxy_pass http://api:8080;
    proxy_set_header Host $host;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
  }

  # Hashed bundles can be cached forever
  location ~* \.(js|css|woff2|svg|png)$ {
    add_header Cache-Control "public, max-age=31536000, immutable";
    try_files $uri =404;
  }

  # SPA fallback: deep links like /inventory/products/123 must return index.html
  location / {
    add_header Cache-Control "no-cache";
    try_files $uri $uri/ /index.html;
  }
}
```

**API image:**

```dockerfile
# api/Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Api.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID                      # non-root user provided by the official images
EXPOSE 8080                        # default ASP.NET Core port in containers since .NET 8
ENTRYPOINT ["dotnet", "Api.dll"]
```

**Compose:**

```yaml
# docker-compose.yml
services:
  db:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      ACCEPT_EULA: "Y"
      MSSQL_SA_PASSWORD: ${SA_PASSWORD:?set SA_PASSWORD in .env}
    volumes:
      - sqldata:/var/opt/mssql
    healthcheck:
      test: ["CMD-SHELL", "/opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P \"$$MSSQL_SA_PASSWORD\" -Q 'SELECT 1' || exit 1"]
      interval: 10s
      retries: 10
      start_period: 20s

  api:
    build: ./api
    environment:
      ASPNETCORE_ENVIRONMENT: Development
      ConnectionStrings__Erp: "Server=db;Database=Erp;User Id=sa;Password=${SA_PASSWORD};TrustServerCertificate=True"
    depends_on:
      db:
        condition: service_healthy

  web:
    build: ./web
    ports:
      - "8080:80"                  # open http://localhost:8080
    depends_on:
      - api

volumes:
  sqldata:
```

**Local development loop** (fast rebuilds without containers for the front end):

```jsonc
// web/proxy.conf.json → `ng serve --proxy-config proxy.conf.json`
{ "/api": { "target": "http://localhost:5080", "secure": false } }
```

Run `docker compose up db api` and `ng serve` side by side, so Angular hot-reloads while the API and database run in containers. Apply EF Core migrations with `dotnet ef database update` locally or a dedicated migration job/container in CI; avoid `Database.Migrate()` at startup when several API replicas run.

---

## 5. Common pitfalls

| Pitfall | Why it hurts in an ERP | Fix |
|---|---|---|
| Trusting client-side role checks | Anyone can call the API with DevTools | Enforce the same policies on every endpoint; client checks are UX only |
| Using `canActivate` for lazy features | The chunk still downloads for unauthorized users | Use `canMatch` on lazy routes |
| Loading full tables client-side | 50k products freeze the browser and the network | Server-side paging/sort/filter; cap `pageSize` on the server |
| Sorting by arbitrary client strings | Injection risk or runtime errors in dynamic LINQ | Whitelist sortable columns (`switch` on `sortBy`) |
| No optimistic concurrency | "Last write wins" silently loses another user's changes | `rowversion` + send it back + handle 409 in the UI |
| Tokens in `localStorage` | Any XSS steals long-lived credentials | BFF with HttpOnly cookies, or in-memory tokens + refresh |
| One giant `shared` or `core` | Everything depends on everything; slow builds | Domain folders, boundary lint rules, small shared libraries |
| Feature-to-feature imports | Sales breaks when Inventory changes | Move common code to `shared`, communicate via the API or URL |
| Mutating arrays/objects in place | With OnPush/zoneless, the view doesn't update | Always `signal.update(x => ({ ...x, ... }))` / new arrays |
| Missing `track` (or `track $index`) on big lists | DOM re-created on every refresh | `track item.id` |
| `effect()` used to sync state everywhere | Hidden update loops, hard to debug | Prefer `computed()`/`linkedSignal()`; keep `effect()` for side effects (DOM, logging, bridging APIs) |
| Unhandled subscriptions | Memory leaks in long sessions | `takeUntilDestroyed()`, `toSignal()`, `httpResource` |
| No SPA fallback on the web server | Refreshing `/inventory/products/123` returns 404 | `try_files $uri /index.html` |
| Caching `index.html` | Users run an old app against a new API after deploy | `no-cache` for `index.html`, long cache for hashed bundles |
| Duplicated DTOs by hand | Front end and API drift silently | Generate TS types from OpenAPI in CI |
| No "unsaved changes" guard | Users lose half-filled sales orders | `CanDeactivateFn` + `beforeunload` listener |
| Decimal math in JS for money | `0.1 + 0.2 !== 0.3` in totals | Compute financial totals on the server (C# `decimal`); format only in the client |
| Hard-coded locale/currency | Multi-company / multi-country ERPs break | Angular i18n, `LOCALE_ID`, currency per company from settings |

---

## 6. Quick checklist

**Architecture**
- [ ] Domain-based folders: `core/`, `shared/`, `features/<domain>/`
- [ ] Every feature lazy-loaded via `loadChildren` / `loadComponent`
- [ ] Boundary rules: no feature-to-feature imports
- [ ] TypeScript `strict: true`, `strictTemplates: true`

**Routing & security**
- [ ] `canMatch` + role data on lazy routes; `CanDeactivateFn` on edit screens
- [ ] Menus and buttons filtered by permission (`*hasRole`)
- [ ] API enforces the same authorization policies
- [ ] Tokens out of `localStorage` (BFF cookies or in-memory)

**Data & state**
- [ ] Signals for component/feature state; `httpResource` for server data
- [ ] List state (page, filters, sort) in a feature store and mirrored to the URL
- [ ] Server-side paging, filtering, whitelisted sorting, capped page size
- [ ] DTOs generated from OpenAPI

**Forms**
- [ ] Typed Reactive Forms or Signal Forms, one approach per project
- [ ] Sync, async and cross-field validation, with the same rules repeated on the server
- [ ] Server `ValidationProblemDetails` mapped onto form controls
- [ ] Optimistic concurrency with `rowversion` and a 409 message

**HTTP**
- [ ] Auth interceptor (only for `/api`), correlation ID header
- [ ] Error interceptor: 0/401/403/5xx global, 400/409 left to the screen
- [ ] ProblemDetails returned consistently by the API

**Performance**
- [ ] Zoneless + OnPush assumptions respected (immutable updates)
- [ ] `@for ... track item.id`; virtual scroll for very long lists
- [ ] `@defer` for heavy widgets (charts, side panels)
- [ ] Bundle budgets in `angular.json`; check with `ng build --stats-json`

**Containers**
- [ ] Multi-stage Dockerfiles (Node → nginx, SDK → ASP.NET runtime)
- [ ] nginx: SPA fallback, `/api` proxy, correct cache headers
- [ ] API runs as non-root on port 8080, with `/health` endpoint
- [ ] Compose: DB healthcheck + `depends_on: condition: service_healthy`, secrets from `.env`
- [ ] Migrations run as a separate step, not at app startup

---

## 7. NgRx SignalStore

> Version covered: **`@ngrx/signals` 22.x** (requires Angular 22, TypeScript 6). API names below were checked against the published 22.0.1 package typings.

### 7.1 What it is

**NgRx SignalStore** is a state-management library built on Angular signals. A store is an injectable class you compose from small **features** (`withState`, `withComputed`, `withMethods`, …) instead of writing actions, reducers and selectors. It sits between "a plain service with signals" (section 2.3) and classic NgRx Store:

| | Plain signal service | **SignalStore** | Classic NgRx Store |
|---|---|---|---|
| Boilerplate | Lowest | Low | High (actions, reducers, effects, selectors) |
| Structure enforced across teams | None | Yes (feature composition, protected state) | Yes |
| Entity helpers (normalized collections) | Manual | `withEntities` | `@ngrx/entity` |
| Reusable cross-cutting logic | Inheritance / helpers | **Custom features** (`signalStoreFeature`) | Meta-reducers, shared effects |
| Event-driven (Flux) style | No | Optional (`@ngrx/signals/events`) | Always |
| Scope | Root or component | Root **or** component/route | Global only |
| DevTools | No | Via `@angular-architects/ngrx-toolkit` (`withDevtools`) | Built-in |

**Pick SignalStore** when several screens and teams need the same patterns (loading/error flags, entities, paging, CRUD) and you want them standardized. For a one-off screen, a plain signal service is enough.

### 7.2 Installation

```bash
npm install @ngrx/signals            # core + entities + events + rxjs-interop + testing (secondary entry points)
npm install @ngrx/operators          # tapResponse, used with rxMethod
# optional
npm install @angular-architects/ngrx-toolkit   # withDevtools, withStorageSync, withUndoRedo, ...
```

| Import path | Contents |
|---|---|
| `@ngrx/signals` | `signalStore`, `signalState`, `withState`, `withComputed`, `withMethods`, `withProps`, `withHooks`, `withLinkedState`, `withFeature`, `signalStoreFeature`, `patchState`, `getState`, `watchState`, `signalMethod`, `type`, `deepComputed` |
| `@ngrx/signals/entities` | `withEntities`, `entityConfig`, `setAllEntities`, `addEntity`, `updateEntity`, `upsertEntity`, `removeEntity`, … |
| `@ngrx/signals/rxjs-interop` | `rxMethod` |
| `@ngrx/signals/events` | `eventGroup`, `event`, `withReducer`, `on`, `withEventHandlers`, `injectDispatch`, `Events`, `provideDispatcher` |
| `@ngrx/signals/testing` | `unprotected` |
| `@ngrx/signals/resource` | Experimental helpers around `resource`/`httpResource` (keep previous value while loading/erroring) |

### 7.3 Core building blocks

A store is created with `signalStore(config?, ...features)`. **Features run in order**, and each one can use everything defined before it.

```ts
import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withHooks, withMethods, withProps, withState } from '@ngrx/signals';

type CounterState = { count: number; step: number };

export const CounterStore = signalStore(
  { providedIn: 'root' },                         // omit to provide it per component/route
  withState<CounterState>({ count: 0, step: 1 }), // each key becomes a (deep) signal: store.count()
  withProps(() => ({ logger: inject(LoggerService) })),            // non-state members (services, observables)
  withComputed(({ count, step }) => ({
    next: computed(() => count() + step()),
  })),
  withMethods((store) => ({
    increment() { patchState(store, (s) => ({ count: s.count + s.step })); },
    setStep(step: number) { patchState(store, { step }); },
  })),
  withHooks({
    onInit(store) { store.logger.log('CounterStore created'); },
    onDestroy(store) { store.logger.log('CounterStore destroyed'); },
  }),
);
```

| Feature | Purpose | Key rules |
|---|---|---|
| `withState(initial)` | Declares state. Each property becomes a signal; nested objects become **deep signals** (`store.filter.search()`). | State must be an object literal at the top level. Keep it serializable (no class instances, no functions). |
| `withComputed(store => ({...}))` | Derived signals. | Return `computed(...)`, or a plain function since v19 (wrapped automatically). |
| `withMethods(store => ({...}))` | Public (or private) operations that change state or trigger side effects. | Use `inject()` inside the factory for services. |
| `withProps(store => ({...}))` | Extra members that are **not** state: injected services, observables, resources. | Good place for `httpResource` or `toObservable(...)`. |
| `withLinkedState(store => ({...}))` | State that **resets** when a source changes (built on `linkedSignal`). | E.g. selected item resets when the list changes. |
| `withHooks({ onInit, onDestroy })` | Lifecycle. `onInit` runs in an injection context. | Start loading here, or use the factory form `withHooks(store => ({ onInit() {...} }))` to share injected values. |
| `withFeature(store => feature)` | Pass store members into a custom feature as arguments. | Lets a generic feature call store-specific methods. |

**Updating state:** `patchState(store, partial | updaterFn, ...more)`. Updates are immutable (spread, never mutate). Several updaters can be passed and are applied in order.

**Protected state (default):** state can only be patched **inside** the store. Components call methods, not `patchState`. You can opt out with `signalStore({ protectedState: false }, ...)`, but keep the default in an ERP so all writes go through named methods.

**Private members:** any state key, computed, prop or method whose name starts with `_` is private to the store (not visible to consumers).

**Reading the whole state:** `getState(store)` returns a snapshot; `watchState(store, state => ...)` runs on every change (useful for logging or persisting).

### 7.4 Side effects: `rxMethod` and `signalMethod`

Both create a method that accepts a **static value, a signal, a computation function or (rxMethod only) an observable**. When given a signal/function, the method re-runs every time it changes, and stops automatically when the store (or calling component) is destroyed.

```ts
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { signalMethod } from '@ngrx/signals';
import { tapResponse } from '@ngrx/operators';
import { debounceTime, distinctUntilChanged, pipe, switchMap, tap } from 'rxjs';

withMethods((store, api = inject(ProductsApi)) => ({
  // RxJS power: debounce, cancel previous request, error handling.
  searchProducts: rxMethod<string>(
    pipe(
      debounceTime(300),
      distinctUntilChanged(),
      tap(() => patchState(store, { isLoading: true })),
      switchMap((term) => api.search(term).pipe(
        tapResponse({
          next: (items) => patchState(store, { items, isLoading: false }),
          error: (e: unknown) => patchState(store, { error: String(e), isLoading: false }),
        }),
      )),
    ),
  ),

  // No RxJS: simple synchronous reaction to a value.
  logPage: signalMethod<number>((page) => console.log('page', page)),
}));

// usage in a component:
// store.searchProducts(this.searchText);                 // signal: re-runs on every change
// store.searchProducts(() => this.form.value.term ?? ''); // computation function (v21+)
// store.searchProducts('bolt');                          // one-off value
```

| Use | When |
|---|---|
| `rxMethod` | Async work needing operators: debounce, `switchMap` (cancel stale), `exhaustMap` (ignore double submit), retries |
| `signalMethod` | Synchronous side effects driven by a signal, without RxJS |
| `withProps` + `httpResource` | Simple read-only loading where the request is a pure function of signals |

### 7.5 Entities

`withEntities<T>()` adds normalized collection state: `entityMap` (dictionary), `ids` (order) and the computed `entities` (array). Entity updaters are passed to `patchState`.

```ts
import { entityConfig, withEntities, setAllEntities, updateEntity, upsertEntity, removeEntity } from '@ngrx/signals/entities';
import { type } from '@ngrx/signals';

// Reusable config: entity type, collection name and id selector in one place.
const productConfig = entityConfig({
  entity: type<ProductListItem>(),
  collection: 'product',             // → productEntityMap, productIds, productEntities()
  selectId: (p) => p.id,             // optional when the key is "id"
});

withEntities(productConfig),
// ...
patchState(store, setAllEntities(items, productConfig));
patchState(store, updateEntity({ id, changes: { quantityOnHand: 10 } }, productConfig));
patchState(store, upsertEntity(saved, productConfig));
patchState(store, removeEntity(id, productConfig));
```

Without a `collection`, the members are simply `entities()`, `entityMap()`, `ids()`. Named collections let one store hold several (e.g. `product` and `warehouse`).

### 7.6 Custom features (reuse across ERP modules)

The biggest win in an ERP: write a pattern once, apply it to Inventory, Sales, Finance.

```ts
// src/app/shared/state/with-request-status.ts
import { computed } from '@angular/core';
import { signalStoreFeature, withComputed, withState } from '@ngrx/signals';

export type RequestStatus = 'idle' | 'pending' | 'fulfilled' | { error: string };

export function withRequestStatus() {
  return signalStoreFeature(
    withState<{ requestStatus: RequestStatus }>({ requestStatus: 'idle' }),
    withComputed(({ requestStatus }) => ({
      isPending:   computed(() => requestStatus() === 'pending'),
      isFulfilled: computed(() => requestStatus() === 'fulfilled'),
      error:       computed(() => { const s = requestStatus(); return typeof s === 'object' ? s.error : null; }),
    })),
  );
}

// State updaters: plain functions returning a partial state, used with patchState.
export const setPending   = () => ({ requestStatus: 'pending' as const });
export const setFulfilled = () => ({ requestStatus: 'fulfilled' as const });
export const setError     = (error: string) => ({ requestStatus: { error } });
```

```ts
// src/app/shared/state/with-paging.ts — server-side paging/sort/search state for any list
import { computed } from '@angular/core';
import { patchState, signalStoreFeature, withComputed, withMethods, withState } from '@ngrx/signals';

export type PagingState = {
  query: { page: number; pageSize: number; search: string; sortBy: string; sortDir: 'asc' | 'desc' };
  totalCount: number;
};

export function withPaging(defaults: Partial<PagingState['query']> = {}) {
  return signalStoreFeature(
    withState<PagingState>({
      query: { page: 1, pageSize: 25, search: '', sortBy: 'name', sortDir: 'asc', ...defaults },
      totalCount: 0,
    }),
    withComputed(({ query, totalCount }) => ({
      totalPages: computed(() => Math.max(1, Math.ceil(totalCount() / query.pageSize()))),
    })),
    withMethods((store) => ({
      setPage(page: number)     { patchState(store, (s) => ({ query: { ...s.query, page } })); },
      setSearch(search: string) { patchState(store, (s) => ({ query: { ...s.query, search, page: 1 } })); },
      sort(sortBy: string) {
        patchState(store, (s) => ({
          query: {
            ...s.query, sortBy, page: 1,
            sortDir: s.query.sortBy === sortBy && s.query.sortDir === 'asc' ? 'desc' : 'asc',
          },
        }));
      },
    })),
  );
}
```

A feature can **require** members from the store it is used in by declaring an input type:

```ts
import { type, signalStoreFeature, withMethods } from '@ngrx/signals';

// Only usable in stores that have a `query` state slice.
export function withQueryLogging() {
  return signalStoreFeature(
    { state: type<{ query: unknown }>() },
    withMethods((store) => ({ logQuery() { console.log(store.query()); } })),
  );
}
```

### 7.7 Inventory example: replacing the hand-written store

This replaces `ProductListStore` from section 4.6 with a SignalStore that composes the custom features above. The component code barely changes.

```ts
// src/app/features/inventory/data/product-list.store.ts
import { computed, inject } from '@angular/core';
import { patchState, signalStore, type, withComputed, withHooks, withMethods } from '@ngrx/signals';
import { entityConfig, setAllEntities, updateEntity, withEntities } from '@ngrx/signals/entities';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { tapResponse } from '@ngrx/operators';
import { HttpClient } from '@angular/common/http';
import { pipe, switchMap, tap } from 'rxjs';
import { PagedResult } from '../../../shared/models/paging';
import { ProductListItem } from './product.models';
import { withPaging, PagingState } from '../../../shared/state/with-paging';
import { setError, setFulfilled, setPending, withRequestStatus } from '../../../shared/state/with-request-status';

const productConfig = entityConfig({ entity: type<ProductListItem>(), collection: 'product' });

export const ProductListStore = signalStore(
  // No providedIn → provided in the route/component, so state is dropped when leaving Inventory.
  withEntities(productConfig),
  withPaging({ sortBy: 'name' }),
  withRequestStatus(),

  withComputed(({ productEntities }) => ({
    lowStockCount: computed(() => productEntities().filter((p) => p.quantityOnHand <= p.reorderLevel).length),
  })),

  withMethods((store, http = inject(HttpClient)) => ({
    /** Loads a page; switchMap cancels the previous request when the query changes quickly. */
    load: rxMethod<PagingState['query']>(
      pipe(
        tap(() => patchState(store, setPending())),
        switchMap((q) =>
          http.get<PagedResult<ProductListItem>>('/api/inventory/products', { params: { ...q } }).pipe(
            tapResponse({
              next: (res) => patchState(store,
                setAllEntities(res.items, productConfig),
                { totalCount: res.totalCount },
                setFulfilled()),
              error: () => patchState(store, setError('Could not load products.')),
            }),
          ),
        ),
      ),
    ),

    /** Optimistic local update after a successful stock adjustment elsewhere. */
    applyStockChange(id: string, quantityOnHand: number) {
      patchState(store, updateEntity({ id, changes: { quantityOnHand } }, productConfig));
    },
  })),

  withHooks({
    onInit(store) {
      // Passing the signal makes load() re-run whenever page/search/sort changes.
      store.load(store.query);
    },
  }),
);
```

```ts
// product-list.component.ts (changes only)
@Component({
  selector: 'erp-product-list',
  imports: [RouterLink, CurrencyPipe, HasRoleDirective],
  providers: [ProductListStore],     // one instance per visit to the page
  templateUrl: './product-list.component.html',
})
export default class ProductListComponent {
  protected store = inject(ProductListStore);
  // debounced searchText → store.setSearch(...) exactly as in section 4.7
}
```

```html
<!-- template changes: rows come from the entity collection, status from withRequestStatus -->
@if (store.error(); as err) { <p class="error">{{ err }}</p> }
<table [attr.aria-busy]="store.isPending()">
  <tbody>
    @for (p of store.productEntities(); track p.id) { ... }
  </tbody>
</table>
<span>Page {{ store.query.page() }} of {{ store.totalPages() }} · {{ store.totalCount() }} items</span>
```

> Note the deep signal `store.query.page()`: nested state objects expose a signal per property.

**Where to provide the store in an ERP:**

| Scope | How | Use for |
|---|---|---|
| App-wide | `signalStore({ providedIn: 'root' }, ...)` | Current user/permissions, company/tenant, lookups (units of measure, currencies) |
| Feature (route) | `providers: [ProductListStore]` on the `inventory` route in `inventory.routes.ts` | State shared by the list and edit pages of one module, kept while inside it |
| Component | `providers: [ProductListStore]` on the component | Per-screen state that should reset on each visit |

### 7.8 Optional: event-driven style (`@ngrx/signals/events`)

Stable since NgRx 21. Instead of calling methods, components **dispatch events** and the store reacts with reducers and handlers. Useful when one user action must update several stores (e.g. "invoice posted" updates Sales, Finance and Inventory) without them knowing about each other.

```ts
import { signalStore, type, withState } from '@ngrx/signals';
import { setAllEntities, withEntities } from '@ngrx/signals/entities';
import { eventGroup, on, withEventHandlers, withReducer, Events, injectDispatch } from '@ngrx/signals/events';
import { mapResponse } from '@ngrx/operators';

export const productListPageEvents = eventGroup({
  source: 'Product List Page',
  events: {
    opened: type<void>(),
    searchChanged: type<string>(),
  },
});

export const productsApiEvents = eventGroup({
  source: 'Products API',
  events: {
    loadedSuccess: type<ProductListItem[]>(),
    loadedFailure: type<string>(),
  },
});

export const ProductEventsStore = signalStore(
  withEntities<ProductListItem>(),
  withState({ search: '', isLoading: false }),
  withReducer(
    on(productListPageEvents.opened, productListPageEvents.searchChanged, () => ({ isLoading: true })),
    on(productListPageEvents.searchChanged, ({ payload }) => ({ search: payload })),
    on(productsApiEvents.loadedSuccess, ({ payload }) => [setAllEntities(payload), { isLoading: false }]),
    on(productsApiEvents.loadedFailure, () => ({ isLoading: false })),
  ),
  withEventHandlers((store, events = inject(Events), api = inject(ProductsApi)) => ({
    load$: events.on(productListPageEvents.opened, productListPageEvents.searchChanged).pipe(
      switchMap(() => api.search(store.search()).pipe(
        mapResponse({
          next: (items) => productsApiEvents.loadedSuccess(items),   // returned events are dispatched
          error: (e: unknown) => productsApiEvents.loadedFailure(String(e)),
        }),
      )),
    ),
  })),
);

// component
export class ProductListPage {
  readonly store = inject(ProductEventsStore);
  readonly dispatch = injectDispatch(productListPageEvents);
  constructor() { this.dispatch.opened(); }
  onSearch(term: string) { this.dispatch.searchChanged(term); }
}
```

> `withEffects` was renamed to **`withEventHandlers`** (an `ng update` migration does it). Events can also be scoped (`provideDispatcher()` + `dispatch({ scope: 'parent' | 'global' })`) to isolate module instances. Use this style only where the decoupling pays off; for most CRUD screens, methods are simpler.

### 7.9 Testing

Stores are injectable, so test them with `TestBed`. Mock HTTP with `provideHttpClientTesting()`. Use `unprotected()` to set up state directly in tests (protected state otherwise blocks `patchState` from outside).

```ts
// product-list.store.spec.ts
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { patchState } from '@ngrx/signals';
import { unprotected } from '@ngrx/signals/testing';
import { setAllEntities } from '@ngrx/signals/entities';
import { ProductListStore } from './product-list.store';

describe('ProductListStore', () => {
  let store: InstanceType<typeof ProductListStore>;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [ProductListStore, provideHttpClient(), provideHttpClientTesting()],
    });
    store = TestBed.inject(ProductListStore);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('loads the first page on init', () => {
    TestBed.tick();                                    // flush effects so rxMethod(store.query) fires
    const req = http.expectOne((r) => r.url === '/api/inventory/products');
    expect(req.request.params.get('page')).toBe('1');
    expect(store.isPending()).toBe(true);

    req.flush({ items: [{ id: '1', sku: 'A-1', name: 'Bolt', category: 'HW',
                          quantityOnHand: 2, reorderLevel: 5, unitPrice: 1, isActive: true }],
                totalCount: 1, page: 1, pageSize: 25 });

    expect(store.productEntities().length).toBe(1);
    expect(store.lowStockCount()).toBe(1);
    expect(store.isFulfilled()).toBe(true);
  });

  it('resets to page 1 when the search changes', () => {
    patchState(unprotected(store), (s) => ({ query: { ...s.query, page: 4 } }));
    store.setSearch('bolt');
    expect(store.query.page()).toBe(1);
    expect(store.query.search()).toBe('bolt');
    TestBed.tick();
    http.match(() => true).forEach((r) => r.flush({ items: [], totalCount: 0, page: 1, pageSize: 25 }));
  });
});
```

Testing tips:
- Test **custom features** on their own with a tiny throwaway store: `const S = signalStore(withPaging()); TestBed.inject(S)`.
- For components, provide a **mock store** (`{ provide: ProductListStore, useValue: { productEntities: signal([...]), ... } }`) so component tests don't hit HTTP.
- `TestBed.tick()` (or `TestBed.flushEffects()` in older versions) runs pending effects, which is what makes signal-driven `rxMethod` calls fire.

### 7.10 SignalStore pitfalls

| Pitfall | Fix |
|---|---|
| Calling `patchState` from components | Keep protected state; expose named methods (auditable, testable) |
| Mutating nested state (`s.query.page = 2`) | Always spread: `({ query: { ...s.query, page: 2 } })` |
| Putting class instances, Dates with methods, or services in state | Keep state serializable; put services/observables in `withProps` |
| One giant root store for the whole ERP | One store per feature/screen; root only for truly global data |
| `providedIn: 'root'` on per-screen stores | State leaks between visits (old filters, stale entities). Provide at route/component level |
| Using `mergeMap` in `rxMethod` for loads | Out-of-order responses overwrite newer data; use `switchMap` (loads) or `exhaustMap` (submits) |
| Duplicating loading/error/paging logic per store | Extract custom features (`withRequestStatus`, `withPaging`) |
| Feature order mistakes | Features see only what was declared **before** them; put `withState` / `withEntities` first, `withHooks` last |
| Using the events plugin everywhere | Reserve it for cross-store workflows; methods are clearer for local CRUD |

### 7.11 SignalStore checklist

- [ ] `@ngrx/signals` + `@ngrx/operators` installed, versions matching Angular's major
- [ ] Store provided at the narrowest correct scope (root / route / component)
- [ ] State is serializable; services and resources live in `withProps`
- [ ] Protected state kept; components call methods only
- [ ] Async work via `rxMethod` with `switchMap`/`exhaustMap` + `tapResponse`
- [ ] Collections via `withEntities` + a shared `entityConfig`
- [ ] Common patterns (request status, paging, CRUD) extracted as custom features in `shared/state`
- [ ] Loading triggered in `withHooks.onInit` (or by passing a signal to an `rxMethod`)
- [ ] Unit tests with `TestBed`, `provideHttpClientTesting`, `unprotected()` for setup
- [ ] Optional: `withDevtools('products')` from ngrx-toolkit in development builds

---

## References
- Angular docs: [Signal Forms](https://angular.dev/essentials/signal-forms) · [Signal Forms validation](https://angular.dev/guide/forms/signals/validation)
- [Angular v22 release coverage (InfoQ)](https://infoq.com/news/2026/08/angular-v22-released)
- [What's new in ASP.NET Core 10](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-10.0)
- [Announcing .NET 10](https://devblogs.microsoft.com/dotnet/announcing-dotnet-10/)
- [NgRx 21 announcement (events plugin stable)](https://dev.to/ngrx/announcing-ngrx-21-celebrating-a-10-year-journey-with-a-fresh-new-look-and-ngrxsignalsevents-5ekp) · [NgRx 22 release coverage (InfoQ)](https://infoq.com/news/2026/10/ngrx-22-angular)
- NgRx SignalStore docs: https://ngrx.io/guide/signals
