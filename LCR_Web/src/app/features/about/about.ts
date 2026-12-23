import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

import { Icon } from '../../shared/icon/icon';

@Component({
  selector: 'app-about',
  imports: [Icon, RouterLink],
  template: `
    <section class="card w-full max-w-3xl">
      <h1 class="text-title font-bold">About me</h1>
      <!-- Placeholder text: replace it with the real story. -->
      <p class="mt-6 max-w-[60ch] text-lg">
        This page is on its way. Soon you will find my background here, the projects I have worked
        on and the tools I enjoy using.
      </p>
      <a routerLink="/" class="link mt-8 inline-flex items-center gap-2">
        <app-icon name="arrow-left" class="size-5" />
        Back to home
      </a>
    </section>
  `,
})
export class About {}
