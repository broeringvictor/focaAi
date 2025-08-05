'use client';

import { useEffect, useState } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { useForm } from 'react-hook-form';
import { useUser } from '@/contexts/user.context';
import ActionDefaultBtn from '@/components/btns/action-default-btn';
import RequestAlerts from '@/components/alerts/requests-alerts.components';
import Link from 'next/link';

type ResetPasswordForm = {
  password: string;
  confirmPassword: string;
};

export default function ResetPasswordPage() {
  const { resetPassword, loading, error, clearError } = useUser();
  const [status, setStatus] = useState<'idle' | 'success' | 'error'>('idle');
  const [message, setMessage] = useState('');
  const params = useParams();
  const router = useRouter();

  const email = params?.email as string;
  const code = params?.code as string;

  const {
    register,
    handleSubmit,
    formState: { errors },
    watch,
  } = useForm<ResetPasswordForm>();

  const password = watch('password');

  const onSubmit = async (data: ResetPasswordForm) => {
    clearError();
    setMessage('');

    if (!email || !code) {
      setStatus('error');
      setMessage('Link de redefinição de senha inválido ou incompleto.');
      return;
    }

    const decodedEmail = decodeURIComponent(email);
    const result = await resetPassword({
      email: decodedEmail,
      password: data.password,
      verificationCode: code,
    });

    if (result.isSuccess) {
      setStatus('success');
      setMessage('Senha redefinida com sucesso! Você será redirecionado para a página de login em 5 segundos.');
      setTimeout(() => {
        router.push('/entrar');
      }, 5000);
    } else {
      setStatus('error');
      setMessage(result.message || 'Ocorreu um erro ao redefinir sua senha.');
    }
  };

  return (
    <div className="min-h-screen bg-gradient-custom flex items-center justify-center p-4">
      <div className="bg-white rounded-2xl shadow-2xl w-full max-w-md p-8">
        <div className="text-center mb-8">
          <h2 className="text-3xl font-bold text-gray-800 mb-2">Redefinir Senha</h2>
          <p className="text-gray-600">Por favor, insira sua nova senha.</p>
        </div>

        {status === 'success' ? (
          <div className="text-center">
            <p className="text-green-600">{message}</p>
          </div>
        ) : (
          <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
            <div className="space-y-2">
              <label className="block text-sm font-medium text-gray-700">Nova Senha</label>
              <input
                type="password"
                placeholder="Digite sua nova senha"
                className={`w-full px-4 py-3 border rounded-lg focus:ring-2 focus:border-transparent transition-all duration-200 outline-none ${
                  errors.password ? 'border-red-500 focus:ring-red-400' : 'border-gray-300 focus:ring-primary'
                }`}
                {...register('password', {
                  required: 'A senha é obrigatória.',
                  minLength: {
                    value: 8,
                    message: 'A senha deve ter no mínimo 8 caracteres.',
                  },
                  pattern: {
                    value: /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[a-zA-Z\d@$!%*?&^]{8,}$/,
                    message: 'A senha precisa de 1 maiúscula, 1 minúscula, 1 número e apenas os caracteres especiais @$!%*?&^ são permitidos.',
                  },
                })}
              />
              {errors.password && <p className="text-red-500 text-xs mt-1">{errors.password.message}</p>}
            </div>

            <div className="space-y-2">
              <label className="block text-sm font-medium text-gray-700">Confirmar Nova Senha</label>
              <input
                type="password"
                placeholder="Confirme sua nova senha"
                className={`w-full px-4 py-3 border rounded-lg focus:ring-2 focus:border-transparent transition-all duration-200 outline-none ${
                  errors.confirmPassword ? 'border-red-500 focus:ring-red-400' : 'border-gray-300 focus:ring-primary'
                }`}
                {...register('confirmPassword', {
                  required: 'A confirmação da senha é obrigatória.',
                  validate: (value) => value === password || 'As senhas não coincidem.',
                })}
              />
              {errors.confirmPassword && <p className="text-red-500 text-xs mt-1">{errors.confirmPassword.message}</p>}
            </div>

            <ActionDefaultBtn type="submit" className="w-full" disabled={loading}>
              {loading ? 'Redefinindo...' : 'Redefinir Senha'}
            </ActionDefaultBtn>
          </form>
        )}

        {error && (
          <div className="mt-6">
            <RequestAlerts variant="error" onClose={clearError}>
              {error}
            </RequestAlerts>
          </div>
        )}

        {message && status !== 'success' && (
          <div className="mt-6">
            <RequestAlerts variant={status === 'error' ? 'error' : 'success'} onClose={() => setMessage('')}>
              {message}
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
