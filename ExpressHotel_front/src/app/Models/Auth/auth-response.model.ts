export interface AuthResponse {
    status: boolean;
    statusCode: number;
    data: {
        accessToken: string;
        refreshToken: string;
    };
    errors: string[];
}