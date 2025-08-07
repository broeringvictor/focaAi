import re
import argparse
from pathlib import Path
import logging

# Configurar logging para melhor diagnóstico
# O formato inclui data, nível do log e a mensagem.
logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)

# Tenta importar as bibliotecas de PDF e informa o usuário se faltarem
try:
    import PyPDF2
except ImportError:
    logger.error("PyPDF2 não encontrado. Por favor, instale com: pip install PyPDF2")
    exit(1)

try:
    import fitz  # PyMuPDF
    PYMUPDF_AVAILABLE = True
except ImportError:
    PYMUPDF_AVAILABLE = False
    logger.warning("PyMuPDF (fitz) não encontrado. Usando PyPDF2 como alternativa. Para melhor qualidade de extração, instale com: pip install PyMuPDF")

def extract_text_with_pymupdf(pdf_path):
    """Extrai texto usando PyMuPDF (fitz), que geralmente oferece melhor qualidade."""
    try:
        doc = fitz.open(pdf_path)
        # Concatena o texto de todas as páginas
        full_text = "\n".join(page.get_text() for page in doc)
        doc.close()
        return full_text
    except Exception as e:
        logger.error(f"Ocorreu um erro ao extrair texto com PyMuPDF: {e}")
        return ""

def extract_text_with_pypdf2(pdf_path):
    """Extrai texto usando PyPDF2, como uma opção de fallback."""
    try:
        full_text = ""
        with open(pdf_path, 'rb') as file:
            pdf_reader = PyPDF2.PdfReader(file)
            for page in pdf_reader.pages:
                text = page.extract_text()
                if text:
                    full_text += text + "\n"
        return full_text
    except Exception as e:
        logger.error(f"Ocorreu um erro ao extrair texto com PyPDF2: {e}")
        return ""

def extract_pdf_text(pdf_path):
    """Seleciona a melhor biblioteca disponível para extrair o texto do PDF."""
    logger.info(f"Iniciando extração de texto do PDF: {pdf_path}")
    if PYMUPDF_AVAILABLE:
        logger.info("Utilizando PyMuPDF para extração.")
        return extract_text_with_pymupdf(pdf_path)
    else:
        logger.info("Utilizando PyPDF2 para extração.")
        return extract_text_with_pypdf2(pdf_path)

def trim_content_before_first_question(text):
    """
    Encontra o início da primeira questão e remove todo o texto anterior (cabeçalhos, instruções, etc.).
    """
    # Padrão regex para encontrar "QUESTÃO 01", "QUESTÃO 1", ou apenas "1" no início de uma linha.
    # É flexível para lidar com diferentes formatações de PDF.
    # (?im) -> i para case-insensitive, m para multiline.
    match = re.search(r'(?im)(?:^|\n)\s*(?:QUESTÃO\s+0?1|1\b)', text)
    
    if match:
        logger.info("Primeira questão encontrada. Removendo cabeçalho e instruções.")
        # Retorna o texto a partir do início da correspondência encontrada
        return text[match.start():]
    else:
        logger.warning("Não foi possível encontrar o início da 'Questão 1'. O texto pode não ser formatado como esperado. Retornando texto completo.")
        return text

def extract_questions_from_text(text):
    """
    Extrai as questões individuais do texto, juntando enunciados e alternativas
    que foram quebrados em múltiplas linhas.
    """
    questions = []
    
    # Este padrão regex foi aprimorado para ser mais robusto.
    # Ele captura o bloco inteiro de cada questão (número, enunciado e 4 alternativas).
    # Lookaheads `(?=...)` são usados para marcar os limites sem consumir o texto,
    # garantindo que a captura de uma alternativa não avance sobre a próxima.
    question_pattern = r'''
        (?:^|\n)\s* # Início da linha ou do texto
        (\d+)\b\s+       # Grupo 1: Número da questão (ex: "1", "25")
        (.*?)            # Grupo 2: Enunciado (captura tudo até a alternativa A)
        (?=\(A\))        # Delimitador: para antes de encontrar "(A)"
        \(A\)\s*(.*?)     # Grupo 3: Alternativa A
        (?=\(B\))        # Delimitador: para antes de encontrar "(B)"
        \(B\)\s*(.*?)     # Grupo 4: Alternativa B
        (?=\(C\))        # Delimitador: para antes de encontrar "(C)"
        \(C\)\s*(.*?)     # Grupo 5: Alternativa C
        (?=\(D\))        # Delimitador: para antes de encontrar "(D)"
        \(D\)\s*(.*?)      # Grupo 6: Alternativa D
        # A questão termina quando encontramos o padrão da próxima questão ou o fim do arquivo
        (?=\n\s*\d+\b|\Z) 
    '''
    
    # re.DOTALL faz com que '.' também corresponda a quebras de linha
    # re.VERBOSE permite escrever o regex de forma comentada e legível
    matches = re.finditer(question_pattern, text, re.DOTALL | re.VERBOSE)
    
    def clean_and_join_lines(text_block):
        """Função auxiliar para limpar e unir linhas de um bloco de texto."""
        if not text_block:
            return ""
        # 1. Substitui quebras de linha e espaços ao redor por um único espaço
        cleaned = re.sub(r'\s*\n\s*', ' ', text_block)
        # 2. Substitui múltiplos espaços por um único espaço e remove espaços no início/fim
        return re.sub(r'\s+', ' ', cleaned).strip()

    for match in matches:
        try:
            question_num = int(match.group(1))
            
            # Limpa o enunciado, unindo linhas quebradas
            statement = clean_and_join_lines(match.group(2))
            
            # Remove frases de comando comuns do enunciado
            statement = re.sub(r'assinale\s+a\s+(afirmativa|alternativa|opção)\s+correta\.?', '', statement, flags=re.IGNORECASE).strip()

            # Limpa cada alternativa, unindo linhas quebradas
            alternatives = [
                clean_and_join_lines(match.group(3)),
                clean_and_join_lines(match.group(4)),
                clean_and_join_lines(match.group(5)),
                clean_and_join_lines(match.group(6)),
            ]
            
            # Valida se a questão e todas as alternativas foram capturadas
            if statement and all(alternatives):
                questions.append((question_num, statement, alternatives))
                logger.debug(f"Questão {question_num} extraída e formatada com sucesso.")
            else:
                logger.warning(f"Questão {question_num} encontrada, mas com conteúdo incompleto. Ignorando.")
                
        except (ValueError, AttributeError) as e:
            logger.warning(f"Erro ao processar uma correspondência de questão: {e}")
            continue
            
    return questions

def format_extracted_questions(questions):
    """Formata a lista de questões extraídas em um texto estruturado e legível."""
    formatted_output = []
    
    for question_num, statement, alternatives in questions:
        formatted_question = f"### Questão {question_num}\n"
        formatted_question += f"{statement}\n"
        
        alt_letters = ['A', 'B', 'C', 'D']
        for i, alt in enumerate(alternatives):
            formatted_question += f"({alt_letters[i]}) {alt}\n"
        
        formatted_output.append(formatted_question)
    
    return '\n\n'.join(formatted_output)

def process_pdf_to_structured_text(pdf_path, output_path):
    """Orquestra o processo completo: extração, limpeza, parsing e salvamento."""
    logger.info("Iniciando processo de conversão do PDF para texto estruturado.")
    
    raw_text = extract_pdf_text(pdf_path)
    if not raw_text:
        logger.error("A extração de texto inicial falhou. O PDF pode estar vazio ou corrompido.")
        return False
    logger.info(f"Texto bruto extraído com {len(raw_text)} caracteres.")
    
    # Etapa 1: Remover todo o conteúdo antes da primeira questão
    trimmed_text = trim_content_before_first_question(raw_text)
    
    # Etapa 2: Limpeza final (ex: remover rodapés recorrentes)
    # Este passo é opcional e pode ser ajustado conforme a necessidade
    final_text = re.sub(r'Tipo Branca – Página \d+', '', trimmed_text)
    
    # Salva o texto pré-processado para fins de depuração, se necessário
    if logging.getLogger().level == logging.DEBUG:
        debug_path = output_path.parent / f"{output_path.stem}_cleaned_debug.txt"
        debug_path.write_text(final_text, encoding='utf-8')
        logger.debug(f"Texto pré-processado salvo para depuração em: {debug_path}")

    # Etapa 3: Extrair as questões do texto já limpo
    questions = extract_questions_from_text(final_text)
    
    if not questions:
        logger.error("Nenhuma questão foi extraída. Verifique o padrão regex e o texto limpo.")
        return False
    logger.info(f"Extração bem-sucedida de {len(questions)} questões.")
    
    formatted_text = format_extracted_questions(questions)
    
    try:
        with open(output_path, 'w', encoding='utf-8') as f:
            f.write(formatted_text)
        logger.info(f"Arquivo de saída gerado com sucesso em: {output_path}")
        return True
    except IOError as e:
        logger.error(f"Não foi possível salvar o arquivo de saída: {e}")
        return False

def main():
    """Função principal para execução via linha de comando."""
    parser = argparse.ArgumentParser(
        description='Extrator de questões de provas da OAB em formato PDF.',
        formatter_class=argparse.RawTextHelpFormatter
    )
    
    parser.add_argument('pdf_file', type=Path, help='Caminho para o arquivo PDF da prova.')
    parser.add_argument(
        '-o', '--output', type=Path,
        help='Caminho para o arquivo de saída (padrão: <nome_do_pdf>_questoes.txt)'
    )
    parser.add_argument(
        '--debug', action='store_true',
        help='Ativa o modo de depuração com logs mais detalhados.'
    )
    
    args = parser.parse_args()
    
    if args.debug:
        logging.getLogger().setLevel(logging.DEBUG)
    
    pdf_path = args.pdf_file
    if not pdf_path.is_file():
        logger.error(f"Erro: O arquivo PDF '{pdf_path}' não foi encontrado ou não é um arquivo válido.")
        return

    output_path = args.output or pdf_path.with_name(f"{pdf_path.stem}_questoes.txt")
    
    print("-" * 50)
    print(f"Processando arquivo: {pdf_path.name}")
    print(f"Salvando saída em: {output_path}")
    print("-" * 50)
    
    try:
        success = process_pdf_to_structured_text(pdf_path, output_path)
        
        print("-" * 50)
        if success:
            print(f"✓ Processamento concluído com sucesso!")
        else:
            print(f"✗ Falha no processamento. Verifique os logs para mais detalhes.")
        print("-" * 50)

    except Exception as e:
        logger.critical(f"Um erro inesperado encerrou o script: {e}", exc_info=args.debug)
        print(f"\n✗ Erro crítico durante o processamento: {e}")

if __name__ == "__main__":
    main()
