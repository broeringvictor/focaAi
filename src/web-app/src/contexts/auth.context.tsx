'use client';

import {createContext, ReactNode, useEffect, useState} from "react";
import {setCookie, parseCookies, destroyCookie} from 'nookies'
import { useRouter } from 'next/navigation'
import {User, SignInData, AuthContextType} from "@/app/models/user.models";

import {recoverUserInformation, signInRequest} from "@/services/auth.service";
import {api} from "@/services/api";




export const AuthContext = createContext({} as AuthContextType)

export function AuthProvider({children}: { children: ReactNode }) {
    const [user, setUser] = useState<User | null>(null);
    const [loading, setLoading] = useState(true);
    const router = useRouter();

    const isAuthenticated = !!user;

    useEffect(() => {
        async function validateToken() {
            const { 'nextauth.token': token } = parseCookies();

            if (token) {
                try {
                    const recoveredUser = recoverUserInformation();
                    if (recoveredUser) {
                        setUser(recoveredUser.user);
                        api.defaults.headers['Authorization'] = `Bearer ${token}`;
                    }
                } catch {
                    setUser(null);
                    destroyCookie(undefined, 'nextauth.token');
                }
            }
            setLoading(false);
        }

        validateToken();
    }, []);

    async function signIn({email, password}: SignInData) {
        const {token, user} = await signInRequest({
            email,
            password,
        })

        setCookie(undefined, 'nextauth.token', token, {
            maxAge: 60 * 60, // 1 hour
            path: '/',
        })

        api.defaults.headers['Authorization'] = `Bearer ${token}`;

        setUser(user)

        router.push('/dashboard');
    }

    function signOut() {
        destroyCookie(undefined, 'nextauth.token');
        delete api.defaults.headers['Authorization'];
        setUser(null);
        router.push('/entrar');
    }

    if (loading) {
        return <div>Carregando...</div>;
    }

    return (
        <AuthContext.Provider value={{user, isAuthenticated, signIn, signOut}}>
            {children}
        </AuthContext.Provider>
    )
}