export type User = {
    fullName: string;
    email: string;
    
}

export type  SignInData = {
    email: string;
    password: string;
}
export type SignUpData = {
    fullName: string;
    email: string;
    password: string;
}

export type SendResetPasswordCodeData = {
    email: string;
}
export type ResetPasswordData = {
    email: string;
    password: string;
    verificationCode: string;
}

export type ResentVerificationEmailData = {
    email: string;
}

export type EmailVerificationData = {
    email: string;
    verificationCode: string;
}

export type AuthContextType = {
    isAuthenticated: boolean;
    user: User | null;
    signIn: (data: SignInData) => Promise<void>;
    signOut: () => void;
}