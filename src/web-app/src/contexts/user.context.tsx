'use client';

import { createContext, ReactNode, useContext, useState } from 'react';
import { 
  signUpRequest, 
  EmailVerificationRequest, 
  ResentVerificationEmailRequest, 
  sendResetPasswordCodeRequest, 
  resetPasswordRequest 
} from '@/services/user.service';
import { 
  SignUpData, 
  EmailVerificationData, 
  ResentVerificationEmailData, 
  SendResetPasswordCodeData 
} from '@/app/models/user.models';
import { Response } from '@/app/models/response.model';

interface UserContextType {
  // States
  loading: boolean;
  error: string | null;
  
  // Methods
  signUp: (data: SignUpData) => Promise<Response<null>>;
  verifyEmail: (data: EmailVerificationData) => Promise<Response<null>>;
  resendVerificationEmail: (data: ResentVerificationEmailData) => Promise<Response<null>>;
  sendResetPasswordCode: (data: SendResetPasswordCodeData) => Promise<Response<null>>;
  resetPassword: (data: { email: string; password: string; token: string }) => Promise<Response<null>>;
  clearError: () => void;
}

const UserContext = createContext<UserContextType>({} as UserContextType);

export function UserProvider({ children }: { children: ReactNode }) {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const clearError = () => setError(null);

  const signUp = async (data: SignUpData): Promise<Response<null>> => {
    setLoading(true);
    setError(null);
    
    try {
      const response = await signUpRequest(data);
      if (!response.isSuccess) {
        setError(response.message || 'Erro ao criar conta');
        
      }

      return response ;
    } catch (err) {
      const errorMessage = 'Erro inesperado ao criar conta';
      setError(errorMessage);
      return {
        isSuccess: false,
        message: errorMessage,
        statusCode: 500
      };
    } finally {
      setLoading(false);
    }
  };

  const verifyEmail = async (data: EmailVerificationData): Promise<Response<null>> => {
    setLoading(true);
    setError(null);
    
    try {
      const response = await EmailVerificationRequest(data);
      
      if (!response.isSuccess) {
        setError(response.message || 'Erro ao verificar email');
      }
      
      return response;
    } catch (err) {
      const errorMessage = 'Erro inesperado ao verificar email';
      setError(errorMessage);
      return {
        isSuccess: false,
        message: errorMessage,
        statusCode: 500
      };
    } finally {
      setLoading(false);
    }
  };

  const resendVerificationEmail = async (data: ResentVerificationEmailData): Promise<Response<null>> => {
    setLoading(true);
    setError(null);
    
    try {
      const response = await ResentVerificationEmailRequest(data);
      
      if (!response.isSuccess) {
        setError(response.message || 'Erro ao reenviar email');
      }
      
      return response;
    } catch (err) {
      const errorMessage = 'Erro inesperado ao reenviar email';
      setError(errorMessage);
      return {
        isSuccess: false,
        message: errorMessage,
        statusCode: 500
      };
    } finally {
      setLoading(false);
    }
  };

  const sendResetPasswordCode = async (data: SendResetPasswordCodeData): Promise<Response<null>> => {
    setLoading(true);
    setError(null);
    
    try {
      const response = await sendResetPasswordCodeRequest(data);
      
      if (!response.isSuccess) {
        setError(response.message || 'Erro ao enviar código de redefinição');
      }
      
      return response;
    } catch (err) {
      const errorMessage = 'Erro inesperado ao enviar código de redefinição';
      setError(errorMessage);
      return {
        isSuccess: false,
        message: errorMessage,
        statusCode: 500
      };
    } finally {
      setLoading(false);
    }
  };

  const resetPassword = async (data: { email: string; password: string; token: string }): Promise<Response<null>> => {
    setLoading(true);
    setError(null);
    
    try {
      const response = await resetPasswordRequest(data);
      
      if (!response.isSuccess) {
        setError(response.message || 'Erro ao redefinir senha');
      }
      
      return response;
    } catch (err) {
      const errorMessage = 'Erro inesperado ao redefinir senha';
      setError(errorMessage);
      return {
        isSuccess: false,
        message: errorMessage,
        statusCode: 500
      };
    } finally {
      setLoading(false);
    }
  };

  return (
    <UserContext.Provider
      value={{
        loading,
        error,
        signUp,
        verifyEmail,
        resendVerificationEmail,
        sendResetPasswordCode,
        resetPassword,
        clearError,
      }}
    >
      {children}
    </UserContext.Provider>
  );
}

// Hook customizado para usar o contexto
export const useUser = () => {
  const context = useContext(UserContext);
  
  if (!context) {
    throw new Error('useUser deve ser usado dentro de um UserProvider');
  }
  
  return context;
};

export { UserContext };