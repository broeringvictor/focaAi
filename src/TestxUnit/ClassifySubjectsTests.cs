using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.Questions.ClassifySubjects;
using FocaAi.Domain.StudyContext.UseCases.Questions.ClassifySubjects.Contracts;

namespace TestxUnit;

public class ClassifySubjectsTests
{
    private static FocaAi.Domain.StudyContext.Entities.Question MakeQuestion()
    {
        return new FocaAi.Domain.StudyContext.Entities.Question(
            statement: "Sobre princípios constitucionais, assinale a alternativa correta.",
            alternativeA: "Princípio da legalidade estrita.",
            alternativeB: "Princípio da moralidade administrativa.",
            alternativeC: "Princípio da inafastabilidade da jurisdição.",
            alternativeD: "Princípio da anterioridade eleitoral.",
            correctAnswer: FocaAi.Domain.StudyContext.Enums.CorrectAlternative.A);
    }

    [Fact]
    public async Task Handler_Classifies_And_Persists()
    {
        var q = MakeQuestion();
        var repo = new Mock<IRepository>();
        repo.Setup(r => r.GetQuestionsWithoutSubjectAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([q]);
        var saved = false;
        repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Callback(() => saved = true)
            .Returns(Task.CompletedTask);

        var svc = new Mock<IService>();
        svc.Setup(s => s.ClassifyAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(LawSubject.DIREITO_CONSTITUCIONAL);

        var handler = new Handler(repo.Object, svc.Object);
        var resp = await handler.Handle(new Request(10), CancellationToken.None);

        Assert.Equal(1, resp.Total);
        Assert.Equal(1, resp.Classified);
        Assert.Single(resp.Items);
        Assert.True(resp.Items[0].Success);
    Assert.Equal(LawSubject.DIREITO_CONSTITUCIONAL, resp.Items[0].Subject);
        Assert.True(saved);
    }

    [Fact]
    public async Task Handler_NoPendingQuestions_ReturnsMessage()
    {
        var repo = new Mock<IRepository>();
        repo.Setup(r => r.GetQuestionsWithoutSubjectAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        var svc = new Mock<IService>();
        var handler = new Handler(repo.Object, svc.Object);
        var resp = await handler.Handle(new Request(5), CancellationToken.None);
        Assert.Equal(200, resp.StatusCode);
        Assert.Equal("Nenhuma questão pendente de classificação", resp.Message);
    }

    [Fact]
    public async Task Handler_ServiceReturnsNull_ItemMarkedFailure_NoSave()
    {
        var q = MakeQuestion();
        var repo = new Mock<IRepository>();
        repo.Setup(r => r.GetQuestionsWithoutSubjectAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([q]);
        var svc = new Mock<IService>();
        svc.Setup(s => s.ClassifyAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((LawSubject?)null);
        var handler = new Handler(repo.Object, svc.Object);
        var resp = await handler.Handle(new Request(10), CancellationToken.None);
        Assert.Equal(1, resp.Total);
        Assert.Equal(0, resp.Classified);
        Assert.Single(resp.Items);
        Assert.False(resp.Items[0].Success);
        repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handler_ExceptionDuringClassification_ItemMarkedFailure_NoSave()
    {
        var q = MakeQuestion();
        var repo = new Mock<IRepository>();
        repo.Setup(r => r.GetQuestionsWithoutSubjectAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([q]);
        var svc = new Mock<IService>();
        svc.Setup(s => s.ClassifyAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("ai error"));
        var handler = new Handler(repo.Object, svc.Object);
        var resp = await handler.Handle(new Request(10), CancellationToken.None);
        Assert.Equal(1, resp.Total);
        Assert.Equal(0, resp.Classified);
        Assert.Single(resp.Items);
        Assert.False(resp.Items[0].Success);
        repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
