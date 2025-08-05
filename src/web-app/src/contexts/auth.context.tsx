'use client';

import {createContext, ReactNode, useEffect, useState} from "react";
import {setCookie, parseCookies} from 'nookies'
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
                    }
                } catch {
                    setUser(null);
                    setCookie(undefined, 'nextauth.token', '', { maxAge: -1 });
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
        })

        api.defaults.headers['Authorization'] = `Bearer ${token}`;

        setUser(user)

        router.push('/dashboard');
    }

    if (loading) {
        return <div>Carregando...</div>;
    }

    return (
        <AuthContext.Provider value={{user, isAuthenticated, signIn}}>
            {children}
        </AuthContext.Provider>
    )
}