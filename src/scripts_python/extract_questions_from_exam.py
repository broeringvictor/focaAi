import re
import argparse
from pathlib import Path
import logging

# Configurar logging
logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)

try:
    import PyPDF2
except ImportError:
    logger.error("PyPDF2 não encontrado. Instale com: pip install PyPDF2")
    exit(1)

try:
    import fitz  # PyMuPDF
    PYMUPDF_AVAILABLE = True
except ImportError:
    PYMUPDF_AVAILABLE = False
    logger.warning("PyMuPDF não encontrado. Usando apenas PyPDF2. Para melhor extração, instale com: pip install PyMuPDF")

def extract_text_with_pymupdf(pdf_path):
    """Extrai texto usando PyMuPDF (melhor qualidade)."""
    try:
        doc = fitz.open(pdf_path)
        full_text = ""
        for page_num in range(len(doc)):
            page = doc.load_page(page_num)
            text = page.get_text("text") # Extrai como texto puro
            full_text += text + "\n"
        doc.close()
        return full_text
    except Exception as e:
        logger.error(f"Erro no PyMuPDF: {e}")
        return ""

def extract_text_with_pypdf2(pdf_path):
    """Extrai texto usando PyPDF2 (fallback)."""
    try:
        full_text = ""
        with open(pdf_path, 'rb') as file:
            pdf_reader = PyPDF2.PdfReader(file)
            for page in pdf_reader.pages:
                full_text += page.extract_text() + "\n"
        return full_text
    except Exception as e:
        logger.error(f"Erro no PyPDF2: {e}")
        return ""

def extract_pdf_text(pdf_path):
    """Extrai texto do PDF usando a melhor biblioteca disponível."""
    logger.info(f"Extraindo texto do PDF: {pdf_path}")
    if PYMUPDF_AVAILABLE:
        logger.info("Usando PyMuPDF para extração")
        return extract_text_with_pymupdf(pdf_path)
    else:
        logger.info("Usando PyPDF2 para extração")
        return extract_text_with_pypdf2(pdf_path)

def clean_and_normalize_text(text):
    """Limpa e normaliza o texto extraído do PDF."""
    # Remove cabeçalhos e rodapés primeiro, em todo o texto
    patterns_to_remove = [
        r'.*43º EXAME D[EO] ORDEM UNIFICADO.*\n',
        r'.*CONSELHO FEDERAL.*\n',
        r'.*Tipo Branca – Página \d+.*\n',
        r'.*FGV CONHECIMENTO.*\n',
        r'.*GAB.*\n'
    ]
    for pattern in patterns_to_remove:
        text = re.sub(pattern, '', text, flags=re.IGNORECASE)

    # Remove múltiplos espaços e normaliza quebras de linha
    text = re.sub(r' +', ' ', text)
    text = re.sub(r'\n+', '\n', text)
    return text.strip()

def extract_questions_from_text(text):
    """Extrai questões do texto limpo."""
    questions = []
    # Padrão para encontrar uma questão inteira, do seu número até imediatamente antes do próximo
    question_pattern = r'''
        ^(\d+)\s+                    # Grupo 1: Número da questão no início da linha
        (.*?)                        # Grupo 2: Enunciado (não guloso)
        \(A\)\s*(.*?)                # Grupo 3: Alternativa A
        \(B\)\s*(.*?)                # Grupo 4: Alternativa B
        \(C\)\s*(.*?)                # Grupo 5: Alternativa C
        \(D\)\s*(.*?)                # Grupo 6: Alternativa D
    '''
    matches = re.finditer(question_pattern, text, re.MULTILINE | re.DOTALL)

    for match in matches:
        try:
            question_num = int(match.group(1))
            statement = re.sub(r'\s+', ' ', match.group(2)).strip()
            alt_a = re.sub(r'\s+', ' ', match.group(3)).strip()
            alt_b = re.sub(r'\s+', ' ', match.group(4)).strip()
            alt_c = re.sub(r'\s+', ' ', match.group(5)).strip()
            alt_d = re.sub(r'\s+', ' ', match.group(6)).strip()

            questions.append((question_num, statement, [alt_a, alt_b, alt_c, alt_d]))
            logger.debug(f"Questão {question_num} extraída com sucesso.")
        except (ValueError, AttributeError) as e:
            logger.warning(f"Erro ao processar match de questão: {e}")
            continue
            
    return questions

def format_extracted_questions(questions):
    """Formata as questões no formato desejado."""
    formatted_output = []
    for q_num, statement, alternatives in questions:
        # Remove a frase "assinale a afirmativa correta" do enunciado
        statement = re.sub(r'assinale a afirmativa correta\.?', '', statement, flags=re.IGNORECASE).strip()
        
        formatted_question = f"{q_num}\n{statement}\n"
        alt_letters = ['A', 'B', 'C', 'D']
        for i, alt in enumerate(alternatives):
            # Limpa resquícios da próxima alternativa, caso capturados
            alt_cleaned = re.sub(r'\s*\([BCD]\)$', '', alt.strip()).strip()
            formatted_question += f"({alt_letters[i]}) {alt_cleaned}\n"
        formatted_output.append(formatted_question)
    return '\n'.join(formatted_output)

def process_pdf_to_structured_text(pdf_path, output_path):
    """Processo principal: PDF -> texto estruturado."""
    logger.info("Iniciando processamento do PDF")
    
    raw_text = extract_pdf_text(pdf_path)
    if not raw_text:
        logger.error("Falha ao extrair texto do PDF.")
        return False
    logger.info(f"Texto extraído: {len(raw_text)} caracteres")

    # --- ETAPA DE CORREÇÃO DEFINITIVA ---
    # Encontra o início exato da primeira questão e descarta todo o lixo textual anterior.
    # O padrão busca por "1" no início de uma linha, seguido de um espaço e uma palavra.
    match_start = re.search(r'^\s*1\s+[A-Z]', raw_text, re.MULTILINE | re.IGNORECASE)
    if match_start:
        logger.info("Início da Questão 1 encontrado. Removendo texto de instrução anterior.")
        raw_text = raw_text[match_start.start():]
    else:
        logger.warning("Não foi possível localizar o início exato da Questão 1. A extração pode conter erros.")

    cleaned_text = clean_and_normalize_text(raw_text)
    logger.info("Texto limpo e normalizado.")
    
    questions = extract_questions_from_text(cleaned_text)
    logger.info(f"Extraídas {len(questions)} questões.")
    
    if not questions:
        logger.error("Nenhuma questão válida foi encontrada.")
        return False
    
    formatted_text = format_extracted_questions(questions)
    
    try:
        with open(output_path, 'w', encoding='utf-8') as f:
            f.write(formatted_text)
        logger.info(f"Arquivo salvo com sucesso: {output_path}")
        return True
    except Exception as e:
        logger.error(f"Erro ao salvar arquivo: {e}")
        return False

def generate_processing_report(pdf_path, output_path, success, num_questions):
    """Gera relatório do processamento."""
    print("\n" + "="*60)
    print("RELATÓRIO DE EXTRAÇÃO DE QUESTÕES DO PDF")
    print("="*60)
    print(f"Arquivo PDF: {pdf_path}")
    print(f"Arquivo de saída: {output_path}")
    print(f"Status: {'✓ Sucesso' if success else '✗ Falha'}")
    if success:
        print(f"Questões extraídas: {num_questions}")
    print("="*60)

def main():
    """Função principal com argumentos de linha de comando."""
    parser = argparse.ArgumentParser(description='Extrator de questões de PDF da OAB em texto estruturado.')
    parser.add_argument('pdf_file', help='Arquivo PDF da prova')
    parser.add_argument('-o', '--output', help='Arquivo de saída (padrão: <nome_pdf>_extracted.txt)')
    parser.add_argument('--debug', action='store_true', help='Ativar logs de debug detalhados')
    
    args = parser.parse_args()
    
    if args.debug:
        logging.getLogger().setLevel(logging.DEBUG)
    
    pdf_path = Path(args.pdf_file)
    if not pdf_path.exists():
        print(f"Erro: Arquivo PDF '{pdf_path}' não encontrado.")
        return
    
    output_path = Path(args.output) if args.output else pdf_path.parent / f"{pdf_path.stem}_extracted.txt"
    
    print(f"Processando: {pdf_path} -> {output_path}")
    
    num_questions = 0
    success = False
    try:
        # A lógica de extração agora retorna o número de questões
        raw_text = extract_pdf_text(pdf_path)
        if raw_text:
            match_start = re.search(r'^\s*1\s+[A-Z]', raw_text, re.MULTILINE | re.IGNORECASE)
            if match_start:
                raw_text = raw_text[match_start.start():]
            
            cleaned_text = clean_and_normalize_text(raw_text)
            questions = extract_questions_from_text(cleaned_text)
            num_questions = len(questions)
            
            if questions:
                formatted_text = format_extracted_questions(questions)
                with open(output_path, 'w', encoding='utf-8') as f:
                    f.write(formatted_text)
                success = True

    except Exception as e:
        logger.error(f"Erro inesperado durante o processamento: {e}", exc_info=args.debug)
    
    generate_processing_report(pdf_path, output_path, success, num_questions)

    if success:
        print("\n✓ Processamento concluído com sucesso!")
    else:
        print("\n✗ Falha no processamento. Verifique os logs para mais detalhes.")

if __name__ == "__main__":
    main()