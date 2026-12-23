import { Component, input } from '@angular/core';

export type IconName = 'arrow-left' | 'arrow-right' | 'map-pin';

/**
 * Outline icons copied from https://heroicons.com. They are decorative: screen readers skip
 * them, so the text next to them must carry the meaning. Set the size with a class.
 */
@Component({
  selector: 'app-icon',
  template: `
    <svg
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      stroke-width="1.5"
      stroke-linecap="round"
      stroke-linejoin="round"
      aria-hidden="true"
    >
      @switch (name()) {
        @case ('arrow-left') {
          <path d="M10.5 19.5 3 12m0 0 7.5-7.5M3 12h18" />
        }
        @case ('arrow-right') {
          <path d="M13.5 4.5 21 12m0 0-7.5 7.5M21 12H3" />
        }
        @case ('map-pin') {
          <path d="M15 10.5a3 3 0 1 1-6 0 3 3 0 0 1 6 0Z" />
          <path
            d="M19.5 10.5c0 7.142-7.5 11.25-7.5 11.25S4.5 17.642 4.5 10.5a7.5 7.5 0 1 1 15 0Z"
          />
        }
      }
    </svg>
  `,
  host: { class: 'block shrink-0' },
})
export class Icon {
  readonly name = input.required<IconName>();
}
