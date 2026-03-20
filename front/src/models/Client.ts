export interface Client {
  id: string;
  companyName: string;
  lastName?: string;
  firstName?: string;
  services: string[];
  serviceIds: number[];
  responsibleUserIds: string[];
  responsibleUserNames: string[];
  notes?: string;
  email?: string;
  number?: string;
  taskCount: number;
}

export interface CreateClientRequest {
  companyName: string;
  lastName?: string;
  firstName?: string;
  serviceIds: number[];
  responsibleUserIds: string[];
  notes?: string;
  email?: string;
  number?: string;
}

export interface UpdateClientRequest extends CreateClientRequest {
  id: string;
}
