'use client';

import { useState, useContext } from 'react';
import { useForm } from 'react-hook-form';
import { AuthContext } from '@/contexts/auth.context';
import ActionDefaultBtn from '@/components/btns/action-default-btn';
import { SignInData } from '@/app/models/user.models';
import RequestAlerts from '@/components/alerts/requests-alerts.components';

export default function EntrarPage() {
  const { signIn } = useContext(AuthContext);
  const [error, setError] = useState('');

  const { 
    register, 
    handleSubmit, 
    formState: { errors } 
  } = useForm<SignInData>();

  async function onSubmit(data: SignInData) {
    setError('');
    try {
      await signIn(data);
    } catch {
      setError('Credenciais inválidas. Verifique seu email e senha.');
    }
  }

  const baseInputClasses = "w-full px-4 py-3 border rounded-lg focus:ring-2 focus:border-transparent transition-all duration-200 outline-none";
  const errorInputClasses = "border-red-500 focus:ring-red-400";
  const normalInputClasses = "border-gray-300 focus:ring-primary";

  return (
    <div data-theme="pastel" className="min-h-screen bg-gradient-custom flex items-center justify-center p-4">
      <div className="bg-white rounded-2xl shadow-2xl w-full max-w-md p-8">
        <div className="text-center mb-8">
          <h2 className="text-3xl font-bold text-gray-800 mb-2">Seja bem-vindo, novamente!</h2>
          <p className="text-gray-600">Por favor, faça login na sua conta</p>
        </div>

        <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
          <div className="space-y-2">
            <label className="block text-sm font-medium text-gray-700">Email</label>
            <input
              type="email"
              placeholder="Coloque o seu email"
              className={`${baseInputClasses} ${errors.email ? errorInputClasses : normalInputClasses}`}
              {...register('email', { required: 'O email é obrigatório.' })}
            />
            {errors.email && <p className="text-red-500 text-xs mt-1">{errors.email.message}</p>}
          </div>

          <div className="space-y-2">
            <label className="block text-sm font-medium text-gray-700">Senha</label>
            <input
              type="password"
              placeholder="Coloque a sua senha"
              className={`${baseInputClasses} ${errors.password ? errorInputClasses : normalInputClasses}`}
              {...register('password', { required: 'A senha é obrigatória.' })}
            />
            {errors.password && <p className="text-red-500 text-xs mt-1">{errors.password.message}</p>}
            <div className="text-right">
              <a href="/resetar-senha" className="text-sm text-blue-600 hover:text-blue-800 transition-colors">
                Esqueceu a sua senha? 
              </a>
            </div>
          </div>

          {error && (
            <RequestAlerts variant="error" onClose={() => setError('')}>
              {error}
            </RequestAlerts>
          )}

          <ActionDefaultBtn
            type="submit"
            className="w-full"
          >
            Entrar
          </ActionDefaultBtn>
        </form>

        <div className="mt-6">
          <div className="relative">
            <div className="absolute inset-0 flex items-center">
              <div className="w-full border-t border-gray-300"></div>
            </div>
            <div className="relative flex justify-center text-sm">
              <span className="px-2 bg-white text-gray-500">OU</span>
            </div>
          </div>
        </div>

        <div className="text-center mt-8">
          <p className="text-gray-600">
            Não tem uma conta?{" "}
            <a href="/cadastrar" className="text-blue-600 hover:text-blue-800 font-medium transition-colors">
              Cadastre-se
            </a>
          </p>
          <p className="text-gray-600">
            Conta não validada?{" "}
            <a href="/verificar-email" className="text-blue-600 hover:text-blue-800 font-medium transition-colors">
              Validar conta
            </a>
          </p>
        </div>
      </div>
    </div>
  )
}