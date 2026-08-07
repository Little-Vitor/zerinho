export interface AuthResult {
  accessToken: string;
  accessTokenExpiresAt: string;
  refreshToken: string;
  userId: string;
  email: string;
  name: string;
}

export interface AuthUser {
  userId: string;
  email: string;
  name: string;
}
