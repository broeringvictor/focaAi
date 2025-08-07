import json
import os
from pathlib import Path

def carregar_gabarito(arquivo_gabarito='gabarito.txt'):
    """Carrega o gabarito do arquivo de texto."""
    gabarito = {}
    
    if not os.path.exists(arquivo_gabarito):
        print(f"Arquivo de gabarito '{arquivo_gabarito}' não encontrado.")
        return gabarito
    
    with open(arquivo_gabarito, 'r', encoding='utf-8') as f:
        for linha in f:
            linha = linha.strip()
            if ':' in linha:
                numero, resposta = linha.split(':', 1)
                try:
                    gabarito[int(numero)] = resposta.strip().upper()
                except ValueError:
                    continue
    
    print(f"Gabarito carregado: {len(gabarito)} questões")
    return gabarito

def aplicar_gabarito_questoes(questoes_dir='questoes_json', gabarito_file='gabarito.txt'):
    """Aplica o gabarito nas questões JSON."""
    
    if not os.path.exists(questoes_dir):
        print(f"Diretório '{questoes_dir}' não encontrado.")
        return
    
    # Carregar gabarito
    gabarito = carregar_gabarito(gabarito_file)
    if not gabarito:
        print("Nenhum gabarito válido encontrado.")
        return
    
    # Processar questões
    arquivos_json = [f for f in os.listdir(questoes_dir) if f.startswith('questao_') and f.endswith('.json')]
    questoes_atualizadas = 0
    questoes_sem_gabarito = []
    
    for arquivo in sorted(arquivos_json):
        try:
            # Extrair número da questão do nome do arquivo
            numero_questao = int(arquivo.replace('questao_', '').replace('.json', ''))
            
            arquivo_path = os.path.join(questoes_dir, arquivo)
            
            with open(arquivo_path, 'r', encoding='utf-8') as f:
                questao_data = json.load(f)
            
            # Verificar se já tem resposta correta
            if questao_data.get('CorrectAnswer') is not None:
                continue
            
            # Aplicar gabarito se disponível
            if numero_questao in gabarito:
                questao_data['CorrectAnswer'] = gabarito[numero_questao]
                
                # Salvar arquivo atualizado
                with open(arquivo_path, 'w', encoding='utf-8') as f:
                    json.dump(questao_data, f, indent=4, ensure_ascii=False)
                
                questoes_atualizadas += 1
                print(f"Questão {numero_questao}: Resposta {gabarito[numero_questao]} aplicada")
            else:
                questoes_sem_gabarito.append(numero_questao)
                
        except (ValueError, KeyError, FileNotFoundError) as e:
            print(f"Erro ao processar {arquivo}: {e}")
    
    # Relatório
    print(f"\n✓ Processo concluído!")
    print(f"  Questões atualizadas: {questoes_atualizadas}")
    
    if questoes_sem_gabarito:
        print(f"  Questões sem gabarito: {len(questoes_sem_gabarito)}")
        print(f"  Números: {sorted(questoes_sem_gabarito)}")

def gerar_relatorio_gabarito(questoes_dir='questoes_json'):
    """Gera relatório de questões com e sem gabarito."""
    
    if not os.path.exists(questoes_dir):
        print(f"Diretório '{questoes_dir}' não encontrado.")
        return
    
    arquivos_json = [f for f in os.listdir(questoes_dir) if f.startswith('questao_') and f.endswith('.json')]
    
    com_gabarito = []
    sem_gabarito = []
    
    for arquivo in sorted(arquivos_json):
        try:
            numero_questao = int(arquivo.replace('questao_', '').replace('.json', ''))
            arquivo_path = os.path.join(questoes_dir, arquivo)
            
            with open(arquivo_path, 'r', encoding='utf-8') as f:
                questao_data = json.load(f)
            
            if questao_data.get('CorrectAnswer'):
                com_gabarito.append((numero_questao, questao_data['CorrectAnswer']))
            else:
                sem_gabarito.append(numero_questao)
                
        except (ValueError, FileNotFoundError) as e:
            print(f"Erro ao processar {arquivo}: {e}")
    
    print("\n" + "="*60)
    print("RELATÓRIO DE GABARITO")
    print("="*60)
    print(f"Total de questões: {len(arquivos_json)}")
    print(f"Com gabarito: {len(com_gabarito)}")
    print(f"Sem gabarito: {len(sem_gabarito)}")
    
    if sem_gabarito:
        print(f"\nQuestões sem gabarito: {sorted(sem_gabarito)}")
    
    print("\nQuestões com gabarito:")
    for numero, resposta in sorted(com_gabarito):
        print(f"  {numero}: {resposta}")
    
    print("="*60)

if __name__ == "__main__":
    import sys
    
    if len(sys.argv) > 1 and sys.argv[1] == '--relatorio':
        gerar_relatorio_gabarito()
    else:
        aplicar_gabarito_questoes()
        gerar_relatorio_gabarito()
