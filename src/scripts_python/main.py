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
    
    with open(file_path, 'r', encoding='utf-8') as f:
        content = f.read()

    # Regex mais robusta que captura a primeira questão e todas as subsequentes
    question_blocks = re.split(r'(?:(?<=\n)|^)\s*(\d+)\s*\n', content, flags=re.MULTILINE)
    
    # Remove o primeiro elemento vazio se existir
    if question_blocks and not question_blocks[0].strip():
        question_blocks = question_blocks[1:]
    
    questions = []
    # Processar em pares (número, conteúdo)
    for i in range(0, len(question_blocks)-1, 2):
        try:
            question_number = int(question_blocks[i])
            question_text = question_blocks[i+1].strip()

            # Regex para separar o enunciado das alternativas
            match = re.search(r'\([A-Z]\)', question_text)
            if not match:
                continue

            statement_end_index = match.start()
            statement = question_text[:statement_end_index].strip()
            alternatives_text = question_text[statement_end_index:]

            # Regex para extrair cada alternativa
            alternatives = re.split(r'\((B|C|D)\)', alternatives_text)
            
            # Limpa e organiza as alternativas extraídas
            alt_a = clean_line(alternatives[0].replace('(A)', ''))
            alt_b = clean_line(alternatives[2]) if len(alternatives) > 2 else ""
            alt_c = clean_line(alternatives[4]) if len(alternatives) > 4 else ""
            alt_d = clean_line(alternatives[6]) if len(alternatives) > 6 else ""

            # Junta linhas que possam ter sido quebradas no meio do texto
            statement = ' '.join(statement.split('\n')).strip()
            alt_a = ' '.join(alt_a.split('\n')).strip()
            alt_b = ' '.join(alt_b.split('\n')).strip()
            alt_c = ' '.join(alt_c.split('\n')).strip()
            alt_d = ' '.join(alt_d.split('\n')).strip()
            
            question_data = {
                "Statement": statement,
                "AlternativeA": alt_a,
                "AlternativeB": alt_b,
                "AlternativeC": alt_c,
                "AlternativeD": alt_d,
                "CorrectAnswer": None  # O gabarito não está no arquivo de prova
            }
            
            if include_exam_id:
                question_data["ExamId"] = exam_id
            
            questions.append((question_number, question_data))
            
        except (ValueError, IndexError) as e:
            print(f"Aviso: Ignorando bloco mal formatado perto do número {question_blocks[i]}. Erro: {e}")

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
    
    args = parser.parse_args()
    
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