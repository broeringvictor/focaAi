namespace FocaAi.Domain.Tests.StudyContext.ValueObjects;
using FocaAi.Domain.StudyContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;
using System;
using Xunit;

public class SubjectTest
{
    [Fact]
    public void ShouldCreate_Subject_WithValidStringCode()
    {
        // Arrange
        string validCode = "DIREITO_PENAL";

        // Act
        var subject = Subject.Create(validCode);

        // Assert
        Assert.NotNull(subject);
        Assert.Equal(LawSubject.DIREITO_PENAL, subject.SubjectsId);
    }

    [Fact]
    public void ShouldThrowException_WhenCreatingSubject_WithInvalidStringCode()
    {
        // Arrange
        string invalidCode = "INVALID_CODE";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Subject.Create(invalidCode));
    }

    [Fact]
    public void ShouldCreate_Subject_WithValidEnumValue()
    {
        // Arrange
        var validEnum = LawSubject.DIREITO_PENAL;

        // Act
        var subject = Subject.Create(validEnum);

        // Assert
        Assert.NotNull(subject);
        Assert.Equal(validEnum, subject.SubjectsId);
    }

    [Fact]
    public void ShouldValidate_ValidAndInvalidCodes()
    {
        // Arrange
        string validCode = "DIREITO_PENAL";
        string invalidCode = "INVALID_CODE";

        // Act & Assert
        Assert.True(Subject.IsValidCode(validCode));
        Assert.False(Subject.IsValidCode(invalidCode));
    }

    [Fact]
    public void ShouldParse_ValidStringCode()
    {
        // Arrange
        string validCode = "DIREITO_PENAL";

        // Act
        var subject = Subject.Parse(validCode);

        // Assert
        Assert.NotNull(subject);
        Assert.Equal(LawSubject.DIREITO_PENAL, subject.SubjectsId);
    }

    [Fact]
    public void ShouldThrowException_WhenParsingInvalidStringCode()
    {
        // Arrange
        string invalidCode = "INVALID_CODE";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Subject.Parse(invalidCode));
    }

    [Fact]
    public void ShouldUpdate_Subject_WithValidCode()
    {
        // Arrange
        var subject = Subject.Create("DIREITO_PENAL");
        string newValidCode = "DIREITO_CIVIL";

        // Act
        var updatedSubject = subject.Update(newValidCode);

        // Assert
        Assert.NotNull(updatedSubject);
        Assert.Equal(LawSubject.DIREITO_CIVIL, updatedSubject.SubjectsId);
    }

    [Fact]
    public void ShouldThrowException_WhenUpdatingSubject_WithInvalidCode()
    {
        // Arrange
        var subject = Subject.Create("DIREITO_PENAL");
        string invalidCode = "INVALID_CODE";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => subject.Update(invalidCode));
    }
}