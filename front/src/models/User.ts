export interface User {
  id: string;
  userName: string;
  name?: string;
  email: string;
  role: 'Admin' | 'Collaborateur';
  assignedServices?: string; // csv list
  serviceIds: number[];
  services: string[];
  isActive: boolean;
}
