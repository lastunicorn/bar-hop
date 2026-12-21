# Shared steps in C#

A shared step is a static method of a class beside the use cases, taking the ports it needs ([Shared steps](../shared-steps.md)). The class is `internal`: when the UI is in another project, the compiler keeps it from calling the steps.

## Example

Loading and saving a document, with the two mappings between the port's DTO and the entity, which only this class knows:

```csharp
// Documents/UseCases/DocumentSteps.cs

namespace Documents.UseCases;

/// <summary>Loading and saving a document, shared by the use cases.</summary>
internal static class DocumentSteps
{
	/// <summary>Loads a document, as the domain's entity.</summary>
	/// <returns>The document, or <c>null</c> when no document has the id.</returns>
	public static async Task<Document?> LoadAsync(IDocumentStore documents, DocumentId id)
	{
		StoredDocument? stored = await documents.LoadAsync(id); // a port
		return stored is null ? null : FromStored(stored);
	}

	/// <summary>Saves a document, replacing the one with the same id.</summary>
	/// <returns><c>null</c> when saved; otherwise why it was not.</returns>
	public static Task<SaveFailure?> SaveAsync(IDocumentStore documents, Document document) =>
		documents.SaveAsync(ToStored(document)); // a port

	private static Document FromStored(StoredDocument stored) =>
		new(stored.Id, stored.Name, stored.Content, stored.ModifiedAt);

	private static StoredDocument ToStored(Document document) =>
		new(document.Id, document.Name, document.Content, document.ModifiedAt);
}
```

`FromStored` builds the document through its constructor, so a stored document breaking the domain's rules throws instead of being loaded.

`RenameDocumentUseCase` calls both steps, instead of the port and the mappings:

```csharp
// Documents/UseCases/RenameDocument/RenameDocumentUseCase.cs

/// <summary>Renames a document.</summary>
public sealed class RenameDocumentUseCase(IDocumentStore documents, IClock clock)
{
	/// <summary>Renames the document, and saves it.</summary>
	public async Task<RenameDocumentResult> ExecuteAsync(RenameDocumentInput input)
	{
		Document? document = await DocumentSteps.LoadAsync(documents, input.DocumentId); // a shared step
		if (document is null)
		{
			return RenameDocumentResult.NotFound;
		}

		if (document.Rename(input.NewName, clock.Now) is NameError nameError) // the domain
		{
			return RenameDocumentResult.InvalidName(nameError);
		}

		if (await DocumentSteps.SaveAsync(documents, document) is SaveFailure saveFailure) // a shared step
		{
			return RenameDocumentResult.NotSaved(saveFailure);
		}

		return RenameDocumentResult.Success;
	}
}
```

`OpenDocumentUseCase` calls the first:

```csharp
// Documents/UseCases/OpenDocument/OpenDocumentInput.cs

namespace Documents.UseCases.OpenDocument;

/// <summary>The input of <see cref="OpenDocumentUseCase"/>.</summary>
public sealed record OpenDocumentInput(DocumentId DocumentId);
```

```csharp
// Documents/UseCases/OpenDocument/DocumentView.cs

namespace Documents.UseCases.OpenDocument;

/// <summary>The document, as the caller sees it.</summary>
public sealed record DocumentView(DocumentId Id, string Name, string Content);
```

```csharp
// Documents/UseCases/OpenDocument/OpenDocumentResult.cs

namespace Documents.UseCases.OpenDocument;

/// <summary>The outcome of <see cref="OpenDocumentUseCase"/>: one of the records nested in it.</summary>
public abstract record OpenDocumentResult
{
	private OpenDocumentResult()
	{
	}

	/// <summary>The document was found.</summary>
	public sealed record SuccessResult(DocumentView Document) : OpenDocumentResult;

	/// <summary>Creates a <see cref="SuccessResult"/>.</summary>
	public static OpenDocumentResult Success(DocumentView document)
	{
		return new SuccessResult(document);
	}

	/// <summary>No document has the id.</summary>
	public sealed record NotFoundResult : OpenDocumentResult;

	/// <summary>The <see cref="NotFoundResult"/>, shared, as it carries no data.</summary>
	public static readonly OpenDocumentResult NotFound = new NotFoundResult();
}
```

```csharp
// Documents/UseCases/OpenDocument/OpenDocumentUseCase.cs

namespace Documents.UseCases.OpenDocument;

/// <summary>Opens a document, to show it.</summary>
public sealed class OpenDocumentUseCase(IDocumentStore documents)
{
	/// <summary>Loads the document.</summary>
	public async Task<OpenDocumentResult> ExecuteAsync(OpenDocumentInput input)
	{
		Document? document = await DocumentSteps.LoadAsync(documents, input.DocumentId); // a shared step
		if (document is null)
		{
			return OpenDocumentResult.NotFound;
		}

		return OpenDocumentResult.Success(new DocumentView(document.Id, document.Name, document.Content));
	}
}
```

`DocumentView` is a copy, not the entity: `Document` has methods that change it, which the caller must reach only through a use case ([Data across boundaries](../data-across-boundaries.md)). Each use case turns a missing document into its own _not found_.
