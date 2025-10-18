export interface AuthResponse {
  token: string;            
  expiresIn: number;        
  username: string;
  avatarUrl: string;
  accountBalance: number;
  isAuthenticated: boolean; 
}
