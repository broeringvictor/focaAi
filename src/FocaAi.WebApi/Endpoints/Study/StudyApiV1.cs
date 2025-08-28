// É recomendável remover o alias 'using FlashcardEndpoints' pois ele não ajuda neste caso.



namespace FocaAi.WebApi.Endpoints.Study;

public static class StudyApiV1
{
    public static IEndpointRouteBuilder MapStudyApiV1(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/v1/study")
            .WithOpenApi();

        // Agrupa os endpoints relacionados a Flashcards
        var flashcardsGroup = group.MapGroup("/flashcards").WithTags("Flashcards");
        Flashcards.Flashcard.StudyEndpoints.MapCreateFlashcardEndpoint(flashcardsGroup);
        Flashcards.Flashcard.StudyEndpoints.MapDeleteFlashcardEndpoint(flashcardsGroup);
        Flashcards.Flashcard.StudyEndpoints.MapGetAllFlashcardEndpoint(flashcardsGroup);
        Flashcards.Flashcard.StudyEndpoints.MapSummaryFlashcardEndpoint(flashcardsGroup);
        Flashcards.Flashcard.StudyEndpoints.MapGetFlashcardByIdEndpoint(flashcardsGroup);

        
        var flashcardsSaveGroup = group.MapGroup("/flashcards").WithTags("Flashcards - Save");
        Flashcards.Save.StudyEndpoints.MapAutoSaveEndpoint(flashcardsSaveGroup);
        Flashcards.Save.StudyEndpoints.MapSaveQuestionsEndpoint(flashcardsSaveGroup);
        
        var flashcardsIaGroup = group.MapGroup("/flashcards").WithTags("Flashcards - IA");
        Flashcards.IA.StudyEndpoints.MapGenerateFlashcardEmbeddingEndpoint(flashcardsIaGroup);
        Flashcards.IA.StudyEndpoints.MapVectorSearchFlashcardQuestionsEndpoint(flashcardsIaGroup);
        
        var questionsGroup = group.MapGroup("/questions");
        Questions.StudyQuestionsEndpoints.MapVectorSearchQuestionsEndpoint(questionsGroup);
        Questions.StudyQuestionsEndpoints.MapGenerateEmbeddingsQuestionsEndpoint(questionsGroup);
        Questions.StudyQuestionsEndpoints.MapClassifySubjectsQuestionsEndpoint(questionsGroup);
        
        return routes;
    }
}