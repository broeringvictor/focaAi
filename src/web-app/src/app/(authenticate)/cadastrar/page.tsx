'use client';

import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { useUser } from '@/contexts/user.context';
import ActionDefaultBtn from '@/components/btns/action-default-btn';
import RequestAlerts from '@/components/alerts/requests-alerts.components';
import { SignUpData } from '@/app/models/user.models';
import { setCookie } from 'cookies-next';
import { useRouter } from 'next/navigation';

export default function CadastrarPage() {
  const { signUp, loading, error, clearError } = useUser();
  const [success, setSuccess] = useState('');
  const [googleError, setGoogleError] = useState('');
  const [googleReady, setGoogleReady] = useState(false);
  const router = useRouter();

  const { 
    register, 
    handleSubmit, 
    formState: { errors },
    reset,
    getValues
  } = useForm<SignUpData>();

  async function onSubmit(data: SignUpData) {
    clearError();
    setSuccess('');
    
    const result = await signUp(data);
    
    if (result.isSuccess) {
      setSuccess('Conta criada com sucesso! Verifique seu email.');
      reset();
    }
  }

  // Google Sign-Up (One Tap / Button)
  useEffect(() => {
    setGoogleError('');
    // Avoid duplicate script
    const gsiSrc = 'https://accounts.google.com/gsi/client';
    const present = document.querySelector(`script[src="${gsiSrc}"]`) as HTMLScriptElement | null;
    const onLoad = () => {
      try {
        const clientId = process.env.NEXT_PUBLIC_GOOGLE_CLIENT_ID;
        if (!clientId) {
          setGoogleError('Google Client ID não configurado (NEXT_PUBLIC_GOOGLE_CLIENT_ID).');
          return;
        }
        const google = (window as any).google;
        if (!google?.accounts?.id) return;

        const handleCredential = async (resp: { credential: string }) => {
          setGoogleError('');
          try {
            const fullName = getValues('fullName');
            const apiBase = process.env.NEXT_PUBLIC_API_BASE_URL ?? 'http://localhost:5242';
            const res = await fetch(`${apiBase}/auth/google`, {
              method: 'POST',
              headers: { 'Content-Type': 'application/json' },
              body: JSON.stringify({ idToken: resp.credential, fullName })
            });
            if (!res.ok) {
              const err = await res.json().catch(() => ({}));
              throw new Error(err?.title || err?.message || `Falha ao autenticar (${res.status})`);
            }
            const data = await res.json();
            if (data?.token) {
              // Store JWT for API calls
              setCookie('jwt', data.token, { maxAge: 60 * 60 * 8, sameSite: 'lax' });
              router.push('/');
            } else {
              setGoogleError('Resposta sem token.');
            }
          } catch (e: any) {
            setGoogleError(e?.message || 'Falha no login com Google.');
          }
        };

        google.accounts.id.initialize({
          client_id: clientId,
          callback: handleCredential,
          ux_mode: 'popup',
          auto_select: false
        });

        const container = document.getElementById('g_id_signup');
        if (container) {
          google.accounts.id.renderButton(container, {
            theme: 'outline',
            size: 'large',
            type: 'standard',
            shape: 'pill',
            text: 'signup_with'
          });
          setGoogleReady(true);
        }
      } catch (err: any) {
        setGoogleError(err?.message || 'Erro ao inicializar Google Sign-In.');
      }
    };

    if (present) {
      if ((present as any)._loaded) onLoad();
      else present.addEventListener('load', onLoad, { once: true });
      return;
    }

    const script = document.createElement('script');
    script.src = gsiSrc;
    script.async = true;
    script.defer = true;
    (script as any)._loaded = false;
    script.addEventListener('load', () => { (script as any)._loaded = true; onLoad(); }, { once: true });
    document.body.appendChild(script);

    return () => {
      script.remove();
    };
  }, [getValues, router]);

  // Definindo classes base para garantir consistência
  const baseInputClasses = "w-full px-4 py-3 border rounded-lg focus:ring-2 focus:border-transparent transition-all duration-200 outline-none";
  const errorInputClasses = "border-red-500 focus:ring-red-400";
  const normalInputClasses = "border-gray-300 focus:ring-primary";

  return (
    <div data-theme="pastel" className="min-h-screen bg-gradient-custom flex items-center justify-center p-4">
      <div className="bg-white rounded-2xl shadow-2xl w-full max-w-md p-8">
        <div className="text-center mb-8">
          <h2 className="text-3xl font-bold text-gray-800 mb-2">Registre-se</h2>
          <p className="text-gray-600">Por favor, preencha os dados para criar sua conta</p>
        </div>

        <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
          <div className="space-y-2">
            <label className="block text-sm font-medium text-gray-700">Nome Completo</label>
            <input
              type="text"
              placeholder="Coloque o seu nome completo"
              className={`${baseInputClasses} ${errors.fullName ? errorInputClasses : normalInputClasses}`}
              {...register('fullName', {
                required: 'O nome completo é obrigatório.',
                minLength: {
                  value: 10,
                  message: 'O nome deve ter no mínimo 10 caracteres.'
                },
                maxLength: {
                  value: 100,
                  message: 'O nome deve ter no máximo 100 caracteres.'
                },
                pattern: {
                  value: /^[A-Za-zÀ-ÿ\s]+$/,
                  message: 'Apenas letras e espaços são permitidos.'
                }
              })}
            />
            {errors.fullName && <p className="text-red-500 text-xs mt-1">{errors.fullName.message}</p>}
          </div>
          
          <div className="space-y-2">
            <label className="block text-sm font-medium text-gray-700">Email</label>
            <input
              type="email"
              placeholder="Coloque o seu email"
              className={`w-full ${baseInputClasses} ${errors.email ? errorInputClasses : normalInputClasses}`}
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

          <div className="space-y-2">
            <label className="block text-sm font-medium text-gray-700">Senha</label>
            <input
              type="password"
              placeholder="Coloque a sua senha"
              className={`${baseInputClasses} ${errors.password ? errorInputClasses : normalInputClasses}`}
              {...register('password', {
                required: 'A senha é obrigatória.',
                minLength: {
                  value: 8,
                  message: 'A senha deve ter no mínimo 8 caracteres.'
                },
                pattern: {
                  value: /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[a-zA-Z\d@$!%*?&^]{8,}$/,
                  message: 'A senha precisa de 1 maiúscula, 1 minúscula, 1 número e apenas os caracteres especiais @$!%*?&^ são permitidos.'
                }
              })}
            />
            {errors.password && <p className="text-red-500 text-xs mt-1">{errors.password.message}</p>}
          </div>

          <ActionDefaultBtn
            type="submit"
            className="w-full"
            disabled={loading}
          >
            {loading ? 'Cadastrando...' : 'Cadastrar-se'}
          </ActionDefaultBtn>
        </form>

        {/* Alerts após o formulário */}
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

        {/* Google Sign-Up */}
        <div className="mt-6 flex flex-col items-center gap-3">
          <div id="g_id_signup" className="flex justify-center" />
          {!googleReady && (
            <ActionDefaultBtn type="button" onClick={() => window.location.reload()}>
              Ativar Google Sign-In
            </ActionDefaultBtn>
          )}
          {googleError && (
            <RequestAlerts variant="error" onClose={() => setGoogleError('')}>
              {googleError}
            </RequestAlerts>
          )}
        </div>

        <div className="text-center mt-6">
          <p className="text-gray-600">
            Já tem uma conta?{" "}
            <a href="/entrar" className="text-blue-600 hover:text-blue-800 font-medium transition-colors">
              Faça login
            </a>
          </p>
        </div>
      </div>
    </div>
  )
}
