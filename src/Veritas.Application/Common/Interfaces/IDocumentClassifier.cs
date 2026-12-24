using Veritas.Domain.Enums;

namespace Veritas.Application.Common.Interfaces;

public interface IDocumentClassifier
{
    /// <summary>Guesses the high-level category of a document from its text.</summary>
    DocumentCategory Classify(string text);
}
