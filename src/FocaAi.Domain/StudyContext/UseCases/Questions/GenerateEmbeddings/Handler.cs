using FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Contracts;
using MediatR;



namespace FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings;

/// <summary>
/// Handles the use case for generating and persisting vector embeddings for questions.
/// </summary>
public sealed class Handler(IRepository repository,
        IService service
        ) : IRequestHandler<Request, Response>
    {
        private const int ExpectedEmbeddingDimension = 1536;

        /// <summary>
        /// Orchestrates the process of fetching questions, generating embeddings, and saving them.
        /// </summary>
        public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
        {
            // 1. Fetch questions that need an embedding from the repository.
            var questions = await repository.GetQuestionsWithEmbeddingsAsync(request.Max, cancellationToken);
            var questionList = questions.ToList();

            if (!questionList.Any())
                return new Response("Nenhuma questão pendente de embedding", statusCode: 400);

            var items = new List<Item>();
            var updatedCount = 0;

            // 2. Process each question to generate and set its embedding.
            foreach (var question in questionList)
            {
                var wasSuccessful = await ProcessQuestionAsync(question, cancellationToken);
                if (wasSuccessful)
                    updatedCount++;
                
                items.Add(new Item(question.Id, wasSuccessful));
            }

            // 3. Persist changes to the database if any questions were successfully updated.
            if (updatedCount > 0)
                await repository.SaveChangesAsync(cancellationToken);

            // 4. Return a response summarizing the operation.
            var message = updatedCount == 0 ? "Falha em gerar embeddings" : "OK";
            return new Response(questionList.Count, updatedCount, items, message);
        }

        /// <summary>
        /// Generates, validates, normalizes, and sets the embedding for a single question.
        /// </summary>
        /// <returns>True if the embedding was processed and set successfully; otherwise, false.</returns>
        private async Task<bool> ProcessQuestionAsync(Entities.Question question, CancellationToken cancellationToken)
        {
            var inputText = BuildEmbeddingInput(question);
            var embedding = await service.CreateEmbeddingAsync(inputText, cancellationToken);

            // Validate the generated embedding.
            if (embedding is not { Length: ExpectedEmbeddingDimension })
            {
                if (embedding != null)
                    return false;
            }

            // Normalize the vector to have a magnitude of 1 (unit vector).
            NormalizeEmbedding(embedding!);

            // Convert the float array to a byte array for database storage.
            if (embedding != null)
            {
                var embeddingBytes = ConvertEmbeddingToBytes(embedding);
            
                question.SetEmbedding(embeddingBytes);
            }

            return true;
        }

        /// <summary>
        /// Normalizes a vector by dividing each component by its magnitude.
        /// This is useful for distance calculations like cosine similarity.
        /// </summary>
        private static void NormalizeEmbedding(float[] embedding)
        {
            var norm = Math.Sqrt(embedding.Sum(v => (double)v * v));
            if (norm > 0)
            {
                for (var i = 0; i < embedding.Length; i++)
                    embedding[i] = (float)(embedding[i] / norm);
            }
        }

        /// <summary>
        /// Converts a float array representing the embedding into a byte array.
        /// </summary>
        private static byte[] ConvertEmbeddingToBytes(float[] embedding)
        {
            var bytes = new byte[embedding.Length * sizeof(float)];
            Buffer.BlockCopy(embedding, 0, bytes, 0, bytes.Length);
            return bytes;
        }

        /// <summary>
        /// Builds the input string for the embedding model from a question's details.
        /// </summary>
        private static string BuildEmbeddingInput(Entities.Question q)
        {
            return $"Enunciado: {q.Statement}\nA){q.AlternativeA} B){q.AlternativeB} C){q.AlternativeC} D){q.AlternativeD}";
        }
        }