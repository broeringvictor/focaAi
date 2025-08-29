// É recomendável remover o alias 'using FlashcardEndpoints' pois ele não ajuda neste caso.


using FocaAi.WebApi.Endpoints.Study.Flashcards.Flashcard;
using FocaAi.WebApi.Endpoints.Study.Questions;


namespace FocaAi.WebApi.Endpoints.Study;

public static class StudyApiV1
{
    public static IEndpointRouteBuilder MapStudyApiV1(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/v1/study")
            .WithOpenApi();

        // Agrupa os endpoints relacionados a Flashcards
        var flashcardsGroup = group.MapGroup("/flashcards").WithTags("Flashcards");
        StudyEndpoints.MapCreateFlashcardEndpoint(flashcardsGroup);
        StudyEndpoints.MapDeleteFlashcardEndpoint(flashcardsGroup);
        StudyEndpoints.MapGetAllFlashcardEndpoint(flashcardsGroup);
        StudyEndpoints.MapSummaryFlashcardEndpoint(flashcardsGroup);
        StudyEndpoints.MapGetFlashcardByIdEndpoint(flashcardsGroup);


        var flashcardsSaveGroup = group.MapGroup("/flashcards").WithTags("Flashcards - Save");
        Flashcards.Save.StudyEndpoints.MapAutoSaveEndpoint(flashcardsSaveGroup);
        Flashcards.Save.StudyEndpoints.MapSaveQuestionsEndpoint(flashcardsSaveGroup);

        var flashcardsIaGroup = group.MapGroup("/flashcards").WithTags("Flashcards - IA");
        Flashcards.IA.StudyEndpoints.MapGenerateFlashcardEmbeddingEndpoint(flashcardsIaGroup);
        Flashcards.IA.StudyEndpoints.MapVectorSearchFlashcardQuestionsEndpoint(flashcardsIaGroup);
        Flashcards.IA.StudyEndpoints.MapHasEmbeddingsEndpoint(flashcardsIaGroup);

        var questionsGroup = group.MapGroup("/questions").WithTags("Questions");
        StudyQuestionsEndpoints.MapVectorSearchQuestionsEndpoint(questionsGroup);
        StudyQuestionsEndpoints.MapGenerateEmbeddingsQuestionsEndpoint(questionsGroup);
        StudyQuestionsEndpoints.MapClassifySubjectsQuestionsEndpoint(questionsGroup);

        return routes;
    }
}