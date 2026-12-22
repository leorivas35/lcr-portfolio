import { Component, computed, input } from '@angular/core';
import { FieldTree, FormField } from '@angular/forms/signals';

/** A labelled text input that shows its first error once the user has touched it. */
@Component({
  selector: 'app-text-field',
  imports: [FormField],
  template: `
    <label [attr.for]="inputId()" class="block text-sm font-medium">{{ label() }}</label>
    <input
      [id]="inputId()"
      [type]="type()"
      [autocomplete]="autocomplete()"
      [formField]="field()"
      [attr.aria-invalid]="error() ? true : null"
      [attr.aria-describedby]="describedBy()"
      class="mt-1 w-full rounded-md border border-slate-500 bg-white px-3 py-2 aria-invalid:border-red-700"
    />
    @if (hint()) {
      <p [id]="inputId() + '-hint'" class="mt-1 text-sm text-slate-600">{{ hint() }}</p>
    }
    <p [id]="inputId() + '-error'" aria-live="polite" class="mt-1 text-sm text-red-700">
      {{ error() }}
    </p>
  `,
  host: { class: 'block' },
})
export class TextField {
  readonly field = input.required<FieldTree<string>>();
  readonly inputId = input.required<string>();
  readonly label = input.required<string>();
  readonly type = input<'text' | 'email' | 'password'>('text');
  readonly autocomplete = input<AutoFill>('off');
  readonly hint = input('');

  protected readonly error = computed(() => {
    const state = this.field()();
    return state.touched() ? (state.errors()[0]?.message ?? '') : '';
  });

  protected readonly describedBy = computed(() => {
    const ids = [
      this.hint() && `${this.inputId()}-hint`,
      this.error() && `${this.inputId()}-error`,
    ];
    return ids.filter(Boolean).join(' ') || null;
  });
}
