import json
import re
import os
import uuid
from datetime import datetime

def clean_line(line):
    """Remove as tags de fonte e espaços em branco desnecessários."""
    cleaned = re.sub(r'<[^>]*>', '', line)
    return cleaned.strip()

def generate_exam_id():
    """Gera um ID único para o exame baseado em UUID."""
    return str(uuid.uuid4())

def parse_exam_questions(file_path, exam_id=None):
    """
    Lê um arquivo de texto do exame, extrai cada questão e suas partes.
    Retorna uma lista de dicionários, onde cada dicionário é uma questão.
    """
    if exam_id is None:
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
                "CorrectAnswer": None,  # O gabarito não está no arquivo de prova
                "ExamId": exam_id  # ID único do exame
            }
            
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

def generate_extraction_report(questions, exam_id):
    """Gera um relatório resumido do processo de extração."""
    print("\n" + "="*60)
    print("RELATÓRIO DE EXTRAÇÃO DE QUESTÕES")
    print("="*60)
    print(f"ID do Exame: {exam_id}")
    print(f"Total de questões extraídas: {len(questions)}")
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
        print("\nTodas as questões foram extraídas sem problemas aparentes.")
    
    print("="*60)

# --- Execução Principal ---
if __name__ == "__main__":
    input_file = 'raw_text.txt'
    
    # Verificar argumentos de linha de comando simples
    import sys
    
    if len(sys.argv) > 1:
        if sys.argv[1] == '--update-existing':
            print("Modo: Atualizar questões existentes com ExamId")
            update_existing_questions_with_exam_id()
            exit()
        elif sys.argv[1] == '--help':
            print("Uso:")
            print("  python extract_questions_from_exam.py              # Processar novo arquivo")
            print("  python extract_questions_from_exam.py --update-existing  # Atualizar questões existentes")
            print("  python extract_questions_from_exam.py --help       # Mostrar esta ajuda")
            exit()
        else:
            input_file = sys.argv[1]
    
    if not os.path.exists(input_file):
        print(f"Erro: Arquivo '{input_file}' não encontrado.")
        print("Tentando atualizar questões existentes...")
        update_existing_questions_with_exam_id()
    else:
        print(f"Extraindo questões do arquivo: {input_file}")
        parsed_questions, exam_id = parse_exam_questions(input_file)
        
        if parsed_questions:
            save_questions_to_json(parsed_questions)
            save_exam_metadata(exam_id, len(parsed_questions))
            generate_extraction_report(parsed_questions, exam_id)
            print(f"\nExtração concluída! {len(parsed_questions)} questões foram salvas na pasta 'questoes_json'.")
            print(f"ID do Exame: {exam_id}")
        else:
            print("\nNenhuma questão foi encontrada. Verifique a formatação do arquivo.")
