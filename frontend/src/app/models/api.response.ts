

export interface ApiResponse<Data>{
    data: Data;
    errors: ErrorItem[];
}

export interface ErrorResponse{
    code:string;
    details:string;
    errors:ErrorItem[];
}
export interface ErrorItem{
    section:string;
    code:string;
    details:string;
}

export function isErrorResponse(body: unknown): body is ErrorResponse {
  return (
    typeof body === 'object' &&
    body !== null &&
    typeof (body as ErrorResponse).code === 'string'
  );
}