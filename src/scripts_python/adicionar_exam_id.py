import json
import os

def update_json_files_with_exam_id(exam_id, json_dir='questoes_json'):
    """
    Itera sobre os arquivos JSON em um diretório, adiciona o ExamId
    e salva as alterações.
    """
    if not os.path.exists(json_dir):
        print(f"Erro: O diretório '{json_dir}' não foi encontrado.")
        print("Certifique-se de que este script está na pasta correta.")
        return

    json_files = [f for f in os.listdir(json_dir) if f.endswith('.json')]
    
    if not json_files:
        print(f"Nenhum arquivo .json encontrado em '{json_dir}'.")
        return
        
    update_count = 0
    print(f"Iniciando a atualização de {len(json_files)} arquivos...")

    for file_name in json_files:
        file_path = os.path.join(json_dir, file_name)
        
        try:
            # Lê o conteúdo do JSON
            with open(file_path, 'r', encoding='utf-8') as f:
                question_data = json.load(f)
            
            # Adiciona ou atualiza o campo ExamId
            question_data['ExamId'] = exam_id
            
            # Salva o arquivo JSON atualizado
            with open(file_path, 'w', encoding='utf-8') as f:
                json.dump(question_data, f, indent=4, ensure_ascii=False)
            
            # print(f"Arquivo '{file_name}' atualizado.") # Descomente para ver cada arquivo
            update_count += 1
        except Exception as e:
            print(f"Erro ao processar o arquivo '{file_name}': {e}")
            
    print(f"\nProcesso concluído! {update_count} arquivos foram atualizados com sucesso.")

# --- Execução Principal ---
if __name__ == "__main__":
    # O ID do 43º Exame Unificado que você forneceu
    ID_DO_EXAME = "d2a032c7-d8a8-4c17-a9a3-024853518a28"
    
    update_json_files_with_exam_id(ID_DO_EXAME)