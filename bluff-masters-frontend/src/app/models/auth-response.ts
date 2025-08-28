export interface AuthResponse {
  token: string;            // JWT token
  expiresIn: number;        // Token expiration in seconds
  username: string;             // User data (optional)
  isAuthenticated: boolean; // Authentication status
}
