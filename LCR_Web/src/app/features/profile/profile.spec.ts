import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { MY_PROFILE_URL, Profile, ProfileDto } from './profile';

describe('Profile', () => {
  const dto: ProfileDto = {
    id: 'p-1',
    name: 'Leo',
    description: 'Engineer',
    documentCount: 2,
    imageCount: 1,
    createdAtUtc: '2026-12-22T12:00:00Z',
    updatedAtUtc: null,
  };

  async function open() {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const fixture = TestBed.createComponent(Profile);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);
    return { fixture, http, element: fixture.nativeElement as HTMLElement };
  }

  it('shows the profile', async () => {
    const { fixture, http, element } = await open();
    expect(element.textContent).toContain('Loading');

    http.expectOne(MY_PROFILE_URL).flush(dto);
    await fixture.whenStable();

    expect(element.querySelector('h1')?.textContent).toBe('Leo');
    expect(element.textContent).toContain('Dec 22, 2026');
  });

  it('shows an error and can try again', async () => {
    const { fixture, http, element } = await open();
    http
      .expectOne(MY_PROFILE_URL)
      .flush(
        { status: 404, detail: 'You do not have a profile.' },
        { status: 404, statusText: 'Not Found' },
      );
    await fixture.whenStable();
    expect(element.querySelector('[role=alert]')?.textContent).toBe('You do not have a profile.');

    element.querySelector('button')!.click();
    fixture.detectChanges();
    http.expectOne(MY_PROFILE_URL).flush(dto);
    await fixture.whenStable();
    expect(element.querySelector('h1')?.textContent).toBe('Leo');
  });
});
