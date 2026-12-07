export interface UserSession {
  userId: string;
  email: string | null;
  roles: string[];
  initials: string;
}
