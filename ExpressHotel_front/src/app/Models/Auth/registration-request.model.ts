export interface RegistrationRequest {
  firstName: string;
  lastName: string;
  phoneNumber: string;
  personalNumber: string;
  password: string;
  email: string | null;
}