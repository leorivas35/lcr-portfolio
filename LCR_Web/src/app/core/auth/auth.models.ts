/** Body of POST /api/account/login (LoginRequest in LCR_API). */
export interface LoginRequest {
  email: string;
  password: string;
}

/** Answer of POST /api/account/login (Login.Response in LCR_Application). */
export interface LoginResponse {
  accessToken: string;
  tokenType: string;
  expiresAtUtc: string;
  userId: string;
  email: string;
  roles: string[];
}

/** Body of POST /api/account/register (RegisterRequest in LCR_API). */
export interface RegisterRequest {
  email: string;
  password: string;
  name: string;
}

/** Answer of POST /api/account/register. It holds no token, so sign in afterwards. */
export interface RegisterResponse {
  userId: string;
  profileId: string;
  email: string;
}

/** Length limits, kept equal to the constants on Register and CreateProfile in LCR_Application. */
export const ACCOUNT_LIMITS = {
  emailMaxLength: 256,
  passwordMinLength: 8,
  passwordMaxLength: 128,
  nameMaxLength: 200,
} as const;
