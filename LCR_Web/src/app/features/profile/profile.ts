import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed } from '@angular/core';

import { parseUtc } from '../../core/http/parse-utc';
import { errorMessage } from '../../core/http/problem-details';

/** Answer of GET /api/account/profiles/me (GetProfileSingle.ProfileDto in LCR_Application). */
export interface ProfileDto {
  id: string;
  name: string | null;
  description: string | null;
  documentCount: number;
  imageCount: number;
  createdAtUtc: string;
  updatedAtUtc: string | null;
}

export const MY_PROFILE_URL = '/api/account/profiles/me';

@Component({
  selector: 'app-profile',
  imports: [DatePipe],
  templateUrl: './profile.html',
})
export class Profile {
  protected readonly profile = httpResource<ProfileDto>(() => MY_PROFILE_URL);
  protected readonly parseUtc = parseUtc;
  protected readonly error = computed(() => {
    const error = this.profile.error();
    return error && errorMessage(error);
  });
}
