import { useMutation, useQueryClient } from '@tanstack/react-query';
import { identityApi } from '@/lib/api/identity.api';
import { setToken, clearToken } from '@/lib/auth/token';
import { useNavigate } from 'react-router-dom';

export function useLogin() {
    const navigate = useNavigate();
    return useMutation({
        mutationFn: identityApi.login,
        onSuccess: (data) => {
            setToken(data.token);
            navigate('/');
        },
    });
}

export function useRegister() {
    const navigate = useNavigate();
    return useMutation({
        mutationFn: identityApi.register,
        onSuccess: (data) => {
            setToken(data.token);
            navigate('/');
        },
    });
}

export function useLogout() {
    const navigate = useNavigate();
    const queryClient = useQueryClient();

    return () => {
        clearToken();
        queryClient.clear();
        navigate('/login');
    };
}
