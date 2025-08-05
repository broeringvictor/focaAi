import { api } from "./api";
import { EmailVerificationData, ResetPasswordData, ResentVerificationEmailData, SendResetPasswordCodeData, SignUpData } from "@/app/models/user.models";
import { Response } from "@/app/models/response.model";

// Função utilitária para extrair mensagens de erro do backend
const getErrorMessage = (errorResponse: any): string => {
    // Prioridade: detail > message > title > fallback
    if (errorResponse?.data?.detail) return errorResponse.data.detail;
    if (errorResponse?.data?.message) return errorResponse.data.message;
    if (errorResponse?.data?.title) return errorResponse.data.title;
    if (errorResponse?.message) return errorResponse.message;
    return 'Erro inesperado';
};

// ✅ Função utilitária para processar respostas de sucesso
const handleSuccessResponse = (response: any, defaultMessage: string): Response<null> => {
    return {
        isSuccess: true,
        message: response.data?.message || defaultMessage,
        statusCode: response.status,
        data: null
    };
};

// ✅ Função utilitária para processar respostas de erro
const handleErrorResponse = (error: any, defaultMessage: string): Response<null> => {
    return {
        isSuccess: false,
        message: getErrorMessage(error.response) || defaultMessage,
        statusCode: error.response?.status || error.response?.data?.status || 500
    };
};

export async function signUpRequest({ email, password, fullName }: SignUpData): Promise<Response<null>> {
    try {
        const response = await api.post('/api/v1/identity/create', { email, password, fullName });
        return handleSuccessResponse(response, 'Conta criada com sucesso');
    } catch (error: any) {
        return handleErrorResponse(error, 'Erro ao criar conta');
    }
}

export async function EmailVerificationRequest({ email, verificationCode }: EmailVerificationData): Promise<Response<null>> {
    try {
        const response = await api.post('/api/v1/identity/email-verification', { email, verificationCode });
        return handleSuccessResponse(response, 'Email verificado com sucesso');
    } catch (error: any) {
        return handleErrorResponse(error, 'Erro ao verificar email');
    }
}

export async function ResentVerificationEmailRequest({ email }: ResentVerificationEmailData): Promise<Response<null>> {
    try {
        const response = await api.post('/api/v1/identity/resend-verification', { email });
        return handleSuccessResponse(response, 'Email de verificação reenviado com sucesso');
    } catch (error: any) {
        return handleErrorResponse(error, 'Erro ao reenviar email de verificação');
    }
}

export async function sendResetPasswordCodeRequest({ email }: SendResetPasswordCodeData): Promise<Response<null>> {
    try {
        const response = await api.post('/api/v1/identity/send-reset-password-code', { email });
        return handleSuccessResponse(response, 'Código de redefinição enviado com sucesso');
    } catch (error: any) {
        return handleErrorResponse(error, 'Erro ao enviar código de redefinição de senha');
    }
}

export async function resetPasswordRequest({ email, password, verificationCode }: ResetPasswordData): Promise<Response<null>> {
    try {
        const response = await api.post('/api/v1/identity/set-new-password', { email, password, verificationCode });
        return handleSuccessResponse(response, 'Senha redefinida com sucesso');
    } catch (error: any) {
        return handleErrorResponse(error, 'Erro ao redefinir senha');
    }
}