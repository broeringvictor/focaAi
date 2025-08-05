'use client';

import { useContext } from 'react';
import Link from 'next/link';
import { AuthContext } from '@/contexts/auth.context';
import ThemeControllerButton from '../btns/theme-controller-btn';

export default function DefaultMenu() {
  const { isAuthenticated, user, signOut } = useContext(AuthContext);

  return (
    <div className="navbar bg-primary text-primary-content">
      <div className="flex-1">
        <Link href="/" className="btn btn-ghost text-xl">
          FocaAi
        </Link>
        <ul className="menu menu-horizontal px-1">
          <li>
            <Link href="/">Home</Link>
          </li>
          <li>
            <Link href="/sobre">Sobre</Link>
          </li>
        </ul>
      </div>

      <div className="flex-none gap-2">
        {isAuthenticated ? (
          <div className="dropdown dropdown-end">
            <div tabIndex={0} role="button" className="btn btn-ghost">
              <div className="w-full">
                <p>{user?.fullName}</p>
              </div>
            </div>
            <ul
              tabIndex={0}
              className="menu menu-sm dropdown-content bg-base-100 rounded-box z-[1] mt-3 w-52 p-2 shadow"
            >
              <li>
                <Link href="/dashboard" className="justify-between">
                  Dashboard
                </Link>
              </li>
              <li>
                <a onClick={signOut}>Logout</a>
              </li>
            </ul>
          </div>
        ) : (
          <ul className="menu menu-horizontal px-1">
            <li>
              <Link href="/cadastrar">Cadastrar</Link>
            </li>
            <li>
              <Link href="/entrar">Entrar</Link>
            </li>
          </ul>
        )}
        <ThemeControllerButton />
      </div>
    </div>
  );
}
