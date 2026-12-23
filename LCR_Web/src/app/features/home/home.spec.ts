import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { Home } from './home';

describe('Home', () => {
  it('introduces Leo and links to the about page', async () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(Home);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;

    expect(element.querySelector('h2')?.textContent).toBe('Software Engineer');
    expect(element.querySelector('h1')?.textContent).toBe('Leo Rivas');
    expect(element.querySelector('span')?.textContent).toContain('Houston, Texas');
    expect(element.querySelector('img')).not.toBeNull();

    const link = element.querySelector('a');
    expect(link?.textContent).toContain('About me');
    expect(link?.getAttribute('href')).toBe('/about');
  });
});
