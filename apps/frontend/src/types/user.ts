export interface AuthResponse {
    token: string;
    userId: string;
    email: string;
    expiresIn: number;
}

export interface LoginDto {
    email: string;
    password: string;
}

export interface RegisterDto {
    email: string;
    password: string;
}
