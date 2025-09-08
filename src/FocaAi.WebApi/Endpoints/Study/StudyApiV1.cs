using FocaAi.WebApi.Endpoints.Study.Questions;
using FlashcardEndpoints = FocaAi.WebApi.Endpoints.Study.Flashcards.Flashcard.StudyEndpoints;
using DeckEndpoints = FocaAi.WebApi.Endpoints.Study.Deck.StudyEndpoints;


namespace FocaAi.WebApi.Endpoints.Study;

public static class StudyApiV1
{
    public static IEndpointRouteBuilder MapStudyApiV1(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/v1/study")
            .WithOpenApi();

        // Flashcards CRUD/visualização
        var flashcardsGroup = group.MapGroup("/flashcards").WithTags("Study.Flashcards");
        FlashcardEndpoints.MapCreateFlashcardEndpoint(flashcardsGroup);
        FlashcardEndpoints.MapDeleteFlashcardEndpoint(flashcardsGroup);
        FlashcardEndpoints.MapGetAllFlashcardEndpoint(flashcardsGroup);
        FlashcardEndpoints.MapSummaryFlashcardEndpoint(flashcardsGroup);
        FlashcardEndpoints.MapGetFlashcardByIdEndpoint(flashcardsGroup);
        FlashcardEndpoints.MapStudyFlashcardEndpoint(flashcardsGroup);

        // Deck (estudo principal: seleção e resposta)
        var deckGroup = group.MapGroup("/deck").WithTags("Study.Deck");
        DeckEndpoints.MapGetNextFlashcardEndpoint(deckGroup);
        DeckEndpoints.MapAnswerFlashcardQuestionEndpoint(deckGroup);


        // Flashcards Save subgroup
        var flashcardsSaveGroup = group.MapGroup("/flashcards").WithTags("Study.Flashcards - Save");
        Flashcards.Save.StudyEndpoints.MapAutoSaveEndpoint(flashcardsSaveGroup);
        Flashcards.Save.StudyEndpoints.MapSaveQuestionsEndpoint(flashcardsSaveGroup);

        // Flashcards IA subgroup
        var flashcardsIaGroup = group.MapGroup("/flashcards").WithTags("Study.Flashcards - IA");
        Flashcards.IA.StudyEndpoints.MapGenerateFlashcardEmbeddingEndpoint(flashcardsIaGroup);
        Flashcards.IA.StudyEndpoints.MapVectorSearchFlashcardQuestionsEndpoint(flashcardsIaGroup);
        Flashcards.IA.StudyEndpoints.MapHasEmbeddingsEndpoint(flashcardsIaGroup);

        // Questions endpoints
        var questionsGroup = group.MapGroup("/questions").WithTags("Study.Questions");
        StudyQuestionsEndpoints.MapVectorSearchQuestionsEndpoint(questionsGroup);
        StudyQuestionsEndpoints.MapGenerateEmbeddingsQuestionsEndpoint(questionsGroup);
        StudyQuestionsEndpoints.MapClassifySubjectsQuestionsEndpoint(questionsGroup);


        return routes;
    }
}