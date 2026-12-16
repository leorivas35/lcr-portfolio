# RxJS Operators for Angular: Daily Reference

Reference: https://rxjs.dev/api (operator pages at https://rxjs.dev/api/operators)

Profile: beginner in RxJS, modern Angular (signals + RxJS interop), containerized web development.
Example domain: a **home catalog app** for a prospective homeowner who browses and chooses items for their house (furniture, lighting, flooring, appliances), with product, inventory and supplier data, in an ERP-style architecture.

---

## Index

- [A-Z index](#az-index)
- [Index by category](#index-by-category)
- [Shared setup used by all examples](#shared-setup-used-by-all-examples)
- [Notes from rxjs.dev](#notes-from-rxjsdev)
- [Operator reference](#operator-reference)
- [Common combinations](#common-combinations)
- [Observable to Promise: firstValueFrom](#observable-to-promise-firstvaluefrom)
- [Learning path](#learning-path)
- [Practice environment (containerized)](#practice-environment-containerized)
- [Sources](#sources)

### A-Z index

| Operator | Category | Use it to... |
|---|---|---|
| [catchError](#catcherror) | Error handling | Recover from an error with a fallback |
| [combineLatest](#combinelatest) | Combination | Combine the latest value of several streams |
| [concat](#concat) | Combination | Run streams one after another |
| [concatMap](#concatmap) | Transformation | Map to inner streams, run them in order |
| [debounceTime](#debouncetime) | Filtering | Wait for a pause in emissions |
| [defaultIfEmpty](#defaultifempty) | Error handling | Emit a default if the stream was empty |
| [delay](#delay) | Utility | Delay each emission |
| [distinctUntilChanged](#distinctuntilchanged) | Filtering | Skip consecutive duplicates |
| [endWith](#endwith) | Combination | Append a value when the stream completes |
| [exhaustMap](#exhaustmap) | Transformation | Ignore new triggers while one is running |
| [filter](#filter) | Filtering | Keep values that match a condition |
| [finalize](#finalize) | Utility | Run cleanup on complete, error or unsubscribe |
| [first](#first) | Filtering | Take the first value (or first match) and complete |
| [firstValueFrom](#firstvaluefrom) | Conversion | Turn an Observable into a Promise of its first value |
| [forkJoin](#forkjoin) | Combination | Run requests in parallel, get final values together |
| [last](#last) | Filtering | Take the last value when the stream completes |
| [lastValueFrom](#lastvaluefrom) | Conversion | Turn an Observable into a Promise of its last value |
| [map](#map) | Transformation | Transform each value |
| [merge](#merge) | Combination | Interleave several streams into one |
| [mergeMap](#mergemap) | Transformation | Map to inner streams, run them concurrently |
| [pairwise](#pairwise) | Transformation | Get the previous and current value together |
| [reduce](#reduce) | Transformation | Accumulate and emit only the final result |
| [retry](#retry) | Error handling | Resubscribe after an error |
| [scan](#scan) | Transformation | Accumulate and emit every intermediate result |
| [share](#share) | Multicasting | Share one subscription between subscribers |
| [shareReplay](#sharereplay) | Multicasting | Share and replay the latest value(s) |
| [skip](#skip) | Filtering | Ignore the first N values |
| [startWith](#startwith) | Combination | Emit an initial value first |
| [switchMap](#switchmap) | Transformation | Map to inner streams, cancel the previous one |
| [take](#take) | Filtering | Take the first N values and complete |
| [takeUntil](#takeuntil) | Filtering | Complete when another stream emits |
| [takeWhile](#takewhile) | Filtering | Complete when a condition becomes false |
| [tap](#tap) | Utility | Run side effects without changing values |
| [throttleTime](#throttletime) | Filtering | Emit at most once per time window |
| [timeout](#timeout) | Utility | Error if no value arrives in time |
| [toArray](#toarray) | Transformation | Collect all values into one array on complete |
| [withLatestFrom](#withlatestfrom) | Combination | Attach the latest value of another stream |

### Index by category

| Category | Operators |
|---|---|
| Transformation | [map](#map), [scan](#scan), [reduce](#reduce), [toArray](#toarray), [pairwise](#pairwise), [switchMap](#switchmap), [mergeMap](#mergemap), [concatMap](#concatmap), [exhaustMap](#exhaustmap) |
| Filtering | [filter](#filter), [take](#take), [takeUntil](#takeuntil), [takeWhile](#takewhile), [first](#first), [last](#last), [skip](#skip), [distinctUntilChanged](#distinctuntilchanged), [debounceTime](#debouncetime), [throttleTime](#throttletime) |
| Combination | [combineLatest](#combinelatest), [forkJoin](#forkjoin), [withLatestFrom](#withlatestfrom), [merge](#merge), [concat](#concat), [startWith](#startwith), [endWith](#endwith) |
| Utility and side effects | [tap](#tap), [delay](#delay), [timeout](#timeout), [finalize](#finalize) |
| Error handling | [catchError](#catcherror), [retry](#retry), [defaultIfEmpty](#defaultifempty) |
| Multicasting | [share](#share), [shareReplay](#sharereplay) |
| Conversion (Observable to Promise) | [firstValueFrom](#firstvaluefrom), [lastValueFrom](#lastvaluefrom) |

---

## Shared setup used by all examples

All operators and functions are imported from `'rxjs'`. The snippets omit imports to stay short.

```ts
interface Product {
  id: string;
  name: string;
  category: 'furniture' | 'lighting' | 'flooring' | 'appliances';
  price: number;
  supplierId: string;
}

interface StockLevel { productId: string; available: number; }

interface SupplierQuote {
  supplierId: string;
  productId: string;
  price: number;
  leadTimeDays: number;
}

// Services assumed by the examples (HttpClient-based, return Observables)
// ProductApi:   getAll(), getById(id), search(q), getCategories()
// InventoryApi: getStock(productId), stockChanges$()  // live stream (e.g. WebSocket)
// SupplierApi:  getQuote(supplierId, productId), priceFeed$(productId)
```

---

## Notes from rxjs.dev

**Import path.** Import operators from the main package (`import { switchMap } from 'rxjs'`). You don't need `rxjs/operators` in new code.

**Deprecated, avoid in new code.**

| Deprecated | Use instead |
|---|---|
| `switchMapTo` | `switchMap(() => inner$)` |
| `mapTo` | `map(() => value)` |
| `pluck` | `map(x => x.prop)` |
| `publish` | `share` / `shareReplay` |
| `.toPromise()` | `firstValueFrom` / `lastValueFrom` |
| `resultSelector` argument (e.g. on `switchMap`) | an inner `map` |

**Combination functions vs pipeable operators.** `combineLatest`, `forkJoin`, `merge` and `concat` are functions that create an Observable from several sources. Pipeable versions also exist (`combineLatestWith`, `mergeWith`, `concatWith`) for use inside `pipe()`.

**Flattening operators (higher-order Observables).**

| Operator | Behavior | Typical use in the catalog |
|---|---|---|
| `switchMap` | Cancels the previous inner Observable when a new one arrives | Search box, product detail on route change |
| `mergeMap` | Runs all inner Observables concurrently | Stock lookups for many products |
| `concatMap` | Queues inner Observables, runs them in order | Ordered writes, price updates |
| `exhaustMap` | Ignores new triggers until the current inner Observable completes | "Refresh catalog" button |

---

## Operator reference

Each entry has a one-line purpose and a short catalog example.

### Transformation

#### map
Transforms each emitted value.
```ts
products$ = this.productApi.getAll().pipe(
  map(list => list.map(p => ({ ...p, priceLabel: `$${p.price.toFixed(2)}` }))),
);
```

#### scan
Accumulates state and emits every intermediate result (like `reduce` for a live stream).
```ts
// Live stock levels indexed by product id
stockMap$ = this.inventory.stockChanges$().pipe(
  scan((acc, s) => ({ ...acc, [s.productId]: s.available }), {} as Record<string, number>),
);
```

#### reduce
Accumulates values and emits only the final result when the source completes.
```ts
// Total value of a finite list of products
totalValue$ = from(products).pipe(reduce((sum, p) => sum + p.price, 0));
```

#### toArray
Collects all emitted values into one array when the source completes.
```ts
// Load several products by id, then emit them as a single list
selected$ = from(['p1', 'p2', 'p3']).pipe(
  mergeMap(id => this.productApi.getById(id)),
  toArray(),
);
```

#### pairwise
Emits the previous and current value together.
```ts
// Price change from a supplier price feed
priceDelta$ = this.supplierApi.priceFeed$('p1').pipe(
  pairwise(),
  map(([prev, curr]) => curr.price - prev.price),
);
```

#### switchMap
Maps each value to an inner Observable and cancels the previous one when a new value arrives.
```ts
// Product detail reloads whenever the route id changes
product$ = this.route.paramMap.pipe(
  map(p => p.get('id')!),
  switchMap(id => this.productApi.getById(id)),
);
```

#### mergeMap
Maps each value to an inner Observable and runs them concurrently. The optional second argument limits concurrency.
```ts
// Stock for every product, at most 4 requests at a time
stock$ = from(products).pipe(
  mergeMap(p => this.inventory.getStock(p.id), 4),
);
```

#### concatMap
Maps each value to an inner Observable and runs them one at a time, in order.
```ts
// Save supplier price updates in the order they were received
priceUpdates$.pipe(
  concatMap(update => this.productApi.updatePrice(update)),
).subscribe();
```

#### exhaustMap
Maps each value to an inner Observable and ignores new values until the current one completes.
```ts
// Repeated clicks on "Refresh catalog" don't trigger duplicate requests
refresh$ = new Subject<void>();
catalog$ = this.refresh$.pipe(
  exhaustMap(() => this.productApi.getAll()),
);
```

### Filtering

#### filter
Keeps only values that match a condition.
```ts
// Only products that are in stock
inStock$ = this.inventory.stockChanges$().pipe(
  filter(s => s.available > 0),
);
```

#### take
Takes the first N values, then completes.
```ts
// Read the current product list once, no unsubscribe needed
this.productApi.getAll().pipe(take(1)).subscribe(list => this.cache = list);
```

#### takeUntil
Completes when another Observable emits.
```ts
// Stop listening to live stock when the compare drawer closes
stock$ = this.inventory.stockChanges$().pipe(
  takeUntil(this.drawerClosed$),
);
```

#### takeWhile
Emits while a condition holds, then completes. With `true` it also emits the first failing value.
```ts
// Poll every 5s until a sold-out item is back in stock
backInStock$ = timer(0, 5000).pipe(
  switchMap(() => this.inventory.getStock('p1')),
  takeWhile(s => s.available === 0, true),
);
```

#### first
Emits the first value (or the first value that matches) and completes. Errors with `EmptyError` if nothing matches, unless you pass a default.
```ts
// First lighting product in a list stream
firstLamp$ = from(products).pipe(
  first(p => p.category === 'lighting', null),
);
```

#### last
Emits the last value when the source completes.
```ts
// Final price after a finite price feed ends
finalPrice$ = this.supplierApi.priceFeed$('p1').pipe(take(10), last());
```

#### skip
Ignores the first N values.
```ts
// Skip the default filter state, react only to user changes
filters$ = new BehaviorSubject<{ category: string }>({ category: 'all' });
userChanges$ = this.filters$.pipe(skip(1));
```

#### distinctUntilChanged
Skips consecutive duplicates. Accepts a comparer function.
```ts
// Only react when the category actually changes
category$ = this.filters$.pipe(
  distinctUntilChanged((a, b) => a.category === b.category),
);
```

#### debounceTime
Emits a value only after the source has been quiet for the given time.
```ts
// Wait for the user to stop typing before searching
results$ = this.searchControl.valueChanges.pipe(
  debounceTime(300),
  distinctUntilChanged(),
  switchMap(q => this.productApi.search(q)),
);
```

#### throttleTime
Emits the first value, then ignores others for the given time window.
```ts
// Check for the next page at most every 200 ms while scrolling
scroll$ = fromEvent(window, 'scroll').pipe(throttleTime(200));
```

### Combination

#### combineLatest
Emits whenever any source emits, using the latest value from each. Accepts an array or an object.
```ts
// Filtered list from products and the selected category
visible$ = combineLatest({
  products: this.products$,
  category: this.category$,
}).pipe(
  map(({ products, category }) =>
    category === 'all' ? products : products.filter(p => p.category === category)),
);
```

#### forkJoin
Runs Observables in parallel and emits their last values once all complete. Use it for HTTP calls.
```ts
// Product detail page: product, stock and supplier quote together
detail$ = forkJoin({
  product: this.productApi.getById(id),
  stock: this.inventory.getStock(id),
  quote: this.supplierApi.getQuote(supplierId, id),
});
```

#### withLatestFrom
Attaches the latest value of another Observable when the source emits. The source drives emissions.
```ts
// On "Check availability" click, use whichever product is selected
checkClick$.pipe(
  withLatestFrom(this.selectedProduct$),
  switchMap(([, product]) => this.inventory.getStock(product.id)),
);
```

#### merge
Combines several Observables into one, emitting values as they arrive.
```ts
// Live stock updates plus a manual full refresh, as one stream
stock$ = merge(
  this.inventory.stockChanges$(),
  this.refresh$.pipe(switchMap(() => this.inventory.getStock('p1'))),
);
```

#### concat
Subscribes to Observables one after another, moving on when each completes.
```ts
// Show cached products immediately, then the fresh list
products$ = concat(of(this.cachedProducts), this.productApi.getAll());
```

#### startWith
Emits one or more values before the source starts.
```ts
// Empty list while the catalog is loading
products$ = this.productApi.getAll().pipe(startWith([] as Product[]));
```

#### endWith
Emits one or more values after the source completes.
```ts
// Mark the end of a paged load
load$ = pages$.pipe(
  map(page => ({ kind: 'page' as const, page })),
  endWith({ kind: 'complete' as const }),
);
```

### Utility and side effects

#### tap
Runs a side effect (logging, loading flags) without changing the stream.
```ts
products$ = this.productApi.getAll().pipe(
  tap(() => this.loading.set(true)),
);
```

#### delay
Delays each emission by a fixed time.
```ts
// Simulate network latency in a mock inventory service
getStock(id: string) {
  return of({ productId: id, available: 12 }).pipe(delay(300));
}
```

#### timeout
Errors with `TimeoutError` if no value arrives within the time limit.
```ts
// Supplier quotes must answer within 3 seconds
quote$ = this.supplierApi.getQuote(supplierId, id).pipe(
  timeout(3000),
  catchError(() => of(null)),
);
```

#### finalize
Runs a callback when the stream completes, errors or is unsubscribed.
```ts
// Always clear the loading flag, whatever happened
this.productApi.getAll().pipe(
  finalize(() => this.loading.set(false)),
).subscribe();
```

### Error handling

#### catchError
Catches an error and returns a fallback Observable (or rethrows).
```ts
products$ = this.productApi.getAll().pipe(
  catchError(err => {
    console.error('Catalog failed', err);
    return of([] as Product[]);
  }),
);
```

#### retry
Resubscribes after an error. Use the config form to set the count and delay.
```ts
// Retry a flaky supplier API up to 3 times, 1 s apart
quote$ = this.supplierApi.getQuote(supplierId, id).pipe(
  retry({ count: 3, delay: 1000 }),
);
```

#### defaultIfEmpty
Emits a default value if the source completes without emitting.
```ts
// No rug in the list: emit null instead of completing silently
rug$ = from(products).pipe(
  filter(p => p.name.toLowerCase().includes('rug')),
  defaultIfEmpty(null),
);
```

### Multicasting

#### share
Shares one source subscription between all subscribers (no replay).
```ts
// One WebSocket connection for every component listening to stock changes
stockChanges$ = this.socket$.pipe(share());
```

#### shareReplay
Shares one subscription and replays the latest value(s) to late subscribers.
```ts
// Category list loaded once and cached
categories$ = this.productApi.getCategories().pipe(
  shareReplay({ bufferSize: 1, refCount: true }),
);
```
With `refCount: true` the source is unsubscribed when the last subscriber leaves. Without it, the cached value stays for the lifetime of the service.

### Conversion (Observable to Promise)

These are functions, not pipeable operators: you call them on an Observable instead of putting them in `pipe()`. See [Observable to Promise: firstValueFrom](#observable-to-promise-firstvaluefrom) for when to use them in a service.

#### firstValueFrom
Subscribes, resolves a Promise with the first emitted value, then unsubscribes.
```ts
// Load one product with async/await
const product = await firstValueFrom(this.productApi.getById('p1'));
```

#### lastValueFrom
Subscribes, waits for the source to complete, and resolves a Promise with the last value.
```ts
// Final price after a finite price feed ends
const finalPrice = await lastValueFrom(this.supplierApi.priceFeed$('p1').pipe(take(10)));
```
For `HttpClient` calls both behave the same, because HTTP Observables emit once and then complete.

---

## Common combinations

**Product search (typeahead)**
```ts
results$ = this.searchControl.valueChanges.pipe(
  debounceTime(300),
  distinctUntilChanged(),
  filter(q => q.length > 1),
  switchMap(q => this.productApi.search(q).pipe(
    catchError(() => of([] as Product[])),
  )),
);
```

**Product detail page with live stock**
```ts
vm$ = this.route.paramMap.pipe(
  map(p => p.get('id')!),
  switchMap(id => forkJoin({
    product: this.productApi.getById(id),
    quote: this.supplierApi.getQuote('s1', id).pipe(
      timeout(3000),
      retry({ count: 2, delay: 500 }),
      catchError(() => of(null)),
    ),
  }).pipe(
    switchMap(base => this.inventory.stockChanges$().pipe(
      filter(s => s.productId === id),
      startWith({ productId: id, available: 0 }),
      map(stock => ({ ...base, stock })),
    )),
  )),
);
```

**Signals interop (modern Angular)**
```ts
@Component({ /* ... */ })
export class CatalogSearchComponent {
  private productApi = inject(ProductApi);
  query = new FormControl('', { nonNullable: true });

  results = toSignal(
    this.query.valueChanges.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      switchMap(q => this.productApi.search(q)),
    ),
    { initialValue: [] as Product[] },
  );
}
```
`toSignal` unsubscribes when the component is destroyed. For manual subscriptions, use `takeUntilDestroyed()`.

---

## Observable to Promise: firstValueFrom

`firstValueFrom` comes from **RxJS** (v7 and later), not from TypeScript. It turns an Observable into a Promise:

1. It subscribes to the Observable.
2. When the first value arrives, it resolves the Promise with that value.
3. It then unsubscribes automatically.

```ts
const product = await firstValueFrom(this.productApi.getById('p1'));
// product: Product (type inferred from Observable<Product>)
```

### Edge cases

| Situation | Result |
|---|---|
| The Observable emits a value | Resolves with the **first** value |
| The Observable errors before emitting | The Promise **rejects** with that error |
| It completes **without emitting** | Rejects with `EmptyError` (unless you pass a default) |
| It never emits and never completes | The Promise **never settles** (it hangs) |

```ts
// Provide a fallback instead of an EmptyError
const quote = await firstValueFrom(quote$, { defaultValue: null });
```

### When to use it in an Angular service

**1. Sequential calls with async/await.** When one call depends on the result of another, `await` reads more clearly than nested `switchMap` calls.
```ts
@Injectable({ providedIn: 'root' })
export class SelectionService {
  private http = inject(HttpClient);

  // Add a product to the homeowner's selection at the best supplier price
  async addToSelection(productId: string): Promise<Selection> {
    const product = await firstValueFrom(this.http.get<Product>(`/api/products/${productId}`));
    const quote = await firstValueFrom(
      this.http.get<SupplierQuote>(`/api/suppliers/${product.supplierId}/quotes/${productId}`),
    );
    return firstValueFrom(
      this.http.post<Selection>('/api/selections', { productId, price: quote.price }),
    );
  }
}
```

**2. App initialization.** Code that has to finish before the app starts works well with Promises.
```ts
// app.config.ts
provideAppInitializer(() => {
  const config = inject(CatalogConfigService);
  return config.load();   // returns a Promise
});

// catalog-config.service.ts
async load(): Promise<void> {
  this.settings = await firstValueFrom(this.http.get<CatalogSettings>('/assets/config.json'));
}
```

**3. Reading the current value of a stream once.** For example, a snapshot from a store or a `BehaviorSubject`-backed Observable.
```ts
async saveRoomPlan(plan: RoomPlan) {
  const user = await firstValueFrom(this.auth.currentUser$);
  return firstValueFrom(this.http.post('/api/room-plans', { ...plan, ownerId: user.id }));
}
```
If `currentUser$` emits `null` first, you get `null`. Filter it first if you need a real value:
```ts
const user = await firstValueFrom(this.auth.currentUser$.pipe(filter(Boolean)));
```

**4. Working with Promise-based code.** Third-party libraries, `try/catch` error handling, or `Promise.all`.
```ts
const [products, categories] = await Promise.all([
  firstValueFrom(this.productApi.getAll()),
  firstValueFrom(this.productApi.getCategories()),
]);
```

### When NOT to use it

**When you need ongoing updates.** A Promise delivers **one** value. Streams such as route params, form `valueChanges`, `stockChanges$()` and `priceFeed$()` should stay Observables. Expose them as Observables (or signals) and consume them with the `async` pipe or `toSignal()`.
```ts
readonly stockMap = toSignal(this.stockMap$, { initialValue: {} });
```

**When you need cancellation.** Once a Promise has started, you can't cancel it. `switchMap` cancels the previous HTTP request automatically, which matters for the [product search](#common-combinations). Written with `firstValueFrom`, old searches would keep running and could arrive after newer ones, out of order.

**On streams that may never emit.** The Promise would hang forever. Add a guard:
```ts
await firstValueFrom(this.inventory.stockChanges$().pipe(timeout(5000)));
```

**When you would just convert it back.** Don't turn an HTTP Observable into a Promise only to feed it into a template or an RxJS pipeline afterwards. Keep it as an Observable.

### Rule of thumb

> **One-shot action: `firstValueFrom` + `async/await` is fine.**
> **A value that changes over time, or needs cancellation: keep the Observable (or use a signal).**

A common pattern is to keep services **Observable-based** for data you read (so components can stay reactive), and to use `firstValueFrom` for **imperative, one-time actions** such as saving a selection, submitting a quote request, initializing config or step-by-step workflows.

---

## Learning path

1. **Foundations (2-3 days):** Observable vs Promise, cold vs hot, `subscribe`, `pipe`. Operators: `map`, `filter`, `tap`, `take`, `startWith`.
2. **HTTP calls:** `catchError`, `retry`, `finalize`, `forkJoin`, `switchMap`. Practice a service with a failing request that doesn't break the stream. Then rewrite one sequential flow with `firstValueFrom` + `async/await` and compare.
3. **Forms and search:** `debounceTime`, `distinctUntilChanged`, `switchMap`, `filter`. Compare the four flattening operators.
4. **Routing and state:** `combineLatest`, `withLatestFrom`, `shareReplay`, `BehaviorSubject`.
5. **Signals interop and cleanup:** `toSignal()`, `toObservable()`, `takeUntilDestroyed()`, the `async` pipe. Use RxJS for async streams and signals for synchronous UI state.

---

## Practice environment (containerized)

Run the Angular dev server in a Node container with the project bind-mounted:

```bash
docker run --rm -it -p 4200:4200 -v "$PWD":/app -w /app node:22 \
  sh -c "npm install && npx ng serve --host 0.0.0.0 --poll=2000"
```

For HTTP practice, point your services at a small mock API container (for example `json-server`) so you can simulate delays and errors for `retry`, `timeout` and `catchError`.

---

## Sources

- RxJS API list: https://rxjs.dev/api
- Operators index: https://rxjs.dev/api/operators
- switchMap: https://rxjs.dev/api/operators/switchMap
- Higher-order Observables: https://rxjs.dev/guide/higher-order-observables
- firstValueFrom: https://rxjs.dev/api/index/function/firstValueFrom
- lastValueFrom: https://rxjs.dev/api/index/function/lastValueFrom
- Conversion to Promises (toPromise deprecation): https://rxjs.dev/deprecations/to-promise
