import { Component, computed, input } from '@angular/core';
import { FieldTree, FormField } from '@angular/forms/signals';

/** A labelled text input that shows its first error once the user has touched it. */
@Component({
  selector: 'app-text-field',
  imports: [FormField],
  template: `
    <label [attr.for]="inputId()" class="block font-medium">{{ label() }}</label>
    <input
      [id]="inputId()"
      [type]="type()"
      [autocomplete]="autocomplete()"
      [formField]="field()"
      [attr.aria-invalid]="error() ? true : null"
      [attr.aria-describedby]="describedBy()"
      class="mt-2 w-full rounded-xl border border-white/60 bg-white/10 px-4 py-3 aria-invalid:border-danger"
    />
    @if (hint()) {
      <p [id]="inputId() + '-hint'" class="mt-2 text-neutral-300">{{ hint() }}</p>
    }
    <p [id]="inputId() + '-error'" aria-live="polite" class="mt-2 text-danger">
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
