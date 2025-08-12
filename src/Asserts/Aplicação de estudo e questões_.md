

# **Arquitetura de Sistemas de Recuperação Semântica para Aplicações Jurídicas: Um Guia Técnico Abrangente**

## **Introdução**

Este relatório apresenta um guia técnico aprofundado para desenvolvedores e arquitetos de software que estão construindo aplicações de Inteligência Artificial (IA) no domínio jurídico. O propósito é abordar as principais decisões estratégicas e de implementação para a criação de um sistema robusto que relaciona materiais de estudo a um banco de dados de questões de exames, como o da Ordem dos Advogados do Brasil (OAB).

O desafio central reside em transcender a tradicional busca por palavras-chave, que se mostra inadequada para a complexidade e a nuance da linguagem jurídica. O objetivo é implementar uma busca semântica, capaz de compreender o *contexto* e a *intenção* do material de estudo para localizar questões verdadeiramente relevantes.1 A solução moderna e mais eficaz para este problema é a arquitetura de Geração Aumentada por Recuperação (RAG \- Retrieval-Augmented Generation). Esta abordagem combina a recuperação de informações de uma base de conhecimento — neste caso, as questões da OAB — com as capacidades avançadas de modelos de linguagem.2

O documento está organizado em cinco seções principais. Inicia-se com a análise de estratégias de alto nível, aprofunda-se nas tecnologias-chave, aborda otimizações de custo e desempenho, e conclui com um roteiro de implementação prático, projetado para guiar o desenvolvimento desde o protótipo até a escala de produção.

## **Estratégias Fundamentais para a Recuperação de Informação Jurídica**

Nesta seção, são analisadas as abordagens de busca e estabelecida a base para a arquitetura recomendada, respondendo às questões estratégicas fundamentais do projeto.

### **O Paradigma RAG como Estrutura Central**

A aplicação descrita é um caso de uso clássico para a arquitetura RAG.2 Embora o sistema não "gere" novas respostas textuais, ele "recupera" documentos existentes (as questões) para "aumentar" a experiência de estudo do usuário. Adotar o framework RAG fornece uma terminologia e uma estrutura comprovada para o projeto, organizando o problema em componentes claros e gerenciáveis. O fluxo RAG se divide em duas fases principais:

1. **Indexação (Offline):** Esta fase é realizada previamente. As questões da OAB são processadas, transformadas em *embeddings* vetoriais — representações numéricas que capturam o significado semântico do texto 6 — e armazenadas em um banco de dados vetorial especializado.9  
2. **Recuperação (Online):** Esta é a fase interativa com o usuário. O material de estudo fornecido pelo usuário (a "consulta" ou "query") é utilizado para buscar os trechos (*chunks*) de questões mais relevantes no banco de dados vetorial. Os resultados recuperados são então apresentados ao usuário.

### **Análise Comparativa das Abordagens de Consulta**

A seguir, são avaliadas as três opções de implementação de busca levantadas, analisando seus prós e contras no contexto específico de uma aplicação jurídica.

#### **Opção 1: Seleção Manual de Tema/Área pelo Usuário**

Nesta abordagem, a interface do usuário oferece menus ou caixas de seleção para que o estudante especifique manualmente a área do Direito (ex: "Direito Civil") e o tema (ex: "Obrigações"). A busca é então filtrada para questões que possuam esses metadados.

* **Prós:** É uma abordagem simples de implementar, com baixo custo computacional e alta velocidade de resposta.  
* **Contras:** Proporciona uma experiência de usuário limitada e potencialmente imprecisa. Um material de estudo pode ser interdisciplinar, e forçar o usuário a categorizar seu próprio estudo representa um trabalho adicional que pode levar a omissões. Esta abordagem não aproveita o poder da busca semântica.  
* **Conclusão:** Inadequada como solução principal, mas extremamente útil como um *recurso auxiliar de filtragem* em uma arquitetura mais sofisticada.

#### **Opção 2: Vetorização do Estudo e Busca por Aproximação (Busca Vetorial Pura)**

Aqui, o texto do material de estudo do usuário é transformado em um vetor de embedding, utilizando o mesmo modelo de IA que foi usado para vetorizar as questões da OAB. Este vetor de consulta é então utilizado para encontrar os vetores de questões mais próximos no banco de dados, medindo a similaridade através de métricas como a similaridade de cosseno.1

* **Prós:** Esta abordagem captura a semelhança semântica e contextual, permitindo encontrar questões sobre o mesmo conceito mesmo que utilizem terminologias diferentes.1 É o cerne de um sistema de busca inteligente.  
* **Contras:** Pode ser frágil em cenários que exigem alta precisão lexical. Por exemplo, uma busca sobre o "Art. 5º, XI da Constituição Federal" (a inviolabilidade do domicílio) pode retornar questões semanticamente similares sobre o direito à privacidade em geral, mas que não tratam do artigo específico. A busca vetorial pura é suscetível ao que se pode chamar de "ruído semântico".12  
* **Conclusão:** Uma tecnologia poderosa, mas que apresenta fragilidades quando utilizada de forma isolada no domínio jurídico, onde a precisão terminológica é frequentemente crucial.

#### **Opção 3: Classificação do Assunto por IA e Busca por Tema (Pré-filtragem por LLM)**

Neste cenário, o material de estudo é enviado para um Grande Modelo de Linguagem (LLM), como o GPT-4, com um prompt do tipo: "Analise este texto jurídico e classifique-o em uma das seguintes categorias: \[lista de temas\]. Retorne apenas o nome da categoria." A categoria retornada pelo LLM seria então usada para filtrar a busca.

* **Prós:** Pode alcançar alta precisão na classificação de tópicos, aproveitando a vasta capacidade de raciocínio e conhecimento dos LLMs modernos.14  
* **Contras:**  
  * **Custo:** Esta é a opção mais cara. Cada sessão de estudo exigiria uma chamada de API para um LLM potente, o que pode se tornar financeiramente inviável em escala.16 O custo da IA não está apenas no treinamento de modelos, mas na inferência em tempo real, e uma arquitetura deve ser projetada para minimizar chamadas a LLMs caros  
    *por consulta*.  
  * **Latência:** Adiciona um passo síncrono significativo ao processo de busca, aumentando o tempo de espera para o usuário obter os resultados.18  
  * **Complexidade:** Introduz um ponto adicional de falha e uma dependência de um serviço externo para uma função central da aplicação.  
* **Conclusão:** Embora tecnicamente interessante, a relação custo-benefício e a latência introduzida tornam esta abordagem impraticável para a função principal de busca em tempo real.

### **A Estratégia Recomendada: Busca Híbrida**

A busca híbrida emerge como a solução superior, pois combina a robustez da busca por palavras-chave e metadados com a inteligência da busca vetorial.3 Em vez de optar por uma ou outra, o sistema executa ambas as abordagens em paralelo e funde os resultados de forma inteligente para criar um ranking final unificado.12

A natureza dual do texto jurídico impõe a necessidade da busca híbrida. A linguagem jurídica é, ao mesmo tempo, altamente conceitual (princípios, teorias, doutrinas) e extremamente específica (artigos de lei, súmulas, termos técnicos). Uma arquitetura que não lida com essa dualidade está fadada a falhar em um desses eixos. A busca vetorial pura brilha na compreensão do conceito, enquanto a busca lexical (por palavras-chave) garante a precisão terminológica.

* **Exemplo Prático:** Um estudo sobre "responsabilidade civil do Estado por ato omissivo".  
  * A **busca vetorial** encontrará questões que discutem a "inércia da administração pública", "falha na prestação do serviço" ou o "dever de agir do poder público", mesmo que as palavras exatas da consulta não estejam presentes.  
  * A **busca lexical/metadados** garantirá que questões que mencionam especificamente o "Art. 37, § 6º da CF" ou o termo exato "ato omissivo" recebam uma alta pontuação.

A busca híbrida, portanto, não é apenas uma melhoria, mas uma *necessidade arquitetônica* ditada pela natureza do domínio. Ela mitiga as fraquezas de cada abordagem individual, oferecendo resultados consistentemente mais relevantes e confiáveis.20 Esta será a arquitetura de referência para as seções subsequentes deste relatório.

## **A Espinha Dorsal do Sistema: Metadados e Mecanismos de Busca Híbrida**

Esta seção aprofunda a implementação da busca híbrida, detalhando o papel dos metadados e as técnicas para combinar diferentes tipos de busca de forma eficaz.

### **A Importância Crítica dos Metadados**

Metadados são a chave para uma filtragem eficaz e para potencializar a busca híbrida.24 Cada questão no banco de dados não deve ser apenas um texto e um vetor; deve ser um objeto rico em informações estruturadas. O papel dos metadados transcende um simples filtro; eles se tornam uma dimensão adicional da busca. Em uma busca híbrida com fusão, os metadados (como artigos de lei extraídos) alimentam a busca lexical, que é então combinada com a busca vetorial. Portanto, o esforço de enriquecimento de metadados é um investimento direto na

*qualidade e precisão* dos resultados.

Para o caso das questões da OAB, uma estrutura de metadados robusta é fundamental. Esses dados podem ser extraídos através de uma combinação de processos manuais, scripts (utilizando expressões regulares para identificar padrões como artigos e súmulas) e o auxílio de um LLM em um processo de *pré-processamento offline* para enriquecer a base de dados.

**Estrutura de Dados Recomendada para uma Questão:**

JSON

{  
  "id\_questao": "OAB\_38\_CIVIL\_05",  
  "texto\_questao": "O enunciado completo da questão...",  
  "alternativas": \[...\],  
  "resposta\_correta": "B",  
  "embedding\_questao": \[0.012, \-0.345,..., 0.987\],  
  "metadados": {  
    "area\_direito": "Direito Civil",  
    "tema\_principal": "Contratos",  
    "sub\_temas":,  
    "artigos\_lei\_citados": \["CC\_441", "CC\_447"\],  
    "sumulas\_citadas":,  
    "ano\_prova": 2023,  
    "numero\_exame": 38,  
    "banca\_examinadora": "FGV"  
  }  
}

### **Técnicas de Busca Híbrida: Pré-filtragem vs. Pós-filtragem (Fusão)**

A escolha entre pré-filtragem e pós-filtragem define o equilíbrio entre desempenho e qualidade da busca.

#### **Técnica 1: Pré-filtragem (Metadata Filtering)**

Nesta técnica, o sistema primeiro reduz o espaço de busca utilizando os metadados e, *depois*, realiza a busca vetorial no subconjunto de dados resultante.1

* **Fluxo de Execução:**  
  1. O usuário seleciona um filtro, por exemplo, area\_direito como "Direito Tributário".  
  2. O sistema executa a busca por similaridade vetorial *apenas* nas questões que correspondem a esse filtro.  
* **Vantagens:** Extremamente rápido, pois a busca vetorial (a parte computacionalmente mais pesada) opera em um conjunto de dados muito menor. Reduz drasticamente a carga no banco de dados.  
* **Desvantagens:** Menos flexível. Se o material de estudo for sobre um tema interdisciplinar (ex: um crime tributário), a pré-filtragem por "Direito Penal" ou "Direito Tributário" pode omitir resultados relevantes da outra área.

#### **Técnica 2: Pós-filtragem e Fusão de Resultados (Result Fusion)**

Esta é a abordagem mais robusta. O sistema executa uma busca por palavra-chave/metadados e uma busca vetorial de forma independente e paralela. Em seguida, os dois conjuntos de resultados são fundidos em um único ranking final.12

* **Fluxo de Execução:**  
  1. O material de estudo do usuário é processado. Um vetor de embedding é gerado. Palavras-chave importantes (ex: "lançamento por homologação", "CTN art. 150") são extraídas.  
  2. **Busca A (Vetorial):** Encontra as N questões semanticamente mais similares ao vetor do estudo.  
  3. **Busca B (Lexical):** Encontra as M questões que contêm as palavras-chave extraídas.  
  4. **Fusão:** Os resultados de A e B são combinados usando um algoritmo de fusão, como o RRF.  
* **Vantagens:** Gera os resultados mais relevantes, pois combina o melhor dos dois mundos sem descartar candidatos prematuramente.  
* **Desvantagens:** Mais intensivo computacionalmente, pois requer múltiplas buscas em paralelo.

Uma arquitetura avançada pode combinar ambas as técnicas: permitir que o usuário aplique filtros opcionais (pré-filtragem) e, dentro desse subconjunto, executar a busca híbrida com fusão (pós-filtragem). Isso oferece o melhor dos dois mundos: controle do usuário, desempenho e relevância.

### **Aprofundamento em Fusão de Resultados: Reciprocal Rank Fusion (RRF)**

Um desafio central na busca híbrida é como combinar as pontuações da busca vetorial (ex: similaridade de cosseno, com valores entre 0 e 1\) e da busca lexical (ex: BM25, com pontuações em escala aberta), que são fundamentalmente incomparáveis.23

A solução mais elegante e eficaz para este problema é o **Reciprocal Rank Fusion (RRF)**. Em vez de tentar normalizar as pontuações, o RRF foca exclusivamente no *ranking* (a posição) de cada resultado em sua respectiva lista.28

O funcionamento do RRF é o seguinte:

1. Para cada documento em cada lista de resultados, uma pontuação RRF é calculada.  
2. A fórmula é scoreRRF​=k+rank1​, onde rank é a posição do documento na lista (1, 2, 3...) e k é uma constante de suavização (geralmente 60).28  
3. Se um documento aparece em ambas as listas de resultados (vetorial e lexical), suas pontuações RRF são somadas.  
4. A lista final de resultados é ordenada pela pontuação RRF total, da maior para a menor.

Este método funciona porque recompensa documentos que aparecem bem classificados em *múltiplas* fontes de relevância, independentemente de suas pontuações originais. É uma abordagem robusta e comprovada para fusão em busca híbrida.27 A existência do RRF como um recurso nativo em bancos de dados modernos, como Weaviate e Elasticsearch, democratiza a implementação de sistemas de busca híbrida sofisticados, reduzindo a barreira de entrada para os desenvolvedores.29

## **Análise Comparativa do Ecossistema Tecnológico**

A escolha das ferramentas certas é uma decisão arquitetônica crítica que impacta custo, escalabilidade, facilidade de desenvolvimento e as funcionalidades disponíveis.34

### **Bancos de Dados Vetoriais: O Coração da Operação**

O ecossistema de bancos de dados vetoriais amadureceu, criando um espectro de soluções que atendem a diferentes estágios de um projeto. A escolha ideal depende de um trade-off entre simplicidade, poder e custo. É um caminho natural começar com uma solução mais simples para prototipagem e planejar uma migração para uma plataforma mais robusta à medida que a aplicação cresce e suas necessidades evoluem.

| Característica | Pinecone | Weaviate | ChromaDB | pgvector (PostgreSQL) |
| :---- | :---- | :---- | :---- | :---- |
| **Modelo** | Totalmente Gerenciado (SaaS) 34 | Open-source com opção SaaS 35 | Open-source, focado em embedding 35 | Extensão open-source para PostgreSQL 10 |
| **Escalabilidade** | Altíssima (bilhões de vetores), auto-scaling 34 | Alta, mas requer configuração para auto-scaling 35 | Menor, ideal para prototipagem e pequena/média escala 34 | Depende da infraestrutura do PostgreSQL; pode ser complexo escalar 40 |
| **Custo** | Mais alto, baseado em uso (pods/queries) 35 | Custo de infra (self-hosted) ou plano SaaS 34 | Custo de infra (quase zero para protótipos locais) 38 | Custo de infra do servidor PostgreSQL |
| **Facilidade de Uso** | Muito alta, API simples, "zero-maintenance" 35 | Curva de aprendizado maior (esquema, GraphQL) 36 | Extremamente simples, nativo em Python, ideal para começar 36 | Requer conhecimento de SQL e administração de banco de dados 10 |
| **Busca Híbrida** | Suportada, mas principalmente via metadados 36 | Ponto forte, com fusão BM25 \+ vetorial e RRF nativos 33 | Requer implementação manual da parte lexical/fusão 35 | Requer implementação manual, combinando busca full-text do Postgres com busca vetorial 40 |
| **Ideal para...** | Aplicações de produção que exigem alta performance e baixa latência com mínimo de DevOps.34 | Aplicações que necessitam de flexibilidade máxima, busca híbrida avançada e controle sobre a implantação.34 | Prototipagem rápida, MVPs, projetos acadêmicos e aplicações que rodam localmente ou em pequena escala.36 | Equipes que já utilizam PostgreSQL e desejam adicionar capacidades vetoriais sem introduzir um novo sistema de banco de dados. |

### **Modelos de Embedding: O Cérebro da Operação**

A qualidade da busca semântica é diretamente proporcional à qualidade dos embeddings. Um modelo genérico treinado em dados da internet não compreenderá as nuances do vocabulário jurídico português.42 A especialização do modelo de embedding é o maior multiplicador de força para a relevância da busca. Investir tempo para encontrar ou até mesmo realizar o fine-tuning de um modelo para o domínio jurídico trará os maiores retornos sobre a qualidade do produto. A escolha do modelo de embedding é mais impactante do que pequenas otimizações no algoritmo de busca.

O ecossistema open-source para Processamento de Linguagem Natural (PLN) em português está maduro o suficiente para construir uma solução de alta qualidade, com diversos modelos disponíveis no Hugging Face.44 Isso confere a liberdade de construir um sistema totalmente auto-hospedado e customizado, com maior controle sobre custos e dados.

| Modelo | Tipo | Especialização | Performance (Qualitativa) | Tamanho Contexto | Licença / Custo |
| :---- | :---- | :---- | :---- | :---- | :---- |
| **OpenAI text-embedding-3-large** | API Proprietária | Genérico, Multilíngue | Alta em tarefas gerais, mas pode perder nuances jurídicas 47 | 8192 tokens | Pago por uso |
| **vstackai-law-1** | API Proprietária | Jurídico, Multilíngue | Estado da arte no MTEB Legal, superando modelos genéricos 47 | 32000 tokens | Pago por uso |
| **intfloat/multilingual-e5-large-instruct** | Open-Source | Genérico, Multilíngue | Bom desempenho geral em benchmarks multilíngues, mas não especializado 49 | 512 tokens | Apache 2.0 |
| **stjiris/bert-large-portuguese-cased-legal-mlm-sts-v1.0** | Open-Source | **Jurídico, Português** | **Altamente recomendado.** Treinado especificamente em documentos jurídicos em português. Alta performance em STS.50 | 512 tokens | Requer verificação |
| **BERTimbau (Base/Large)** | Open-Source | Genérico, Português | Forte baseline para português, mas não especializado no domínio jurídico.46 | 512 tokens | MIT |

## **Otimização de Desempenho, Custos e Qualidade**

Esta seção aborda preocupações sobre performance e custo em escala, além de um fator crítico para a qualidade da busca: o *chunking*. A otimização em sistemas RAG é um equilíbrio constante entre três fatores: Relevância, Latência e Custo. Cada decisão técnica move o sistema dentro deste triângulo, e a tarefa do arquiteto é encontrar o ponto ótimo que satisfaça os requisitos do produto e as restrições orçamentárias.

### **Estratégias de Chunking para o Texto de Entrada**

O material de estudo do usuário pode variar de um parágrafo a um capítulo inteiro. Transformar um documento longo em um único vetor dilui seu significado, enquanto dividi-lo em pedaços muito pequenos perde o contexto.51

*Chunking* é o processo de dividir o texto de entrada em pedaços (chunks) significativos antes de criar os embeddings.9 Este processo pode ser visto como a "engenharia de prompt" do lado da recuperação: um chunk mal formado levará a um resultado de busca ruim, assim como um prompt mal formulado leva a uma resposta ruim de um LLM.

* **Tamanho Fixo:** O método mais simples. Corta o texto em N caracteres ou tokens. É rápido, mas pode quebrar sentenças e ideias no meio, prejudicando a relevância.9  
* **Recursivo:** Mais inteligente. Tenta dividir o texto usando uma hierarquia de separadores (ex: \\n\\n para parágrafos, depois \\n para linhas, depois . para sentenças). Oferece um bom equilíbrio entre simplicidade e preservação de contexto.9  
* **Semântico:** O mais avançado. Usa modelos de IA para dividir o texto em pontos onde o significado muda. Produz os chunks de maior qualidade, mas é mais lento e complexo de implementar.9

**Recomendação:** Iniciar com **Chunking Recursivo** com sobreposição (overlap). A sobreposição (ex: 10-20% do tamanho do chunk) garante que conceitos que caem na fronteira entre dois chunks sejam capturados em pelo menos um deles, melhorando a continuidade.53

### **Acelerando a Busca: Indexação com HNSW**

Realizar uma busca vetorial comparando um vetor de consulta com *todos* os outros vetores no banco de dados (busca exata ou k-NN) é um processo lento que não escala com o aumento do volume de dados.55 A solução é a

**Busca por Vizinhos Mais Próximos Aproximada (ANN)**. O algoritmo mais popular e eficaz para ANN é o **HNSW (Hierarchical Navigable Small World)**.56

O HNSW constrói um grafo com múltiplas camadas. A busca começa na camada superior (com poucos pontos, como um mapa rodoviário) para encontrar a região geral do vetor de consulta e depois desce para as camadas mais densas (como ruas locais) para refinar a busca, evitando a necessidade de verificar todos os pontos.58 Ele oferece um equilíbrio configurável entre velocidade e precisão, mas sua principal desvantagem é ser intensivo em memória RAM.57

### **Otimização de Custo: Compressão com Quantização Vetorial**

A necessidade de busca rápida leva ao uso do HNSW, que por sua vez cria um novo problema: alto consumo de memória RAM, que é caro. A solução para este problema é a **Quantização Vetorial**. Trata-se de uma técnica de compressão com perdas que reduz o tamanho dos vetores, mapeando os valores de ponto flutuante de 32 bits para tipos de dados menores, como inteiros de 8 bits (INT8).60

* **Scalar Quantization (SQ):** Comprime cada dimensão do vetor individualmente.  
* **Product Quantization (PQ):** Divide o vetor em sub-vetores e usa um "dicionário" (codebook) para representá-los, alcançando taxas de compressão mais altas.59

A quantização pode reduzir o uso de memória em 4x ou mais, levando a uma redução drástica nos custos de infraestrutura. A busca é realizada nos vetores quantizados (que é mais rápido) e, opcionalmente, os melhores resultados podem ser re-ranqueados usando os vetores originais para recuperar a precisão perdida na compressão.61 A estratégia de indexação (HNSW) e a de compressão (quantização) devem ser planejadas em conjunto para um sistema escalável e com custo otimizado.

## **Roteiro de Implementação e Recomendações Finais**

Esta seção final sintetiza a análise em um plano de ação concreto e fornece considerações sobre a experiência do usuário, um fator crucial para o sucesso da aplicação.

### **Roteiro de Implementação Fasiado**

#### **Fase 1: MVP (Produto Mínimo Viável)**

* **Objetivo:** Validar a funcionalidade principal com o mínimo de esforço.  
* **Stack Tecnológico:**  
  * **Banco de Dados:** ChromaDB, rodando localmente ou em um container simples.34  
  * **Modelo de Embedding:** stjiris/bert-large-portuguese-cased-legal-mlm-sts-v1.0.50  
  * **Busca:** Implementar apenas a busca vetorial pura.  
  * **Chunking:** Usar chunking recursivo simples com bibliotecas como langchain ou llama-index.  
* **Foco:** Construir o fluxo de ponta a ponta e coletar feedback dos primeiros usuários.

#### **Fase 2: Produção Inicial (Beta)**

* **Objetivo:** Lançar uma versão robusta e com maior relevância para um grupo maior de usuários.  
* **Stack Tecnológico:**  
  * **Banco de Dados:** Migrar para Weaviate (auto-hospedado ou cloud) ou pgvector em um PostgreSQL gerenciado para obter busca híbrida e melhor escalabilidade.34  
  * **Busca:** Implementar a busca híbrida completa com fusão RRF.33 Enriquecer os metadados das questões.  
  * **Otimização:** Avaliar e refinar a estratégia de chunking com base no feedback de uso.  
* **Foco:** Melhorar a relevância dos resultados e garantir a estabilidade da infraestrutura.

#### **Fase 3: Escala e Otimização**

* **Objetivo:** Otimizar para um grande número de usuários e dados, focando em custo e performance.  
* **Stack Tecnológico:**  
  * **Banco de Dados:** Se a escala for massiva e o foco for em DevOps mínimo, considerar a migração para Pinecone.34 Caso contrário, escalar a infraestrutura existente (Weaviate/PostgreSQL).  
  * **Otimização de Custo:** Implementar quantização vetorial (PQ ou SQ) para reduzir o consumo de memória e os custos operacionais.60  
  * **Modelo de Embedding:** Considerar o fine-tuning de um modelo próprio para obter performance ainda maior no domínio específico da aplicação.  
* **Foco:** Reduzir o custo por consulta, garantir baixa latência e alta disponibilidade.

### **Melhores Práticas de UI/UX para Apresentação dos Resultados**

Um backend poderoso é inútil se a interface for confusa. A apresentação dos resultados é crucial para a percepção de valor do usuário.62

* **Manter a Consulta Visível:** Não apague o texto de estudo do usuário após a busca. Permita que ele refine o texto e busque novamente com facilidade.63  
* **Mostrar o Número de Resultados:** Informar "Encontramos 25 questões relevantes" ajuda a gerenciar as expectativas do usuário e a percepção da abrangência da busca.63  
* **Destacar Termos Relevantes:** Na lista de questões retornadas, use negrito ou um destaque visual para mostrar por que aquela questão foi considerada relevante.  
* **Apresentar Snippets:** Em vez de mostrar a questão inteira, exiba um trecho relevante com a opção de expandir para ver o conteúdo completo.  
* **Oferecer Ordenação e Filtragem:** Permita que os usuários reordenem os resultados (ex: por ano, por relevância) e apliquem filtros adicionais baseados nos metadados (ex: "apenas questões da banca FGV").63  
* **Feedback Visual:** Utilize indicadores de carregamento (spinners) para mostrar que a busca está em progresso, especialmente porque a vetorização do texto de entrada pode levar alguns segundos.62

### **Conclusões e Recomendações Finais**

Para desenvolver uma aplicação de alto desempenho que relaciona estudos a questões jurídicas, as seguintes recomendações são essenciais:

1. **Adote a Busca Híbrida:** É a estratégia mais robusta e adequada para a complexidade do domínio jurídico, combinando a compreensão semântica com a precisão lexical.  
2. **Invista em Metadados:** A qualidade e a riqueza dos metadados impactam diretamente a qualidade, a performance e as funcionalidades de filtragem da busca.  
3. **Priorize um Modelo de Embedding Especializado:** A escolha de um modelo de embedding treinado ou ajustado para o português jurídico é o fator mais crítico para a relevância dos resultados.  
4. **Planeje a Evolução da sua Stack:** Comece com uma arquitetura simples e de baixo custo (ex: ChromaDB) e planeje a migração para uma solução mais escalável (ex: Weaviate, Pinecone) conforme a necessidade e o crescimento da aplicação.  
5. **Não Subestime o Chunking e a UI/UX:** A forma como o texto de entrada é processado e como os resultados são apresentados ao usuário é tão importante quanto o algoritmo de busca em si para o sucesso do produto final.

#### **Referências citadas**

1. O que é a busca vetorial? Uma busca melhor com ML \- Elastic, acessado em agosto 12, 2025, [https://www.elastic.co/pt/what-is/vector-search](https://www.elastic.co/pt/what-is/vector-search)  
2. Retrieval Augmented Generation: ¿Qué es el RAG? \- Damavis Blog, acessado em agosto 12, 2025, [https://blog.damavis.com/retrieval-augmented-generation-que-es-el-rag/](https://blog.damavis.com/retrieval-augmented-generation-que-es-el-rag/)  
3. Banco de dados vetorial \- Databricks, acessado em agosto 12, 2025, [https://www.databricks.com/br/glossary/vector-database](https://www.databricks.com/br/glossary/vector-database)  
4. RAG em LLMs: Entendendo o Retrieval-Augmented Generation \- IA Com Café, acessado em agosto 12, 2025, [https://iacomcafe.com.br/rag-em-llms-entendendo-o-retrieval-augmented-generation/](https://iacomcafe.com.br/rag-em-llms-entendendo-o-retrieval-augmented-generation/)  
5. Retrieval-Augmented Generation (RAG): Guia Completo para Contadores \- RDD10+, acessado em agosto 12, 2025, [https://www.robertodiasduarte.com.br/retrieval-augmented-generation-rag-guia-completo-para-contadores/](https://www.robertodiasduarte.com.br/retrieval-augmented-generation-rag-guia-completo-para-contadores/)  
6. Vector Embeddings: Guia Completo para IA e Aplicações \- RDD10+, acessado em agosto 12, 2025, [https://www.robertodiasduarte.com.br/vector-embeddings-guia-completo-para-ia-e-aplicacoes/](https://www.robertodiasduarte.com.br/vector-embeddings-guia-completo-para-ia-e-aplicacoes/)  
7. Azure OpenAI nas incorporações de Modelos do Azure AI Foundry \- Microsoft Learn, acessado em agosto 12, 2025, [https://learn.microsoft.com/pt-pt/azure/ai-foundry/openai/concepts/understand-embeddings](https://learn.microsoft.com/pt-pt/azure/ai-foundry/openai/concepts/understand-embeddings)  
8. O que são embeddings vetoriais? Uma explicação intuitiva \- DataCamp, acessado em agosto 12, 2025, [https://www.datacamp.com/pt/blog/vector-embedding](https://www.datacamp.com/pt/blog/vector-embedding)  
9. Mastering Chunking Strategies for RAG: Best Practices & Code ..., acessado em agosto 12, 2025, [https://community.databricks.com/t5/technical-blog/the-ultimate-guide-to-chunking-strategies-for-rag-applications/ba-p/113089](https://community.databricks.com/t5/technical-blog/the-ultimate-guide-to-chunking-strategies-for-rag-applications/ba-p/113089)  
10. Executar uma pesquisa de similaridade vetorial | AlloyDB for PostgreSQL \- Google Cloud, acessado em agosto 12, 2025, [https://cloud.google.com/alloydb/docs/ai/run-vector-similarity-search?hl=pt-br](https://cloud.google.com/alloydb/docs/ai/run-vector-similarity-search?hl=pt-br)  
11. O que é a pesquisa vetorial? Tudo que você precisa saber \- InterSystems, acessado em agosto 12, 2025, [https://www.intersystems.com/br/resources/o-que-e-a-pesquisa-vetorial-tudo-que-voce-precisa-saber/](https://www.intersystems.com/br/resources/o-que-e-a-pesquisa-vetorial-tudo-que-voce-precisa-saber/)  
12. How does vector search compare to hybrid search approaches? \- Milvus, acessado em agosto 12, 2025, [https://milvus.io/ai-quick-reference/how-does-vector-search-compare-to-hybrid-search-approaches](https://milvus.io/ai-quick-reference/how-does-vector-search-compare-to-hybrid-search-approaches)  
13. The focus on the top 10 in vector search is a product of wanting to prove value \- Hacker News, acessado em agosto 12, 2025, [https://news.ycombinator.com/item?id=37389876](https://news.ycombinator.com/item?id=37389876)  
14. O que é LLM? – Explicação sobre grandes modelos de linguagem ..., acessado em agosto 12, 2025, [https://aws.amazon.com/pt/what-is/large-language-model/](https://aws.amazon.com/pt/what-is/large-language-model/)  
15. O que são Large Language Models (LLMs)? \- Red Hat, acessado em agosto 12, 2025, [https://www.redhat.com/pt-br/topics/ai/what-are-large-language-models](https://www.redhat.com/pt-br/topics/ai/what-are-large-language-models)  
16. O que é geração aumentada de recuperação (Retrieval-Augmented Generation, RAG)?, acessado em agosto 12, 2025, [https://www.oracle.com/br/artificial-intelligence/generative-ai/retrieval-augmented-generation-rag/](https://www.oracle.com/br/artificial-intelligence/generative-ai/retrieval-augmented-generation-rag/)  
17. Comparativo Técnico e Casos de Uso \- Fine-Tuning, RAG e Engenharia de Prompt em LLMs \- Data Science Academy, acessado em agosto 12, 2025, [https://blog.dsacademy.com.br/comparativo-tecnico-e-casos-de-uso-fine-tuning-rag-e-engenharia-de-prompt-em-llms/](https://blog.dsacademy.com.br/comparativo-tecnico-e-casos-de-uso-fine-tuning-rag-e-engenharia-de-prompt-em-llms/)  
18. O que é geração aumentada de recuperação (RAG)? | Guia geral ..., acessado em agosto 12, 2025, [https://www.elastic.co/pt/what-is/retrieval-augmented-generation](https://www.elastic.co/pt/what-is/retrieval-augmented-generation)  
19. O que é pesquisa vetorial? \- IBM, acessado em agosto 12, 2025, [https://www.ibm.com/br-pt/think/topics/vector-search](https://www.ibm.com/br-pt/think/topics/vector-search)  
20. Um guia abrangente de busca híbrida | Elastic, acessado em agosto 12, 2025, [https://www.elastic.co/pt/what-is/hybrid-search](https://www.elastic.co/pt/what-is/hybrid-search)  
21. How do hybrid approaches combine full-text and vector search? \- Milvus, acessado em agosto 12, 2025, [https://milvus.io/ai-quick-reference/how-do-hybrid-approaches-combine-fulltext-and-vector-search](https://milvus.io/ai-quick-reference/how-do-hybrid-approaches-combine-fulltext-and-vector-search)  
22. Vector Search | Vertex AI \- Google Cloud, acessado em agosto 12, 2025, [https://cloud.google.com/vertex-ai/docs/vector-search/overview?hl=pt-br](https://cloud.google.com/vertex-ai/docs/vector-search/overview?hl=pt-br)  
23. How Data Cloud Hybrid Search Combines Keyword and Vector Retrieval to Elevate the Search Experience, acessado em agosto 12, 2025, [https://engineering.salesforce.com/how-data-cloud-hybrid-search-combines-keyword-and-vector-retrieval-to-elevate-the-search-experience/](https://engineering.salesforce.com/how-data-cloud-hybrid-search-combines-keyword-and-vector-retrieval-to-elevate-the-search-experience/)  
24. Melhor Software de Banco de Dados Vetorial: Avaliações de Usuários de Julho de 2025, acessado em agosto 12, 2025, [https://www.g2.com/pt/categories/vector-database](https://www.g2.com/pt/categories/vector-database)  
25. Mergulhe profundamente nos armazenamentos de dados vetoriais usando as Bases de Conhecimento do Amazon Bedrock | O blog da AWS, acessado em agosto 12, 2025, [https://aws.amazon.com/pt/blogs/aws-brasil/mergulhe-profundamente-nos-armazenamentos-de-dados-vetoriais-usando-as-bases-de-conhecimento-do-amazon-bedrock/](https://aws.amazon.com/pt/blogs/aws-brasil/mergulhe-profundamente-nos-armazenamentos-de-dados-vetoriais-usando-as-bases-de-conhecimento-do-amazon-bedrock/)  
26. Pesquisa vetorial no mundo real: como filtrar eficazmente sem prejudicar a recordação \- Milvus Blog, acessado em agosto 12, 2025, [https://milvus.io/pt/blog/how-to-filter-efficiently-without-killing-recall.md](https://milvus.io/pt/blog/how-to-filter-efficiently-without-killing-recall.md)  
27. Introducing reciprocal rank fusion for hybrid search \- OpenSearch, acessado em agosto 12, 2025, [https://opensearch.org/blog/introducing-reciprocal-rank-fusion-hybrid-search/](https://opensearch.org/blog/introducing-reciprocal-rank-fusion-hybrid-search/)  
28. Relevance scoring in hybrid search using Reciprocal Rank Fusion (RRF) \- Microsoft Learn, acessado em agosto 12, 2025, [https://learn.microsoft.com/en-us/azure/search/hybrid-search-ranking](https://learn.microsoft.com/en-us/azure/search/hybrid-search-ranking)  
29. Hybrid Search: Combined Full-Text and kNN Results \- Elasticsearch Labs, acessado em agosto 12, 2025, [https://www.elastic.co/search-labs/tutorials/search-tutorial/vector-search/hybrid-search](https://www.elastic.co/search-labs/tutorials/search-tutorial/vector-search/hybrid-search)  
30. 02-hybrid-search.ipynb \- Colab, acessado em agosto 12, 2025, [https://colab.research.google.com/github/elastic/elasticsearch-labs/blob/main/notebooks/search/02-hybrid-search.ipynb](https://colab.research.google.com/github/elastic/elasticsearch-labs/blob/main/notebooks/search/02-hybrid-search.ipynb)  
31. About hybrid search | Vertex AI | Google Cloud, acessado em agosto 12, 2025, [https://cloud.google.com/vertex-ai/docs/vector-search/about-hybrid-search](https://cloud.google.com/vertex-ai/docs/vector-search/about-hybrid-search)  
32. Hybrid search in Spanner: combine full-text and vector search | Google Cloud Blog, acessado em agosto 12, 2025, [https://cloud.google.com/blog/topics/developers-practitioners/hybrid-search-in-spanner-combine-full-text-and-vector-search](https://cloud.google.com/blog/topics/developers-practitioners/hybrid-search-in-spanner-combine-full-text-and-vector-search)  
33. Hybrid search | Weaviate Documentation, acessado em agosto 12, 2025, [https://docs.weaviate.io/weaviate/concepts/search/hybrid-search](https://docs.weaviate.io/weaviate/concepts/search/hybrid-search)  
34. Vector Databases for Enterprise RAG: Comparing Pinecone, Weaviate, and Chroma, acessado em agosto 12, 2025, [https://ragaboutit.com/vector-databases-for-enterprise-rag-comparing-pinecone-weaviate-and-chroma/](https://ragaboutit.com/vector-databases-for-enterprise-rag-comparing-pinecone-weaviate-and-chroma/)  
35. Comparing Chroma DB, Weaviate, and Pinecone: Which Vector Database is Right for You?, acessado em agosto 12, 2025, [https://medium.com/@rohitupadhye799/comparing-chroma-db-weaviate-and-pinecone-which-vector-database-is-right-for-you-3b85b561b3a3](https://medium.com/@rohitupadhye799/comparing-chroma-db-weaviate-and-pinecone-which-vector-database-is-right-for-you-3b85b561b3a3)  
36. Vector Database Comparison: Pinecone vs Weaviate vs Qdrant vs FAISS vs Milvus vs Chroma (2025) | LiquidMetal AI, acessado em agosto 12, 2025, [https://liquidmetal.ai/casesAndBlogs/vector-comparison/](https://liquidmetal.ai/casesAndBlogs/vector-comparison/)  
37. What Is Chroma? An Open Source Embedded Database | Oracle Brasil, acessado em agosto 12, 2025, [https://www.oracle.com/br/database/vector-database/chromadb/](https://www.oracle.com/br/database/vector-database/chromadb/)  
38. Pinecone vs Weaviate vs Chroma 2025: Complete Vector Database Comparison | Performance, Pricing, Features \- Aloa, acessado em agosto 12, 2025, [https://aloa.co/ai/comparisons/vector-database-comparison/pinecone-vs-weaviate-vs-chroma](https://aloa.co/ai/comparisons/vector-database-comparison/pinecone-vs-weaviate-vs-chroma)  
39. Most Popular Vector Databases You Must Know in 2025 \- Dataaspirant, acessado em agosto 12, 2025, [https://dataaspirant.com/popular-vector-databases/](https://dataaspirant.com/popular-vector-databases/)  
40. Alternativas ao Pinecone? (Bancos de dados vetoriais) \[D\] : r/MachineLearning \- Reddit, acessado em agosto 12, 2025, [https://www.reddit.com/r/MachineLearning/comments/12m9pg0/alternatives\_to\_pinecone\_vector\_databases\_d/?tl=pt-br](https://www.reddit.com/r/MachineLearning/comments/12m9pg0/alternatives_to_pinecone_vector_databases_d/?tl=pt-br)  
41. Top Vector Database for RAG: Qdrant vs Weaviate vs Pinecone \- Research AIMultiple, acessado em agosto 12, 2025, [https://research.aimultiple.com/vector-database-for-rag/](https://research.aimultiple.com/vector-database-for-rag/)  
42. Top embedding models on the MTEB leaderboard | Modal Blog, acessado em agosto 12, 2025, [https://modal.com/blog/mteb-leaderboard-article](https://modal.com/blog/mteb-leaderboard-article)  
43. FinMTEB: Finance Massive Text Embedding Benchmark \- arXiv, acessado em agosto 12, 2025, [https://arxiv.org/html/2502.10990v2](https://arxiv.org/html/2502.10990v2)  
44. Daily Papers \- Hugging Face, acessado em agosto 12, 2025, [https://huggingface.co/papers?q=Portuguese%20texts](https://huggingface.co/papers?q=Portuguese+texts)  
45. Portuguese LLM Leaderboard best models ❤️‍ \- a eduagarcia Collection \- Hugging Face, acessado em agosto 12, 2025, [https://huggingface.co/collections/eduagarcia/portuguese-llm-leaderboard-best-models-65c152c13ab3c67bc4f203a6](https://huggingface.co/collections/eduagarcia/portuguese-llm-leaderboard-best-models-65c152c13ab3c67bc4f203a6)  
46. ajdavidl/Portuguese-NLP: List of resources and tools developed with focus on Portuguese. \- GitHub, acessado em agosto 12, 2025, [https://github.com/ajdavidl/Portuguese-NLP](https://github.com/ajdavidl/Portuguese-NLP)  
47. vstackai-law-1: Best in Class Legal Embedding Model \- VectorStack AI, acessado em agosto 12, 2025, [https://www.vectorstack.ai/blog/best-in-class-legal-domain-embeddings-vstackai-law-1](https://www.vectorstack.ai/blog/best-in-class-legal-domain-embeddings-vstackai-law-1)  
48. Daily Papers \- Hugging Face, acessado em agosto 12, 2025, [https://huggingface.co/papers?q=Portuguese%20vocabulary](https://huggingface.co/papers?q=Portuguese+vocabulary)  
49. MMTEB: Massive Multilingual Text Embedding Benchmark \- OpenReview, acessado em agosto 12, 2025, [https://openreview.net/forum?id=zl3pfz4VCV](https://openreview.net/forum?id=zl3pfz4VCV)  
50. stjiris/bert-large-portuguese-cased-legal-mlm-sts-v1.0 \- Hugging Face, acessado em agosto 12, 2025, [https://huggingface.co/stjiris/bert-large-portuguese-cased-legal-mlm-sts-v1.0](https://huggingface.co/stjiris/bert-large-portuguese-cased-legal-mlm-sts-v1.0)  
51. Breaking up is hard to do: Chunking in RAG applications \- The Stack Overflow Blog, acessado em agosto 12, 2025, [https://stackoverflow.blog/2024/12/27/breaking-up-is-hard-to-do-chunking-in-rag-applications/](https://stackoverflow.blog/2024/12/27/breaking-up-is-hard-to-do-chunking-in-rag-applications/)  
52. Chunking and Embedding Strategies in RAG: A Guide to Optimizing Retrieval-Augmented Generation | by Tahir Saeed | Medium, acessado em agosto 12, 2025, [https://medium.com/@tahir.saeed\_46137/chunking-and-embedding-strategies-in-rag-a-guide-to-optimizing-retrieval-augmented-generation-7c95432423b1](https://medium.com/@tahir.saeed_46137/chunking-and-embedding-strategies-in-rag-a-guide-to-optimizing-retrieval-augmented-generation-7c95432423b1)  
53. Técnicas Avançadas de Chunking para Otimizar Sistemas LLM e RAG \- RDD10+, acessado em agosto 12, 2025, [https://www.robertodiasduarte.com.br/tecnicas-avancadas-de-chunking-para-otimizar-sistemas-llm-e-rag/](https://www.robertodiasduarte.com.br/tecnicas-avancadas-de-chunking-para-otimizar-sistemas-llm-e-rag/)  
54. Estratégias de Chunking em Aplicações de IA Generativa \- Data Science Academy, acessado em agosto 12, 2025, [https://blog.dsacademy.com.br/estrategias-de-chunking-em-aplicacoes-de-ia-generativa/](https://blog.dsacademy.com.br/estrategias-de-chunking-em-aplicacoes-de-ia-generativa/)  
55. Vector Search at Scale: Cloud vs. Local DBs: Build a RAG App with Pinecone, LangChain & OpenAI | by Vamshi Krishna Ginna | Medium, acessado em agosto 12, 2025, [https://medium.com/@vamshiginna1606/vector-search-at-scale-cloud-vs-local-dbs-build-a-rag-app-with-pinecone-langchain-openai-778faf513db4](https://medium.com/@vamshiginna1606/vector-search-at-scale-cloud-vs-local-dbs-build-a-rag-app-with-pinecone-langchain-openai-778faf513db4)  
56. HNSW: Otimize buscas semânticas em sistemas RAG com bancos vetoriais \- RDD10+, acessado em agosto 12, 2025, [https://www.robertodiasduarte.com.br/hnsw-otimize-buscas-semanticas-em-sistemas-rag-com-bancos-vetoriais/](https://www.robertodiasduarte.com.br/hnsw-otimize-buscas-semanticas-em-sistemas-rag-com-bancos-vetoriais/)  
57. Vector Database Basics: HNSW | TigerData, acessado em agosto 12, 2025, [https://www.tigerdata.com/blog/vector-database-basics-hnsw](https://www.tigerdata.com/blog/vector-database-basics-hnsw)  
58. Quantixar: High-Performance Vector Data Management System \- arXiv, acessado em agosto 12, 2025, [https://arxiv.org/html/2403.12583v1](https://arxiv.org/html/2403.12583v1)  
59. Understanding Vector Indexing: A Comprehensive Guide | by MyScale \- Medium, acessado em agosto 12, 2025, [https://medium.com/@myscale/understanding-vector-indexing-a-comprehensive-guide-d1abe36ccd3c](https://medium.com/@myscale/understanding-vector-indexing-a-comprehensive-guide-d1abe36ccd3c)  
60. Cost Optimized Vector Database: Introduction to Amazon OpenSearch Service quantization techniques | AWS Big Data Blog, acessado em agosto 12, 2025, [https://aws.amazon.com/blogs/big-data/cost-optimized-vector-database-introduction-to-amazon-opensearch-service-quantization-techniques/](https://aws.amazon.com/blogs/big-data/cost-optimized-vector-database-introduction-to-amazon-opensearch-service-quantization-techniques/)  
61. Why Vector Quantization Matters for AI Workloads \- MongoDB, acessado em agosto 12, 2025, [https://www.mongodb.com/company/blog/innovation/why-vector-quantization-matters-for-ai-workloads](https://www.mongodb.com/company/blog/innovation/why-vector-quantization-matters-for-ai-workloads)  
62. Best UX Practices for Search Interface \- Qubstudio, acessado em agosto 12, 2025, [https://qubstudio.com/blog/best-ux-practices-for-search-interface/](https://qubstudio.com/blog/best-ux-practices-for-search-interface/)  
63. Best Practices for Search Results | by Nick Babich \- UX Planet, acessado em agosto 12, 2025, [https://uxplanet.org/best-practices-for-search-results-1bbed9d7a311](https://uxplanet.org/best-practices-for-search-results-1bbed9d7a311)  
64. 6 Search UX Best Practices: Bar & Results Design 2025, acessado em agosto 12, 2025, [https://www.designstudiouiux.com/blog/search-ux-best-practices/](https://www.designstudiouiux.com/blog/search-ux-best-practices/)