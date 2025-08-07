import os
import json
from time import sleep
from dotenv import load_dotenv

# Carrega as variáveis de ambiente do arquivo .env
load_dotenv()

# LangChain Imports
from langchain_core.prompts import ChatPromptTemplate
from langchain_core.output_parsers import JsonOutputParser
from pydantic import BaseModel, Field
from langchain_openai import ChatOpenAI

# --- 1. Definição da Estrutura de Saída ---
class Classification(BaseModel):
    classification: str = Field(description="O nome da matéria do enum em maiúsculo, sem o prefixo 'DIREITO_'. Ex: 'ADMINISTRATIVO', 'ETICA'.")
    areaDoDireito: int = Field(description="O número ID da matéria, conforme a lista fornecida.")

def create_langchain_chain():
    """Cria e retorna a cadeia LangChain para classificação."""
    
    # --- 2. Criação do Parser de Saída ---
    parser = JsonOutputParser(pydantic_object=Classification)

    # --- 3. Criação do Prompt ---
    system_prompt = """Você é um assistente especialista em Direito e no Exame da Ordem dos Advogados do Brasil (OAB).
Sua tarefa é classificar questões da prova da OAB em uma das 20 matérias de direito pré-definidas.

**Matérias Válidas para Classificação:**
1: DIREITO_ADMINISTRATIVO
2: DIREITO_AMBIENTAL
3: DIREITO_CIVIL
4: DIREITO_CONSTITUCIONAL
5: DIREITO_DA_CRIANCA_E_DO_ADOLESCENTE
6: DIREITO_DO_CONSUMIDOR
7: DIREITO_DO_TRABALHO
8: DIREITO_EMPRESARIAL
9: DIREITO_INTERNACIONAL
10: DIREITO_TRIBUTARIO
11: DIREITO_PENAL
12: DIREITOS_HUMANOS
13: ETICA
14: FILOSOFIA_DO_DIREITO
15: PROCESSO_CIVIL
16: PROCESSO_DO_TRABALHO
17: PROCESSO_PENAL
18: DIREITO_FINANCEIRO
19: DIREITO_ELEITORAL
20: DIREITO_PREVIDENCIARIO

Para cada questão enviada, analise o conteúdo e responda APENAS com um objeto JSON.

{format_instructions}
"""
    
    prompt = ChatPromptTemplate.from_messages([
        ("system", system_prompt),
        ("human", "{question_text}")
    ])
    
    prompt = prompt.partial(format_instructions=parser.get_format_instructions())

    # --- 4. Inicialização do Modelo de IA ---
    api_key = os.getenv("OPENAI_API_KEY")
    if not api_key:
        raise ValueError("OPENAI_API_KEY não encontrada no arquivo .env")
    
    model = ChatOpenAI(
        model="gpt-3.5-turbo",
        temperature=0,
        openai_api_key=api_key
    )

    # --- 5. Criação da Cadeia (Chain) ---
    chain = prompt | model | parser
    return chain

def classify_and_update_questions(json_dir='questoes_json'):
    """
    Processa os arquivos JSON, classifica as questões usando a cadeia LangChain
    e atualiza os arquivos com a classificação.
    """
    if not os.path.exists(json_dir):
        print(f"Erro: O diretório '{json_dir}' não foi encontrado.")
        return

    print("Iniciando o processo de classificação com LangChain...")
    chain = create_langchain_chain()
    
    json_files = sorted([f for f in os.listdir(json_dir) if f.endswith('.json')], key=lambda x: int(x.split('_')[1].split('.')[0]))

    for file_name in json_files:
        file_path = os.path.join(json_dir, file_name)
        
        with open(file_path, 'r+', encoding='utf-8') as f:
            question_data = json.load(f)
            
            if question_data.get("AreaDoDireito") is not None:
                print(f"[{file_name}] já classificado. Pulando.")
                continue

            formatted_text = (
                f"Statement: {question_data['Statement']}\n"
                f"AlternativeA: {question_data['AlternativeA']}\n"
                f"AlternativeB: {question_data['AlternativeB']}\n"
                f"AlternativeC: {question_data['AlternativeC']}\n"
                f"AlternativeD: {question_data['AlternativeD']}"
            )

            try:
                print(f"[{file_name}] Enviando para classificação...")
                result = chain.invoke({"question_text": formatted_text})
                
                question_data["SubjectClassification"] = result['classification']
                question_data["AreaDoDireito"] = result['areaDoDireito']

                f.seek(0)
                json.dump(question_data, f, indent=4, ensure_ascii=False)
                f.truncate()
                
                print(f"[{file_name}] Classificado como: {result['classification']} ({result['areaDoDireito']})")
                
                sleep(1) 

            except Exception as e:
                print(f"ERRO ao classificar '{file_name}': {e}")
                sleep(5)

    print("\nProcesso de classificação concluído!")

def generate_classification_report(json_dir='questoes_json'):
    """
    Gera um relatório com a contagem de questões por área do direito.
    """
    if not os.path.exists(json_dir):
        print(f"Erro: O diretório '{json_dir}' não foi encontrado.")
        return

    print("\n" + "="*60)
    print("RELATÓRIO DE CLASSIFICAÇÃO DAS QUESTÕES")
    print("="*60)
    
    # Dicionário para mapear IDs para nomes das matérias
    materias_map = {
        1: "DIREITO_ADMINISTRATIVO",
        2: "DIREITO_AMBIENTAL", 
        3: "DIREITO_CIVIL",
        4: "DIREITO_CONSTITUCIONAL",
        5: "DIREITO_DA_CRIANCA_E_DO_ADOLESCENTE",
        6: "DIREITO_DO_CONSUMIDOR",
        7: "DIREITO_DO_TRABALHO",
        8: "DIREITO_EMPRESARIAL",
        9: "DIREITO_INTERNACIONAL",
        10: "DIREITO_TRIBUTARIO",
        11: "DIREITO_PENAL",
        12: "DIREITOS_HUMANOS",
        13: "ETICA",
        14: "FILOSOFIA_DO_DIREITO",
        15: "PROCESSO_CIVIL",
        16: "PROCESSO_DO_TRABALHO",
        17: "PROCESSO_PENAL",
        18: "DIREITO_FINANCEIRO",
        19: "DIREITO_ELEITORAL",
        20: "DIREITO_PREVIDENCIARIO"
    }
    
    # Contadores
    contagem_materias = {}
    total_questoes = 0
    questoes_nao_classificadas = 0
    
    json_files = [f for f in os.listdir(json_dir) if f.endswith('.json')]
    
    for file_name in json_files:
        file_path = os.path.join(json_dir, file_name)
        
        with open(file_path, 'r', encoding='utf-8') as f:
            question_data = json.load(f)
            total_questoes += 1
            
            area_direito = question_data.get("AreaDoDireito")
            
            if area_direito is not None:
                materia_nome = materias_map.get(area_direito, f"MATERIA_ID_{area_direito}")
                contagem_materias[materia_nome] = contagem_materias.get(materia_nome, 0) + 1
            else:
                questoes_nao_classificadas += 1
    
    # Exibir relatório
    print(f"Total de questões processadas: {total_questoes}")
    print(f"Questões não classificadas: {questoes_nao_classificadas}")
    print(f"Questões classificadas: {total_questoes - questoes_nao_classificadas}")
    print("\n" + "-"*60)
    print("DISTRIBUIÇÃO POR ÁREA DO DIREITO:")
    print("-"*60)
    
    # Ordenar por nome da matéria
    for materia in sorted(contagem_materias.keys()):
        count = contagem_materias[materia]
        percentual = (count / total_questoes) * 100 if total_questoes > 0 else 0
        print(f"{materia:<35}: {count:>3} questões ({percentual:>5.1f}%)")
    
    print("\n" + "="*60)
    
    # Salvar relatório em arquivo
    report_file = os.path.join(json_dir, "relatorio_classificacao.txt")
    with open(report_file, 'w', encoding='utf-8') as f:
        f.write("RELATÓRIO DE CLASSIFICAÇÃO DAS QUESTÕES\n")
        f.write("="*60 + "\n\n")
        f.write(f"Total de questões processadas: {total_questoes}\n")
        f.write(f"Questões não classificadas: {questoes_nao_classificadas}\n")
        f.write(f"Questões classificadas: {total_questoes - questoes_nao_classificadas}\n\n")
        f.write("DISTRIBUIÇÃO POR ÁREA DO DIREITO:\n")
        f.write("-"*60 + "\n")
        
        for materia in sorted(contagem_materias.keys()):
            count = contagem_materias[materia]
            percentual = (count / total_questoes) * 100 if total_questoes > 0 else 0
            f.write(f"{materia:<35}: {count:>3} questões ({percentual:>5.1f}%)\n")
    
    print(f"Relatório salvo em: {report_file}")

# --- Execução Principal ---
if __name__ == "__main__":
    classify_and_update_questions()
    generate_classification_report()
