import json
import os
import re

def load_answer_key(file_path='gabarito.txt'):
    """
    Lê o arquivo de gabarito e o carrega em um dicionário.
    Ex: {'1': 'C', '2': 'C', ...}
    """
    if not os.path.exists(file_path):
        print(f"Erro: Arquivo de gabarito '{file_path}' não encontrado.")
        return None
        
    answer_key = {}
    with open(file_path, 'r', encoding='utf-8') as f:
        for line in f:
            if ':' in line:
                parts = line.strip().split(':')
                number = parts[0]
                answer = parts[1]
                answer_key[number] = answer
    print("Gabarito carregado com sucesso.")
    return answer_key

def update_json_files_with_answers(answer_key, json_dir='questoes_json'):
    """
    Itera sobre os arquivos JSON no diretório, atualiza o campo 'CorrectAnswer'
    e salva os arquivos.
    """
    if not os.path.exists(json_dir):
        print(f"Erro: Diretório '{json_dir}' com os arquivos JSON não foi encontrado.")
        return

    json_files = [f for f in os.listdir(json_dir) if f.endswith('.json')]
    
    if not json_files:
        print(f"Nenhum arquivo .json encontrado em '{json_dir}'.")
        return
        
    update_count = 0
    for file_name in json_files:
        # Extrai o número da questão do nome do arquivo (ex: 'questao_1.json' -> '1')
        match = re.search(r'questao_(\d+)\.json', file_name)
        if not match:
            continue
            
        question_number = match.group(1)
        
        if question_number in answer_key:
            file_path = os.path.join(json_dir, file_name)
            
            # Lê o conteúdo do JSON
            with open(file_path, 'r', encoding='utf-8') as f:
                question_data = json.load(f)
            
            # Atualiza o campo com a resposta correta
            question_data['CorrectAnswer'] = answer_key[question_number]
            
            # Salva o arquivo JSON atualizado
            with open(file_path, 'w', encoding='utf-8') as f:
                json.dump(question_data, f, indent=4, ensure_ascii=False)
            
            print(f"Arquivo '{file_name}' atualizado com a resposta '{answer_key[question_number]}'.")
            update_count += 1
            
    print(f"\nProcesso concluído! {update_count} arquivos foram atualizados.")

# --- Execução Principal ---
if __name__ == "__main__":
    answers = load_answer_key()
    if answers:
        update_json_files_with_answers(answers)