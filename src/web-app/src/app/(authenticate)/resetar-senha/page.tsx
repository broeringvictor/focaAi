'use client';

import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { useUser } from '@/contexts/user.context';
import ActionDefaultBtn from '@/components/btns/action-default-btn';
import RequestAlerts from '@/components/alerts/requests-alerts.components';
import { SendResetPasswordCodeData } from '@/app/models/user.models';
import Link from 'next/link';

export default function ResetarSenhaPage() {
  const { sendResetPasswordCode, loading, error, clearError } = useUser();
  const [success, setSuccess] = useState('');

  const { 
    register, 
    handleSubmit, 
    formState: { errors },
    reset 
  } = useForm<SendResetPasswordCodeData>();

  async function onSubmit(data: SendResetPasswordCodeData) {
    clearError();
    setSuccess('');
    
    const result = await sendResetPasswordCode(data);
    
    if (result.isSuccess) {
      setSuccess('Se um e-mail válido foi informado, um código de redefinição de senha foi enviado.');
      reset();
    }
  }

  const baseInputClasses = "w-full px-4 py-3 border rounded-lg focus:ring-2 focus:border-transparent transition-all duration-200 outline-none";
  const errorInputClasses = "border-red-500 focus:ring-red-400";
  const normalInputClasses = "border-gray-300 focus:ring-primary";

  return (
    <div data-theme="pastel" className="min-h-screen bg-gradient-custom flex items-center justify-center p-4">
      <div className="bg-white rounded-2xl shadow-2xl w-full max-w-md p-8">
        <div className="text-center mb-8">
          <h2 className="text-3xl font-bold text-gray-800 mb-2">Redefinir Senha</h2>
          <p className="text-gray-600">Digite seu e-mail para receber o código de redefinição</p>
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
            disabled={loading}
          >
            {loading ? 'Enviando...' : 'Enviar Código'}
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

        <div className="text-center mt-8">
          <Link href="/entrar" className="text-blue-600 hover:text-blue-800 font-medium transition-colors">
            Voltar para o Login
          </Link>
        </div>
      </div>
    </div>
  );
}
