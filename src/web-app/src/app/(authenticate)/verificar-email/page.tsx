'use client';

import { useState, useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { useUser } from '@/contexts/user.context';
import ActionDefaultBtn from '@/components/btns/action-default-btn';
import RequestAlerts from '@/components/alerts/requests-alerts.components';
import { ResentVerificationEmailData } from '@/app/models/user.models';
import Link from 'next/link';

const MAX_REQUESTS = 3;
const COOLDOWN_MINUTES = 5;

export default function VerificarEmailPage() {
  const { resendVerificationEmail, loading, error, clearError } = useUser();
  const [success, setSuccess] = useState('');
  const [cooldownTime, setCooldownTime] = useState(0);

  const {
    register,
    handleSubmit,
    formState: { errors },
    reset,
    watch,
    setError: setFormError,
    clearErrors,
  } = useForm<ResentVerificationEmailData>();

  const email = watch('email');

  useEffect(() => {
    if (cooldownTime > 0) {
      const timer = setInterval(() => {
        setCooldownTime(prev => {
          if (prev <= 1) {
            clearInterval(timer);
            return 0;
          }
          return prev - 1;
        });
      }, 1000);
      return () => clearInterval(timer);
    }
  }, [cooldownTime]);

  const getRequestStatus = (email: string) => {
    const storedData = localStorage.getItem(`verification_${email}`);
    if (!storedData) {
      return { count: 0, isCoolingDown: false, remainingTime: 0 };
    }
    const { count, timestamp } = JSON.parse(storedData);
    const now = new Date().getTime();
    const timeDiffMinutes = (now - timestamp) / (1000 * 60);

    if (count >= MAX_REQUESTS && timeDiffMinutes < COOLDOWN_MINUTES) {
      const remainingTime = Math.ceil((COOLDOWN_MINUTES - timeDiffMinutes) * 60);
      return { count, isCoolingDown: true, remainingTime };
    } else if (timeDiffMinutes >= COOLDOWN_MINUTES) {
      localStorage.removeItem(`verification_${email}`);
      return { count: 0, isCoolingDown: false, remainingTime: 0 };
    }
    return { count, isCoolingDown: false, remainingTime: 0 };
  };

  async function onSubmit(data: ResentVerificationEmailData) {
    clearError();
    setSuccess('');

    const { isCoolingDown, remainingTime, count } = getRequestStatus(data.email);

    if (isCoolingDown) {
      setCooldownTime(remainingTime);
      setFormError('root.serverError', {
        type: 'manual',
        message: `Você atingiu o limite de solicitações. Tente novamente em ${Math.ceil(remainingTime / 60)} minutos.`,
      });
      return;
    }

    const result = await resendVerificationEmail(data);

    if (result.isSuccess) {
      const newCount = count + 1;
      const now = new Date().getTime();
      localStorage.setItem(`verification_${data.email}`, JSON.stringify({ count: newCount, timestamp: now }));
      
      setSuccess(result.message || 'Se um e-mail válido foi informado, um novo código de verificação foi enviado.');
      reset();

      if (newCount >= MAX_REQUESTS) {
        setCooldownTime(COOLDOWN_MINUTES * 60);
      }
    } else {
        setFormError('root.serverError', {
            type: 'manual',
            message: result.message,
        });
    }
  }

  const baseInputClasses = "w-full px-4 py-3 border rounded-lg focus:ring-2 focus:border-transparent transition-all duration-200 outline-none";
  const errorInputClasses = "border-red-500 focus:ring-red-400";
  const normalInputClasses = "border-gray-300 focus:ring-primary";

  return (
    <div data-theme="pastel" className="min-h-screen bg-gradient-custom flex items-center justify-center p-4">
      <div className="bg-white rounded-2xl shadow-2xl w-full max-w-md p-8">
        <div className="text-center mb-8">
          <h2 className="text-3xl font-bold text-gray-800 mb-2">Verificar E-mail</h2>
          <p className="text-gray-600">Digite seu e-mail para receber um novo código de verificação</p>
        </div>

        <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
          <div className="space-y-2">
            <label className="block text-sm font-medium text-gray-700">Email</label>
            <input
              type="email"
              placeholder="Coloque o seu email"
              className={`${baseInputClasses} ${errors.email ? errorInputClasses : normalInputClasses}`}
              {...register('email', {
                required: 'O email é obrigatório.',
                pattern: {
                  value: /^[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,}$/,
                  message: 'Digite um endereço de email válido (ex: usuario@dominio.com).'
                }
              })}
            />
            {errors.email && <p className="text-red-500 text-xs mt-1">{errors.email.message}</p>}
          </div>

          <ActionDefaultBtn
            type="submit"
            className="w-full"
            disabled={loading || cooldownTime > 0}
          >
            {loading ? 'Enviando...' : cooldownTime > 0 ? `Aguarde ${Math.ceil(cooldownTime / 60)} min` : 'Enviar Código'}
          </ActionDefaultBtn>
        </form>

        {success && (
          <div className="mt-6">
            <RequestAlerts variant="success" onClose={() => setSuccess('')}>
              {success}
            </RequestAlerts>
          </div>
        )}

        {error && (
          <div className="mt-6">
            <RequestAlerts variant="error" onClose={clearError}>
              {error}
            </RequestAlerts>
          </div>
        )}
        
        {errors.root?.serverError && (
            <div className="mt-6">
                <RequestAlerts variant="error" onClose={() => clearErrors('root.serverError')}>
                    {errors.root.serverError.message}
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
