"use client";
import ActionDefaultBtn from "@/components/btns/action-default-btn";

export default function Page() {
    return (
        <div className="flex flex-col items-center justify-center min-h-screen bg-gray-100 gap-4">
            <h1 className="text-2xl font-bold mb-4">Cadastro</h1>

            {/* Teste direto com classes DaisyUI */}
            <div className="flex gap-4 mb-6">
                <button className="btn btn-primary">DaisyUI Primary Direto</button>
                <button className="btn btn-secondary">DaisyUI Secondary Direto</button>
                <button className="btn btn-accent">DaisyUI Accent Direto</button>
            </div>

            {/* Teste com o componente */}
            <div className="flex gap-4 mb-6">
                <ActionDefaultBtn variant="primary">Component Primary</ActionDefaultBtn>
                <ActionDefaultBtn variant="secondary">Component Secondary</ActionDefaultBtn>
                <ActionDefaultBtn variant="accent">Component Accent</ActionDefaultBtn>
            </div>

            <ActionDefaultBtn onClick={() => alert("Você está tentando se registrar")}>Registrar</ActionDefaultBtn>
            <p className="text-gray-600 mb-6">Esta página está em construção.</p>
            <p className="text-gray-500">Volte mais tarde para se cadastrar.</p>
        </div>
    );
}