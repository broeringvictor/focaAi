"""Módulo para classificação de questões usando IA."""

import logging
from pathlib import Path
from typing import Dict, Any, Optional
from time import sleep

from langchain_core.prompts import ChatPromptTemplate
from langchain_core.output_parsers import JsonOutputParser
from pydantic import BaseModel, Field
from langchain_openai import ChatOpenAI

from utils.config import OPENAI_API_KEY, LLM_CONFIG, AREAS_DIREITO, RATE_LIMIT_CONFIG
from utils.file_utils import load_all_questions, save_json
from utils.text_processing import format_question_for_llm

logger = logging.getLogger(__name__)

class Classification(BaseModel):
    """Modelo para estrutura de saída da classificação."""
    classification: str = Field(
        description="O nome da matéria do enum em maiúsculo, sem o prefixo 'DIREITO_'. Ex: 'ADMINISTRATIVO', 'ETICA'."
    )
    areaDoDireito: int = Field(
        description="O número ID da matéria, conforme a lista fornecida."
    )

class QuestionClassifier:
    """Classe para classificação de questões usando LangChain."""
    
    def __init__(self):
        if not OPENAI_API_KEY:
            raise ValueError("OPENAI_API_KEY não encontrada no arquivo .env")
        self.chain = self._create_langchain_chain()
    
    def _create_langchain_chain(self):
        """Cria e retorna a cadeia LangChain para classificação."""
        parser = JsonOutputParser(pydantic_object=Classification)
        
        # Criar lista de matérias formatada
        materias_texto = "\n".join([f"{id}: {nome}" for id, nome in AREAS_DIREITO.items()])
        
        system_prompt = f"""Você é um assistente especialista em Direito e no Exame da Ordem dos Advogados do Brasil (OAB).
Sua tarefa é classificar questões da prova da OAB em uma das 20 matérias de direito pré-definidas.

**Matérias Válidas para Classificação:**
{materias_texto}

Para cada questão enviada, analise o conteúdo e responda APENAS com um objeto JSON.

{{format_instructions}}
"""
        
        prompt = ChatPromptTemplate.from_messages([
            ("system", system_prompt),
            ("human", "{question_text}")
        ])
        
        prompt = prompt.partial(format_instructions=parser.get_format_instructions())
        
        model = ChatOpenAI(
            model=LLM_CONFIG["classification_model"],
            temperature=0,
            openai_api_key=OPENAI_API_KEY
        )
        
        return prompt | model | parser
    
    def classify_question(self, question_data: Dict[str, Any]) -> Optional[Dict[str, Any]]:
        """
        Classifica uma única questão.
        
        Args:
            question_data: Dados da questão
            
        Returns:
            Dicionário com classificação ou None em caso de erro
        """
        try:
            formatted_text = format_question_for_llm(question_data)
            result = self.chain.invoke({"question_text": formatted_text})
            
            return {
                "SubjectClassification": result['classification'],
                "AreaDoDireito": result['areaDoDireito']
            }
        except Exception as e:
            logger.error(f"Erro ao classificar questão: {e}")
            return None

def classify_and_update_questions(questoes_dir: Path) -> bool:
    """
    Processa os arquivos JSON, classifica as questões e atualiza os arquivos.
    
    Args:
        questoes_dir: Diretório com as questões
        
    Returns:
        True se o processo foi bem-sucedido
    """
    try:
        logger.info("Iniciando o processo de classificação com LangChain...")
        
        # Carregar questões (filtrar apenas questões válidas)
        questoes_dados = load_all_questions(questoes_dir)
        if not questoes_dados:
            logger.error("Nenhuma questão encontrada para classificar")
            return False
        
        # Filtrar apenas arquivos de questões (questao_X.json)
        questoes_filtradas = {
            nome: dados for nome, dados in questoes_dados.items()
            if nome.startswith('questao_') and nome.endswith('.json')
        }
        
        if not questoes_filtradas:
            logger.error("Nenhuma questão válida encontrada para classificar")
            return False
        
        classifier = QuestionClassifier()
        
        # Processar questões em ordem numérica
        sorted_files = sorted(
            questoes_filtradas.keys(),
            key=lambda x: int(x.replace('questao_', '').replace('.json', ''))
        )
        
        processed_count = 0
        skipped_count = 0
        error_count = 0
        
        for file_name in sorted_files:
            question_data = questoes_filtradas[file_name]
            
            # Verificar se já foi classificada
            if question_data.get("AreaDoDireito") is not None:
                logger.debug(f"[{file_name}] já classificado. Pulando.")
                skipped_count += 1
                continue
            
            logger.info(f"[{file_name}] Enviando para classificação...")
            
            # Classificar questão
            classification = classifier.classify_question(question_data)
            
            if classification:
                # Atualizar dados da questão
                question_data.update(classification)
                
                # Salvar arquivo atualizado
                file_path = questoes_dir / file_name
                if save_json(question_data, file_path, indent=4):
                    area_nome = AREAS_DIREITO.get(classification['AreaDoDireito'], 'DESCONHECIDO')
                    logger.info(f"[{file_name}] Classificado como: {area_nome} ({classification['AreaDoDireito']})")
                    processed_count += 1
                else:
                    logger.error(f"[{file_name}] Erro ao salvar arquivo")
                    error_count += 1
            else:
                logger.error(f"[{file_name}] Falha na classificação")
                error_count += 1
                # Pausar um pouco mais em caso de erro
                sleep(RATE_LIMIT_CONFIG["error_sleep"])
                continue
            
            # Rate limiting
            sleep(RATE_LIMIT_CONFIG["default_sleep"])
        
        # Relatório final
        total = len(sorted_files)
        logger.info("\n" + "="*60)
        logger.info("RELATÓRIO DE CLASSIFICAÇÃO")
        logger.info("="*60)
        logger.info(f"Total de questões: {total}")
        logger.info(f"Processadas: {processed_count}")
        logger.info(f"Já classificadas: {skipped_count}")
        logger.info(f"Erros: {error_count}")
        logger.info("="*60)
        
        return error_count == 0
        
    except Exception as e:
        logger.error(f"Erro no processo de classificação: {e}")
        return False

def generate_classification_report(questoes_dir: Path) -> bool:
    """
    Gera um relatório com a contagem de questões por área do direito.
    
    Args:
        questoes_dir: Diretório com as questões
        
    Returns:
        True se o relatório foi gerado com sucesso
    """
    try:
        questoes_dados = load_all_questions(questoes_dir)
        if not questoes_dados:
            logger.error("Nenhuma questão encontrada para o relatório")
            return False
        
        # Filtrar apenas arquivos de questões válidas
        questoes_filtradas = {
            nome: dados for nome, dados in questoes_dados.items()
            if nome.startswith('questao_') and nome.endswith('.json')
        }
        
        # Contadores
        contagem_materias = {}
        total_questoes = len(questoes_filtradas)
        questoes_nao_classificadas = 0
        
        for file_name, question_data in questoes_filtradas.items():
            area_direito = question_data.get("AreaDoDireito")
            
            if area_direito is not None:
                materia_nome = AREAS_DIREITO.get(area_direito, f"MATERIA_ID_{area_direito}")
                contagem_materias[materia_nome] = contagem_materias.get(materia_nome, 0) + 1
            else:
                questoes_nao_classificadas += 1
        
        # Exibir relatório
        logger.info("\n" + "="*60)
        logger.info("RELATÓRIO DE CLASSIFICAÇÃO DAS QUESTÕES")
        logger.info("="*60)
        logger.info(f"Total de questões processadas: {total_questoes}")
        logger.info(f"Questões não classificadas: {questoes_nao_classificadas}")
        logger.info(f"Questões classificadas: {total_questoes - questoes_nao_classificadas}")
        logger.info("\n" + "-"*60)
        logger.info("DISTRIBUIÇÃO POR ÁREA DO DIREITO:")
        logger.info("-"*60)
        
        # Ordenar por nome da matéria
        for materia in sorted(contagem_materias.keys()):
            count = contagem_materias[materia]
            percentual = (count / total_questoes) * 100 if total_questoes > 0 else 0
            logger.info(f"{materia:<35}: {count:>3} questões ({percentual:>5.1f}%)")
        
        # Salvar relatório em arquivo
        report_data = {
            "total_questoes": total_questoes,
            "questoes_nao_classificadas": questoes_nao_classificadas,
            "questoes_classificadas": total_questoes - questoes_nao_classificadas,
            "distribuicao_por_area": contagem_materias
        }
        
        report_file = questoes_dir / "relatorio_classificacao.json"
        if save_json(report_data, report_file):
            logger.info(f"\nRelatório salvo em: {report_file}")
        
        logger.info("="*60)
        return True
        
    except Exception as e:
        logger.error(f"Erro ao gerar relatório: {e}")
        return False

if __name__ == "__main__":
    import sys
    from utils.config import QUESTOES_DIR
    
    # Configurar logging
    logging.basicConfig(
        level=logging.INFO,
        format='%(asctime)s - %(name)s - %(levelname)s - %(message)s'
    )
    
    questoes_dir = Path(sys.argv[1]) if len(sys.argv) > 1 else QUESTOES_DIR
    
    if "--relatorio" in sys.argv:
        generate_classification_report(questoes_dir)
    else:
        classify_and_update_questions(questoes_dir)
        generate_classification_report(questoes_dir)
