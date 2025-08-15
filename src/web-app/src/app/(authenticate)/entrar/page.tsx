'use client';

import { useEffect, useState, useContext } from 'react';
import { useForm } from 'react-hook-form';
import { AuthContext } from '@/contexts/auth.context';
import ActionDefaultBtn from '@/components/btns/action-default-btn';
import { SignInData } from '@/app/models/user.models';
import RequestAlerts from '@/components/alerts/requests-alerts.components';
import { setCookie } from 'cookies-next';
import { useRouter } from 'next/navigation';

export default function EntrarPage() {
  const { signIn } = useContext(AuthContext);
  const [error, setError] = useState('');
  const [googleError, setGoogleError] = useState('');
  const [googleReady, setGoogleReady] = useState(false);
  const router = useRouter();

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

  // Google Sign-In (login)
  useEffect(() => {
    setGoogleError('');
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
            const apiBase = process.env.NEXT_PUBLIC_API_BASE_URL ?? 'http://localhost:5242';
            const res = await fetch(`${apiBase}/auth/google`, {
              method: 'POST',
              headers: { 'Content-Type': 'application/json' },
              body: JSON.stringify({ idToken: resp.credential })
            });
            if (!res.ok) {
              const err = await res.json().catch(() => ({}));
              throw new Error(err?.title || err?.message || `Falha ao autenticar (${res.status})`);
            }
            const data = await res.json();
            if (data?.token) {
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

        const container = document.getElementById('g_id_login');
        if (container) {
          google.accounts.id.renderButton(container, {
            theme: 'outline',
            size: 'large',
            type: 'standard',
            shape: 'pill',
            text: 'signin_with'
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
  }, [router]);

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

        {/* Google Sign-In */}
        <div className="mt-6 flex flex-col items-center gap-3">
          <div id="g_id_login" className="flex justify-center" />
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