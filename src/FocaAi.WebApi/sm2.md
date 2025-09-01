# Arquitetura de um Sistema de Repetição Espaçada para Aprendizagem Conceitual Holística: Adaptando o Algoritmo SM-2 para Flashcards Compostos

## Seção 1: Princípios Fundamentais: Desconstruindo o SM-2 e o Princípio da Informação Mínima

A concepção de um sistema de aprendizagem eficaz requer uma base sólida nos princípios da ciência cognitiva e da teoria
algorítmica. O desafio em questão — criar um sistema de repetição espaçada (SRS) centrado em "notas de estudo"
holísticas em vez de "flashcards" atômicos — representa um desvio deliberado das práticas convencionais. Para abordar
esta inovação de forma robusta, é imperativo primeiro dissecar os fundamentos sobre os quais os sistemas SRS modernos
são construídos: a ciência da memória, o algoritmo SM-2 e o influente Princípio da Informação Mínima.

### 1.1 A Gênese da Repetição Espaçada

A base de todos os sistemas modernos de repetição espaçada remonta ao trabalho pioneiro do psicólogo Hermann Ebbinghaus.
A "curva do esquecimento" descreve a deterioração exponencial da memória ao Guido do tempo. Em vez de revisões em
massa ("cramming"), a repetição espaçada propõe revisões em intervalos crescentes, intervindo no momento ideal — quando
a memória está prestes a falhar — para estender o intervalo até a próxima revisão e otimizar o esforço de aprendizagem.

### 1.2 O Algoritmo SM-2: Uma Análise Aprofundada

O SM-2 (Piotr Woźniak / SuperMemo, 1987) personaliza o cronograma de revisão para cada item através de três variáveis
principais:

- n (Número de Repetições): inteiro, número de vezes que um item foi recordado com sucesso consecutivamente (qualidade ≥
  3).
- EF (Fator de Facilidade): float, normalmente mínimo 1.3; itens fáceis têm EF maior. Valor padrão inicial: 2.5.
- I (Intervalo): número de dias entre sessões de revisão.

O utilizador fornece uma autoavaliação de qualidade $q \in \{0,1,2,3,4,5\}$:

- 5: Resposta perfeita.
- 4: Resposta correta após alguma hesitação.
- 3: Resposta correta com dificuldade significativa.
- 2: Resposta incorreta; a resposta correta parecia fácil de recordar.
- 1: Resposta incorreta; a resposta correta foi recordada após ser vista.
- 0: Apagão completo.

Processo para uma resposta correta ($q \ge 3$):

- Atualização do Fator de Facilidade (EF):
    - Fórmula heurística:
      $EF' := EF + (0.1 - (5 - q) \times (0.08 + (5 - q) \times 0.02))$
    - Garantir $EF' \ge 1.3$.
- Incremento de $n$ em 1.
- Cálculo do novo intervalo $I$:
    - Se $n = 1$, $I(1) := 1$ dia.
    - Se $n = 2$, $I(2) := 6$ dias.
    - Se $n > 2$, $I(n) := I(n-1) \times EF'$.

Processo para uma resposta incorreta ($q < 3$):

- Reinício de $n$ para 0.
- Reinício do intervalo para $I(1) = 1$ dia.
- EF tipicamente não muda no SM-2 original (evita "ease hell").

### 1.3 O Princípio da Informação Mínima

O SM-2 parte do princípio: "Divida o conhecimento nos menores itens possíveis" — Princípio da Informação Mínima. Cartões
atômicos fornecem feedback preciso; cartões compostos tornam a avaliação ambígua. O desafio do sistema proposto é
preservar aprendizagem holística enquanto gera um único sinal $q$ que o SM-2 exige. A solução: um "motor de agregação"
que converta múltiplas notas de questões em um único $q$.

---

## Seção 2: Uma Arquitetura de Dados para Aprendizagem Interconectada

Para suportar notas como entidades centrais e questões como componentes reutilizáveis, proponho uma arquitetura de dados
que separa conteúdo e progresso do usuário e gerencia relações muitos-para-muitos.

### 2.1 Entidades Centrais: Desacoplando Conteúdo de Progresso

Entidades principais:

- Users:
    - user_id (PK), username, email, password_hash, created_at
- Notes:
    - note_id (PK), user_id (FK), title, content (Markdown/HTML), created_at, updated_at
- Questions:
    - question_id (PK), question_text, answer_text, metadata (JSON), created_at

### 2.2 Gerindo a Relação Muitos-para-Muitos: A Tabela de Junção

- NoteQuestion_Link:
    - link_id (PK), note_id (FK), question_id (FK)

### 2.3 Rastreando o Progresso do Utilizador: O Coração do SRS

- UserNote_Progress (substitui UserQuestionProgress):
    - progress_id (PK), user_id (FK), note_id (FK), easiness_factor (float, default 2.5), repetitions (int, default 0),
      interval (int, default 0), next_review_date (datetime), lapses (int, default 0)
- UserQuestion_Attempt_Log:
    - attempt_id (PK), user_id (FK), note_id (FK), question_id (FK), timestamp, user_grade (0–5), is_correct (bool,
      user_grade >= 3)

### 2.4 Diagrama de Entidade-Relacionamento (ERD) Proposto

(Tabela resumida em texto; no repositório, um diagrama visual é recomendado.)

- Users 1---* Notes
- Notes *---* Questions (via NoteQuestion_Link)
- Users 1---* UserNote_Progress
- UserNote_Progress many-to-one Notes
- UserQuestion_Attempt_Log relaciona Users, Notes e Questions

---

## Seção 3: O Motor de Agregação: Derivando uma Pontuação de Qualidade Única

É necessário um mecanismo aggregate(grade_1, ..., grade_N) -> $q$. Quatro estratégias propostas:

### 3.1 A Necessidade da Agregação

Sem agregação, não há $q$ para alimentar o SM-2; sem $q$, nenhuma atualização de UserNote_Progress.

### 3.2 Estratégia 1: Agregação Pessimista ("Elo Mais Fraco")

- Lógica: $q = \min(\text{grades})$.
- Vantagens: Simple; garante ausência de lacunas.
- Desvantagens: Punitiva; pode causar frustração.

### 3.3 Estratégia 2: Desempenho Médio (Média)

- Lógica: $q = \text{round}(\text{mean}(\text{grades}))$.
- Vantagens: Tolerante a erros pontuais.
- Desvantagens: Pode mascarar falhas críticas.

### 3.4 Estratégia 3: Avaliação Baseada em Limiares (Grading por Percentagem)

- Lógica: calcular % de questões corretas (correct = grade >= 3) e mapear para escala 0–5.
- Exemplo de mapeamento:
    - <50% corretas → $q=1$
    - 50–79% → $q=2$
    - 80–99% → $q=3$
    - 100% → $q=4$
    - 100% e média > 4.5 → $q=5$
- Vantagens: Personalizável; equilíbrio entre rigor e flexibilidade.

### 3.5 Estratégia 4 (Avançada): Agregação Ponderada

- Lógica: pesos por questão (importance/difficulty):
  $q = \text{round}\left(\dfrac{\sum_{i=1}^N (grade_i \times weight_i)}{\sum_{i=1}^N weight_i}\right)$.
- Vantagens: Precisa; reflete importância relativa.
- Desvantagens: Requer definição de pesos.

### 3.6 Recomendação e Implementação

Para início, Estratégia 3 (Limiares) equilibra simplicidade e controle. Arquitetura deve permitir troca de estratégia (
configurável por usuário/admin).

---

## Seção 4: O Dilema da Questão Partilhada: Aprendizagem Hierárquica e Dificuldade Intrínseca

Quando uma questão é compartilhada entre notas, o desempenho deveria impactar todas as notas relacionadas. Proponho
adicionar `intrinsic_difficulty` na tabela Questions.

### 4.1 O Problema dos Silos de Informação

Desempenho em questão compartilhada pode gerar conhecimento fragmentado se não for propagado.

### 4.2 Introduzindo a Dificuldade Intrínseca da Questão

- Questions (modificada):
    - intrinsic_difficulty (float, default 1.0)
- Atualização sugerida após cada tentativa:
    - Se correta (grade >= 3): new_difficulty = old_difficulty * 0.98
    - Se incorreta (grade < 3): new_difficulty = old_difficulty * 1.10
- Valores multiplicadores ilustrativos; ajustar por testes.

### 4.3 Conectando a Dificuldade à Agregação

Use `intrinsic_difficulty` como peso em média ponderada (Estratégia 4). Exemplo numérico mostra maior impacto de
questões historicamente difíceis.

---

## Seção 5: O Algoritmo SM-2C: Uma Estrutura Modificada para Flashcards Compostos

SM-2C sintetiza arquitetura de dados, motor de agregação e difficulty-tracking numa pipeline única.

### 5.1 Fluxo de Trabalho do SM-2C

Fases:

1. Recuperação de dados (UserNote_Progress, questões ligadas).
2. Interação: apresentar nota e questões; usuário dá grade 0–5 por questão.
3. Registro e agregação: guardar tentativas e calcular $q$ agregado.
4. Aplicar SM-2 com $q$ agregado para atualizar EF, repetitions e interval.
5. Atualizar UserNote_Progress na BD.
6. Atualizar intrinsic_difficulty das questões respondidas.

### 5.2 Implementação em Pseudocódigo

```text
// Funções auxiliares assumidas:
// get_user_note_progress(user_id, note_id)
// get_questions_for_note(note_id)
// get_question_difficulty(question_id)
// update_user_note_progress(...)
// log_question_attempt(...)
// update_question_difficulty(...)

function start_review_session(user_id, note_id):
    note_progress = get_user_note_progress(user_id, note_id)
    linked_questions = get_questions_for_note(note_id)

    display_note_content(note_id)

    user_grades = []
    for question in linked_questions:
        prompt_user_for_answer(question)
        display_correct_answer(question)
        grade = prompt_user_for_grade(question) // 0..5
        log_question_attempt(user_id, note_id, question.id, grade)
        user_grades.append({grade: grade, question_id: question.id})

    // Agregação ponderada
    weighted_sum = 0
    weight_total = 0
    if not user_grades:
        aggregated_q = 4
    else:
        for result in user_grades:
            question_difficulty = get_question_difficulty(result.question_id)
            weighted_sum += result.grade * question_difficulty
            weight_total += question_difficulty

        if weight_total == 0:
            aggregated_q = 4
        else:
            aggregated_q = round(weighted_sum / weight_total)

    // Aplicar lógica SM-2 à nota
    old_ef = note_progress.easiness_factor
    old_interval = note_progress.interval
    old_repetitions = note_progress.repetitions

    if aggregated_q >= 3:
        new_ef = old_ef + (0.1 - (5 - aggregated_q) * (0.08 + (5 - aggregated_q) * 0.02))
        if new_ef < 1.3:
            new_ef = 1.3
        new_repetitions = old_repetitions + 1
        if new_repetitions == 1:
            new_interval = 1
        elif new_repetitions == 2:
            new_interval = 6
        else:
            new_interval = round(old_interval * new_ef)
    else:
        new_ef = old_ef
        new_repetitions = 0
        new_interval = 1

    next_review_date = today() + days(new_interval)

    update_user_note_progress(user_id, note_id, new_ef, new_repetitions, new_interval, next_review_date)

    for result in user_grades:
        update_question_difficulty(result.question_id, result.grade)

    return "Review session completed."
```

### 5.3 Ajuste de Parâmetros e Configuração

- Tornar configuráveis: estratégia de agregação, multiplicadores de difficulty, parâmetros iniciais do SM-2 (EF inicial,
  steps).
- Permitir seleção por usuário/admin para personalização.

---

## Seção 6: Dinâmicas Avançadas do Sistema: Gestão de "Leeches" e Direções Futuras

### 6.1 Redefinindo o "Leech" num Sistema Composto

Dois níveis de leech:

- Note-Leech: UserNote_Progress.lapses incrementa quando $q < 3$; ao atingir limiar (ex.: 8) marca como leech.
- Question-Leech: questão marcada como leech se sua taxa de falha para um usuário for alta (consultando
  UserQuestion_Attempt_Log).

### 6.2 Estratégias de Gestão de "Leeches"

Ações possíveis:

- Note-Leeches: notificar usuário, recomendar reestudo, suspender/resetar progresso, ou marcar para atenção.
- Question-Leeches: destacar durante sessões, gerar flashcards atômicos para prática focalizada, sugerir reformulação.

### 6.3 Direções Futuras: Evolução para FSRS

FSRS (Free Spaced Repetition Scheduler) usa componentes:

- Dificuldade (D), Estabilidade (S), Recuperabilidade (R).
  A `intrinsic_difficulty` é análoga a D. Uma migração futura pode mapear:
- D → per-question difficulty
- S → estabilidade por nota (UserNote_Progress)
  Isso permitiria um agendamento mais fundamentado teoricamente.

### 6.4 Observações Finais

SM-2C é uma adaptação prática que mantém a solidez do SM-2 enquanto lida com cartas compostas através de:

- arquitetura desacoplada,
- motor de agregação flexível,
- tracking de difficulty por questão.

O design facilita evolução para algoritmos mais avançados (ex.: FSRS) e transforma o SRS em uma plataforma adaptativa e
orientada a dados.
