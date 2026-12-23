import { NgOptimizedImage } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

import { Icon } from '../../shared/icon/icon';

/** The public landing page: a card that introduces the portfolio's owner. */
@Component({
  selector: 'app-home',
  imports: [Icon, NgOptimizedImage, RouterLink],
  templateUrl: './home.html',
})
export class Home {}
