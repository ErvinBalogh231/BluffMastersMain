export class User {
  username: string;
  email: string;
  accountBalance: number;
  avatarUrl: string;

  constructor() {
    this.username = '';
    this.email = '';
    this.accountBalance = 0;
    this.avatarUrl = '/avatars/unknown';
  }
}
