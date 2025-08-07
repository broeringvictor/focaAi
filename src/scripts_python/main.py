import json
import re
import os
import uuid
import argparse
from datetime import datetime

def clean_line(line):
    """Remove as tags de fonte e espaços em branco desnecessários."""
    cleaned = re.sub(r'<[^>]*>', '', line)
    return cleaned.strip()

def generate_exam_id():
    """Gera um ID único para o exame baseado em UUID."""
    return str(uuid.uuid4())

def parse_exam_questions(file_path, exam_id=None, include_exam_id=True):
    """
    Lê um arquivo de texto do exame, extrai cada questão e suas partes.
    Retorna uma lista de dicionários, onde cada dicionário é uma questão.
    
    Args:
        file_path (str): Caminho para o arquivo de texto com questões
        exam_id (str, optional): ID do exame (gera automaticamente se None)
        include_exam_id (bool): Se deve incluir ExamId nos dados
    
    Returns:
        tuple: (lista de questões, exam_id)
    """
    if exam_id is None and include_exam_id:
        exam_id = generate_exam_id()
    
    # Tentar diferentes encodings para ler o arquivo
    content = None
    encodings = ['utf-8', 'latin-1', 'cp1252', 'iso-8859-1']
    
    for encoding in encodings:
        try:
            with open(file_path, 'r', encoding=encoding) as f:
                content = f.read()
            print(f"Arquivo lido com encoding: {encoding}")
            break
        except UnicodeDecodeError:
            continue
        except Exception as e:
            print(f"Erro ao ler arquivo com {encoding}: {e}")
            continue
    
    if content is None:
        raise ValueError(f"Não foi possível ler o arquivo {file_path} com nenhum encoding suportado")

    # Regex para capturar questões no formato "### Questão X" ou apenas números
    question_blocks = re.split(r'(?:### Questão\s+(\d+)|(?:(?<=\n)|^)\s*(\d+)\s*\n)', content, flags=re.MULTILINE)
    
    # Remove elementos vazios e reorganiza
    clean_blocks = []
    i = 0
    while i < len(question_blocks):
        if question_blocks[i] and question_blocks[i].strip():
            # Se não é um número de questão, adiciona o texto
            if not question_blocks[i].strip().isdigit():
                clean_blocks.append(question_blocks[i])
            else:
                # É um número de questão
                clean_blocks.append(question_blocks[i])
        i += 1
    
    # Separar questões pelo padrão ### Questão ou números isolados
    question_sections = re.split(r'### Questão\s+(\d+)', content)
    if len(question_sections) <= 1:
        # Fallback para padrão simples de números
        question_sections = re.split(r'(?:(?<=\n)|^)\s*(\d+)\s*\n', content, flags=re.MULTILINE)
    
    # Remove o primeiro elemento vazio se existir
    if question_sections and not question_sections[0].strip():
        question_sections = question_sections[1:]
    
    questions = []
    # Processar em pares (número, conteúdo)
    for i in range(0, len(question_sections)-1, 2):
        try:
            question_number = int(question_sections[i])
            question_text = question_sections[i+1].strip()

            # Buscar alternativas no formato (A), (B), (C), (D)
            alternatives_pattern = r'\([A-E]\)'
            alternatives_matches = list(re.finditer(alternatives_pattern, question_text))
            
            if len(alternatives_matches) < 4:
                print(f"Aviso: Questão {question_number} não possui 4 alternativas completas. Encontradas: {len(alternatives_matches)}")
                continue

            # Separar enunciado das alternativas
            first_alternative_pos = alternatives_matches[0].start()
            statement = question_text[:first_alternative_pos].strip()
            alternatives_text = question_text[first_alternative_pos:]

            # Extrair cada alternativa
            alternatives = {}
            for j, match in enumerate(alternatives_matches):
                letter = match.group().replace('(', '').replace(')', '')
                
                # Determinar o início e fim do texto da alternativa
                start_pos = match.end()
                
                if j < len(alternatives_matches) - 1:
                    end_pos = alternatives_matches[j + 1].start() - first_alternative_pos
                    alt_text = alternatives_text[start_pos - first_alternative_pos:end_pos].strip()
                else:
                    alt_text = alternatives_text[start_pos - first_alternative_pos:].strip()
                
                # Limpar o texto da alternativa
                alt_text = clean_line(alt_text)
                alt_text = ' '.join(alt_text.split('\n')).strip()
                
                alternatives[letter] = alt_text

            # Limpar o enunciado
            statement = clean_line(statement)
            statement = ' '.join(statement.split('\n')).strip()
            
            # Garantir que temos pelo menos as alternativas A, B, C, D
            question_data = {
                "Statement": statement,
                "AlternativeA": alternatives.get('A', ''),
                "AlternativeB": alternatives.get('B', ''),
                "AlternativeC": alternatives.get('C', ''),
                "AlternativeD": alternatives.get('D', ''),
                "CorrectAnswer": None  # O gabarito não está no arquivo de prova
            }
            
            if include_exam_id:
                question_data["ExamId"] = exam_id
            
            questions.append((question_number, question_data))
            
        except (ValueError, IndexError) as e:
            print(f"Aviso: Ignorando bloco mal formatado perto do número {question_sections[i] if i < len(question_sections) else 'desconhecido'}. Erro: {e}")

    return questions, exam_id

def save_questions_to_json(questions, output_dir='questoes_json'):
    """Salva cada questão em um arquivo JSON separado."""
    if not os.path.exists(output_dir):
        os.makedirs(output_dir)

    for number, data in questions:
        file_name = f'questao_{number}.json'
        file_path = os.path.join(output_dir, file_name)
        with open(file_path, 'w', encoding='utf-8') as f:
            json.dump(data, f, indent=4, ensure_ascii=False)
        print(f'Salvo: {file_path}')

def save_exam_metadata(exam_id, total_questions, output_dir='questoes_json'):
    """Salva metadados do exame em um arquivo separado."""
    if not os.path.exists(output_dir):
        os.makedirs(output_dir)
    
    metadata = {
        "exam_id": exam_id,
        "total_questions": total_questions,
        "processed_at": datetime.now().isoformat(),
        "version": "1.0"
    }
    
    metadata_file = os.path.join(output_dir, 'exam_metadata.json')
    with open(metadata_file, 'w', encoding='utf-8') as f:
        json.dump(metadata, f, indent=4, ensure_ascii=False)
    
    print(f'Metadados salvos: {metadata_file}')
    return metadata

def update_existing_questions_with_exam_id(output_dir='questoes_json'):
    """
    Carrega questões existentes e adiciona ExamId se não existir.
    Útil para atualizar questões já processadas.
    """
    if not os.path.exists(output_dir):
        print(f"Diretório '{output_dir}' não encontrado.")
        return None
    
    exam_id = generate_exam_id()
    updated_count = 0
    
    json_files = [f for f in os.listdir(output_dir) if f.endswith('.json') and f.startswith('questao_')]
    
    for file_name in json_files:
        file_path = os.path.join(output_dir, file_name)
        
        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                question_data = json.load(f)
            
            # Adiciona ExamId se não existir
            if 'ExamId' not in question_data:
                question_data['ExamId'] = exam_id
                
                with open(file_path, 'w', encoding='utf-8') as f:
                    json.dump(question_data, f, indent=4, ensure_ascii=False)
                
                updated_count += 1
                print(f'Atualizado: {file_name}')
            
        except Exception as e:
            print(f'Erro ao processar {file_name}: {e}')
    
    if updated_count > 0:
        save_exam_metadata(exam_id, updated_count, output_dir)
        print(f'\n{updated_count} questões foram atualizadas com ExamId: {exam_id}')
    else:
        print('\nTodas as questões já possuem ExamId.')
    
    return exam_id

def generate_processing_report(questions, exam_id=None, include_exam_id=True):
    """Gera um relatório resumido do processamento."""
    print("\n" + "="*60)
    print("RELATÓRIO DE PROCESSAMENTO DE QUESTÕES")
    print("="*60)
    
    if include_exam_id and exam_id:
        print(f"ID do Exame: {exam_id}")
    
    print(f"Total de questões: {len(questions)}")
    print(f"Processado em: {datetime.now().strftime('%d/%m/%Y %H:%M:%S')}")
    
    # Verificar questões com possíveis problemas
    problemas = []
    for number, data in questions:
        if not data.get('Statement', '').strip():
            problemas.append(f"Questão {number}: Enunciado vazio")
        if not all([data.get('AlternativeA'), data.get('AlternativeB'), 
                   data.get('AlternativeC'), data.get('AlternativeD')]):
            problemas.append(f"Questão {number}: Alternativas incompletas")
    
    if problemas:
        print("\nQuestões com possíveis problemas:")
        for problema in problemas:
            print(f"  - {problema}")
    else:
        print("\nTodas as questões foram processadas sem problemas aparentes.")
    
    print("="*60)

def main():
    """Função principal com argumentos de linha de comando."""
    parser = argparse.ArgumentParser(
        description='Extrator de questões da OAB - Converte arquivo de texto em questões JSON individuais',
        formatter_class=argparse.RawDescriptionHelpFormatter,
        epilog='''
Exemplos de uso:
  python main.py                           # Processa raw_text.txt com ExamId
  python main.py arquivo.txt               # Processa arquivo específico  
  python main.py --no-exam-id              # Processa sem ExamId (compatibilidade)
  python main.py --update-existing         # Adiciona ExamId a questões existentes
  python main.py -o questoes_output        # Define diretório de saída customizado
  python main.py --aplicar-gabarito        # Aplica gabarito às questões existentes
  python main.py --atualizar-gabarito      # Atualiza questões com gabarito específico
  python main.py --relatorio-gabarito      # Gera relatório de questões com/sem gabarito
  python main.py --classificar-questoes    # Classifica questões por área do direito
  python main.py --relatorio-classificacao # Gera relatório de classificação

NOTA: Para arquivos PDF, use primeiro:
  python extract_pdf_to_text.py arquivo.pdf
  python main.py arquivo_extracted.txt
        '''
    )
    
    parser.add_argument(
        'arquivo', 
        nargs='?', 
        default='raw_text.txt',
        help='Arquivo de texto com questões (padrão: raw_text.txt)'
    )
    
    parser.add_argument(
        '-o', '--output-dir',
        default='questoes_json',
        help='Diretório de saída para arquivos JSON (padrão: questoes_json)'
    )
    
    parser.add_argument(
        '--no-exam-id',
        action='store_true',
        help='Não incluir ExamId nas questões (modo compatibilidade)'
    )
    
    parser.add_argument(
        '--update-existing',
        action='store_true',
        help='Atualizar questões existentes adicionando ExamId'
    )
    
    parser.add_argument(
        '--exam-id',
        type=str,
        help='Especificar ExamId customizado'
    )
    
    parser.add_argument(
        '--aplicar-gabarito',
        action='store_true',
        help='Aplicar gabarito às questões existentes usando gabarito.txt'
    )
    
    parser.add_argument(
        '--atualizar-gabarito',
        action='store_true',
        help='Atualizar questões existentes com novo gabarito'
    )
    
    parser.add_argument(
        '--relatorio-gabarito',
        action='store_true',
        help='Gerar relatório de questões com e sem gabarito'
    )
    
    parser.add_argument(
        '--classificar-questoes',
        action='store_true',
        help='Classificar questões por área do direito usando IA'
    )
    
    parser.add_argument(
        '--relatorio-classificacao',
        action='store_true',
        help='Gerar relatório de classificação das questões'
    )
    
    parser.add_argument(
        '--gabarito-file',
        default='gabarito.txt',
        help='Arquivo de gabarito a ser usado (padrão: gabarito.txt)'
    )
    
    args = parser.parse_args()
    
    # Modo de aplicação de gabarito
    if args.aplicar_gabarito:
        print("Modo: Aplicar gabarito às questões existentes")
        try:
            from aplicar_gabarito import aplicar_gabarito_questoes
            aplicar_gabarito_questoes(args.output_dir, args.gabarito_file)
        except ImportError:
            print("Erro: Módulo 'aplicar_gabarito' não encontrado.")
        except Exception as e:
            print(f"Erro ao aplicar gabarito: {e}")
        return
    
    # Modo de atualização de gabarito
    if args.atualizar_gabarito:
        print("Modo: Atualizar questões com novo gabarito")
        try:
            from atualizar_gabarito import load_answer_key, update_json_files_with_answers
            answer_key = load_answer_key(args.gabarito_file)
            if answer_key:
                update_json_files_with_answers(answer_key, args.output_dir)
            else:
                print("Falha ao carregar gabarito.")
        except ImportError:
            print("Erro: Módulo 'atualizar_gabarito' não encontrado.")
        except Exception as e:
            print(f"Erro ao atualizar gabarito: {e}")
        return
    
    # Modo de relatório de gabarito
    if args.relatorio_gabarito:
        print("Modo: Gerar relatório de gabarito")
        try:
            from aplicar_gabarito import gerar_relatorio_gabarito
            gerar_relatorio_gabarito(args.output_dir)
        except ImportError:
            print("Erro: Módulo 'aplicar_gabarito' não encontrado.")
        except Exception as e:
            print(f"Erro ao gerar relatório: {e}")
        return
    
    # Modo de classificação de questões
    if args.classificar_questoes:
        print("Modo: Classificar questões por área do direito")
        try:
            from pathlib import Path
            from classificar_questoes import classify_and_update_questions
            
            questoes_dir = Path(args.output_dir)
            success = classify_and_update_questions(questoes_dir)
            
            if success:
                print("✓ Classificação concluída com sucesso!")
            else:
                print("✗ Houve erros durante a classificação")
                
        except ImportError:
            print("Erro: Módulo 'classificar_questoes' não encontrado.")
        except Exception as e:
            print(f"Erro ao classificar questões: {e}")
        return
    
    # Modo de relatório de classificação
    if args.relatorio_classificacao:
        print("Modo: Gerar relatório de classificação")
        try:
            from pathlib import Path
            from classificar_questoes import generate_classification_report
            
            questoes_dir = Path(args.output_dir)
            success = generate_classification_report(questoes_dir)
            
            if success:
                print("✓ Relatório gerado com sucesso!")
            else:
                print("✗ Erro ao gerar relatório")
                
        except ImportError:
            print("Erro: Módulo 'classificar_questoes' não encontrado.")
        except Exception as e:
            print(f"Erro ao gerar relatório: {e}")
        return
    
    # Modo de atualização de questões existentes
    if args.update_existing:
        print("Modo: Atualizar questões existentes com ExamId")
        update_existing_questions_with_exam_id(args.output_dir)
        return
    
    # Verificar se arquivo existe
    if not os.path.exists(args.arquivo):
        print(f"Erro: Arquivo '{args.arquivo}' não encontrado.")
        if args.arquivo == 'raw_text.txt':
            print("Dica: Certifique-se de que o arquivo 'raw_text.txt' está no diretório atual")
            print("      ou especifique o caminho completo do arquivo")
        return
    
    # Verificar se é um arquivo PDF
    if args.arquivo.lower().endswith('.pdf'):
        print(f"ERRO: '{args.arquivo}' é um arquivo PDF.")
        print("Para processar PDFs, use primeiro:")
        print(f"  python extract_pdf_to_text.py {args.arquivo}")
        print(f"  python main.py {args.arquivo.replace('.pdf', '_extracted.txt')}")
        return
    
    # Processar questões
    include_exam_id = not args.no_exam_id
    exam_id = args.exam_id if args.exam_id else None
    
    print(f"Processando arquivo: {args.arquivo}")
    if include_exam_id:
        print(f"Modo: Com ExamId {'customizado' if exam_id else 'automático'}")
    else:
        print("Modo: Sem ExamId (compatibilidade)")
    
    try:
        parsed_questions, final_exam_id = parse_exam_questions(
            args.arquivo, 
            exam_id=exam_id,
            include_exam_id=include_exam_id
        )
        
        if parsed_questions:
            save_questions_to_json(parsed_questions, args.output_dir)
            
            if include_exam_id and final_exam_id:
                save_exam_metadata(final_exam_id, len(parsed_questions), args.output_dir)
            
            generate_processing_report(parsed_questions, final_exam_id, include_exam_id)
            
            print(f"\n✓ Processo concluído!")
            print(f"  {len(parsed_questions)} questões salvas em '{args.output_dir}'")
            if include_exam_id and final_exam_id:
                print(f"  ExamId: {final_exam_id}")
        else:
            print("\n✗ Nenhuma questão foi encontrada.")
            print("   Verifique a formatação do arquivo de entrada.")
            
    except Exception as e:
        print(f"\n✗ Erro durante o processamento: {e}")
        return

if __name__ == "__main__":
    main()