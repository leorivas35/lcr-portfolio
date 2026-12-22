import { ComponentFixture } from '@angular/core/testing';

import { LoginResponse } from '../core/auth/auth.models';

/** A login answer for tests, valid for an hour unless told otherwise. */
export function loginResponse(overrides: Partial<LoginResponse> = {}): LoginResponse {
  return {
    accessToken: 'jwt',
    tokenType: 'Bearer',
    expiresAtUtc: new Date(Date.now() + 3_600_000).toISOString(),
    userId: 'user-1',
    email: 'leo@example.com',
    roles: [],
    ...overrides,
  };
}

/** Lets pending promises finish, then renders. Unlike whenStable, it works while a request is open. */
export async function settle(fixture: ComponentFixture<unknown>): Promise<void> {
  await new Promise((resolve) => setTimeout(resolve));
  fixture.detectChanges();
}
