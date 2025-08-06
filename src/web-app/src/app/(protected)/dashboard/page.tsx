'use client';

import { useContext } from 'react';
import { AuthContext } from '@/contexts/auth.context';

export default function DashboardPage() {
  const { user, isAuthenticated, signOut } = useContext(AuthContext);

  if (!isAuthenticated || !user) {
    return (
      <div style={{ padding: 32 }}>
        <p>Carregando...</p>
      </div>
    );
  }

  return (
    <div style={{ padding: 32, maxWidth: 800, margin: '0 auto' }}>
      <header style={{ marginBottom: 32, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <h1>Dashboard</h1>
        <button
          onClick={signOut}
          className="btn btn-error"
        >
          Sair
        </button>
      </header>

      <div style={{ background: '#f5f5f5', padding: 24, borderRadius: 8 }}>
        <h2>Bem-vindo, {user.fullName}!</h2>
        <p><strong>Email:</strong> {user.email}</p>
        <p><strong>Status:</strong> Autenticado</p>
      </div>

      <div style={{ marginTop: 32 }}>
        <h3>Funcionalidades</h3>
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: 16, marginTop: 16 }}>
          <div style={{ padding: 16, border: '1px solid #ddd', borderRadius: 8 }}>
            <h4>Perfil</h4>
            <p>Gerencie suas informações pessoais</p>
          </div>
          <div style={{ padding: 16, border: '1px solid #ddd', borderRadius: 8 }}>
            <h4>Configurações</h4>
            <p>Ajuste suas preferências</p>
          </div>
          <div style={{ padding: 16, border: '1px solid #ddd', borderRadius: 8 }}>
            <h4>Relatórios</h4>
            <p>Visualize dados e estatísticas</p>
          </div>
        </div>
      </div>
    </div>
  );
}