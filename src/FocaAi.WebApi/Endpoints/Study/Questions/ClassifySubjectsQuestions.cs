using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

using Request = FocaAi.Application.StudyContext.Questions.ClassifySubjects.Request;
using Response = FocaAi.Application.StudyContext.Questions.ClassifySubjects.Response;

namespace FocaAi.WebApi.Endpoints.Study.Questions;

public static partial class StudyQuestionsEndpoints
{
    internal static void MapClassifySubjectsQuestionsEndpoint(RouteGroupBuilder questionsGroup)
    {
        questionsGroup.MapPost("/classify-subjects", ClassifySubjectsEndpoint)
            .WithName("ClassifyQuestionSubjects")
            .WithSummary("Classifica questões sem SubjectsId usando IA")
            .WithDescription(
                "Utiliza modelo de chat para atribuir SubjectsId (LawSubject) às questões ainda não classificadas")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status500InternalServerError);
    }

    private static async Task<Results<Ok<Response>, ProblemHttpResult>>
        ClassifySubjectsEndpoint(
            [FromBody] Request request,
            [FromServices] IMediator mediator)
    {
        var resp = await mediator.Send(request);
        if (resp.StatusCode != 200)
            return TypedResults.Problem(statusCode: resp.StatusCode, detail: resp.Message);
        return TypedResults.Ok(resp);
    }
}