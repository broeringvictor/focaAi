import { jwtDecode } from "jwt-decode";
import { api } from "./api";
import { parseCookies } from "nookies";
import { User, SignInData } from "@/app/models/user.models";







export async function signInRequest({ email, password }: SignInData) {
    const response = await api.post('/api/v1/identity/authenticate', {
        email,
        password,
    });

    const { token } = response.data.data;
    const decodedToken: { fullName: string, email: string } = jwtDecode(token);

    const user: User = {
        fullName: decodedToken.fullName,
        email: decodedToken.email,
    };

    return {
        token,
        user,
    };
}

export function recoverUserInformation() {
    const { 'nextauth.token': token } = parseCookies();

    if (!token) {
        return null;
    }

    const decodedToken: { fullName: string, email: string } = jwtDecode(token);

    const user: User = {
        fullName: decodedToken.fullName,
        email: decodedToken.email,
    };

    return { user };
}

