export interface ApiResponse<T> {
  status: boolean;
  statusCode: number;
  data: T;
  errors: string[];
}

export interface PagedResponse<T> {
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  items: T[];
}