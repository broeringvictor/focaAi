'use client';

import { useEffect, useState } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { useUser } from '@/contexts/user.context';
import ActionDefaultBtn from '@/components/btns/action-default-btn';
import RequestAlerts from '@/components/alerts/requests-alerts.components';
import Link from 'next/link';

// Ícones para feedback visual
const CheckCircleIcon = () => (
  <svg xmlns="http://www.w3.org/2000/svg" className="h-16 w-16 text-green-500 mx-auto mb-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
  </svg>
);

const XCircleIcon = () => (
  <svg xmlns="http://www.w3.org/2000/svg" className="h-16 w-16 text-red-500 mx-auto mb-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z" />
  </svg>
);

const MailIcon = () => (
    <svg xmlns="http://www.w3.org/2000/svg" className="h-16 w-16 text-blue-500 mx-auto mb-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
    </svg>
);


export default function EmailVerificationPage() {
  const { verifyEmail, resendVerificationEmail, loading: contextLoading, error: contextError, clearError } = useUser();
  const [status, setStatus] = useState<'loading' | 'success' | 'error'>('loading');
  const [message, setMessage] = useState('Verificando seu e-mail, por favor aguarde...');
  const [localError, setLocalError] = useState<string | null>(null);

  const params = useParams();
  const router = useRouter();

  // O hook `useParams` captura os parâmetros da sua rota atual: `verificar-email/[email]/[code]`
  const email = params?.email as string;
  const verificationCode = params?.code as string;

  // Função para lidar com a verificação inicial
  const handleVerification = async (decodedEmail: string, code: string) => {
    const result = await verifyEmail({ email: decodedEmail, verificationCode: code });

    if (result.isSuccess) {
      setStatus('success');
      setMessage('Seu e-mail foi verificado com sucesso! Você será redirecionado para a página de login em 5 segundos.');
      setTimeout(() => {
        router.push('/entrar');
      }, 5000);
    } else {
      setStatus('error');
      setMessage(result.message || 'Ocorreu um erro ao verificar seu e-mail. O link pode ser inválido ou ter expirado.');
      setLocalError(result.message || 'Erro desconhecido.');
    }
  };

  // Efeito para rodar a verificação assim que os parâmetros da rota estiverem disponíveis
  useEffect(() => {
    if (email && verificationCode) {
      const decodedEmail = decodeURIComponent(email);
      handleVerification(decodedEmail, verificationCode);
    } else if (params) { // Se os parâmetros já foram carregados, mas estão incompletos
      setStatus('error');
      setMessage('Link de verificação inválido ou incompleto.');
      setLocalError('O e-mail ou código de verificação não foram encontrados na URL.');
    }
    // A dependência `params` garante que o efeito rode assim que os parâmetros da URL forem resolvidos pelo Next.js
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [params]);

  // Função para reenviar o e-mail
  const handleResendEmail = async () => {
    clearError();
    setLocalError(null);
    setStatus('loading');
    setMessage('Reenviando e-mail de verificação...');
    
    // Garante que temos um e-mail antes de tentar reenviar
    if (!email) {
        setStatus('error');
        setMessage('Não foi possível identificar o e-mail para o reenvio.');
        setLocalError('O e-mail não foi encontrado na URL.');
        return;
    }

    const decodedEmail = decodeURIComponent(email);
    const result = await resendVerificationEmail({ email: decodedEmail });

    if (result.isSuccess) {
        setStatus('success');
        setMessage('Um novo e-mail de verificação foi enviado com sucesso! Por favor, verifique sua caixa de entrada e clique no novo link.');
    } else {
        setStatus('error');
        setMessage(result.message || 'Não foi possível reenviar o e-mail de verificação.');
        setLocalError(result.message || 'Erro ao reenviar.');
    }
  };

  const renderContent = () => {
    switch (status) {
      case 'loading':
        return (
          <>
            <MailIcon />
            <h2 className="text-3xl font-bold text-gray-800 mb-2">Verificando...</h2>
            <p className="text-gray-600">{message}</p>
          </>
        );
      case 'success':
        return (
          <>
            <CheckCircleIcon />
            <h2 className="text-3xl font-bold text-green-600 mb-2">Sucesso!</h2>
            <p className="text-gray-600">{message}</p>
          </>
        );
      case 'error':
        return (
          <>
            <XCircleIcon />
            <h2 className="text-3xl font-bold text-red-600 mb-2">Falha na Verificação</h2>
            <p className="text-gray-600 mb-6">{message}</p>
            <ActionDefaultBtn
              onClick={handleResendEmail}
              disabled={contextLoading}
            >
              {contextLoading ? 'Enviando...' : 'Reenviar E-mail de Verificação'}
            </ActionDefaultBtn>
          </>
        );
    }
  };

  return (
    <div className="min-h-screen bg-gradient-custom flex items-center justify-center p-4">
      <div className="bg-white rounded-2xl shadow-2xl w-full max-w-md p-8">
        <div className="text-center">
          {renderContent()}
        </div>

        {(localError || contextError) && (
          <div className="mt-6">
            <RequestAlerts variant="error" onClose={() => { setLocalError(null); clearError(); }}>
              {localError || contextError}
            </RequestAlerts>
          </div>
        )}

        <div className="text-center mt-8">
          <Link href="/entrar" className="text-blue-600 hover:text-blue-800 font-medium transition-colors">
            Voltar para o Login
          </Link>
        </div>
      </div>
    </div>
  );
}
