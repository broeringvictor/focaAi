'use client';

import { useContext, useEffect } from 'react';
import { AuthContext } from '@/contexts/auth.context';
import { useRouter } from 'next/navigation';
import DefaultMenu from '@/components/nav-bar/default-menu';

export default function ProtectedLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  const { isAuthenticated, user } = useContext(AuthContext);
  const router = useRouter();

  useEffect(() => {
    if (!isAuthenticated && user === null) {
      router.push('/entrar');
    }
  }, [isAuthenticated, user, router]);

  if (!isAuthenticated) {
    return <div>Carregando...</div>;
  }

  return (
    <>
      <DefaultMenu />
      {children}
    </>
  );
}