'use client';

import { useContext, useEffect } from 'react';
import { AuthContext } from '@/contexts/auth.context';
import { useRouter } from 'next/navigation';
import DefaultMenu from '@/components/nav-bar/default-menu';
import { UserProvider } from '@/contexts/user.context';

export default function AuthenticateLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <>
      <UserProvider>
        {children}
      </UserProvider>
    </>
  );
}