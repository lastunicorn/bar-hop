# Domain in C#

Data and rules live together: a class with its methods ([Domain](../domain.md)). Its constructor and its methods keep its invariants, so no code outside it can build or change it into a state its rules forbid.

## Example

The document, and the rule that renames it:

```csharp
// Documents/Domain/Document.cs

namespace Documents.Domain;

/// <summary>A document's id: a value.</summary>
public readonly record struct DocumentId(Guid Value);

/// <summary>Why a document's name was rejected.</summary>
public enum NameError
{
	/// <summary>The name is empty, or only spaces.</summary>
	Empty,

	/// <summary>The name is longer than <see cref="Document.MaxNameLength"/>.</summary>
	TooLong,
}

/// <summary>A document: an entity, whose identity is its id.</summary>
public sealed class Document
{
	/// <summary>The longest name a document may have.</summary>
	public const int MaxNameLength = 100;

	/// <summary>Creates a document. Its name is trimmed, and must be valid.</summary>
	/// <exception cref="ArgumentException">The name is empty or too long.</exception>
	public Document(DocumentId id, string name, string content, DateTimeOffset modifiedAt)
	{
		string trimmed = name.Trim();
		if (CheckName(trimmed) is NameError error)
		{
			throw new ArgumentException($"Invalid document name: {error}.", nameof(name));
		}

		Id = id;
		Name = trimmed;
		Content = content;
		ModifiedAt = modifiedAt;
	}

	/// <summary>The document's identity.</summary>
	public DocumentId Id { get; }

	/// <summary>The document's name: trimmed, never empty nor too long.</summary>
	public string Name { get; private set; }

	/// <summary>The document's content.</summary>
	public string Content { get; private set; }

	/// <summary>When the document was last changed.</summary>
	public DateTimeOffset ModifiedAt { get; private set; }

	/// <summary>Renames the document at the given time. The name is trimmed.</summary>
	/// <returns><c>null</c> when renamed; otherwise why the name was rejected, the document unchanged.</returns>
	public NameError? Rename(string newName, DateTimeOffset now)
	{
		string trimmed = newName.Trim();
		if (CheckName(trimmed) is NameError error)
		{
			return error;
		}

		Name = trimmed;
		ModifiedAt = now;
		return null;
	}

	private static NameError? CheckName(string name)
	{
		if (name.Length == 0)
		{
			return NameError.Empty;
		}

		return name.Length > MaxNameLength ? NameError.TooLong : null;
	}
}
```

It takes the time as an argument, reads no clock, and returns a rejected name as a value: its tests are plain calls, with no fake.

A name given by the user is checked by `Rename`, which returns the failure, since the user may get it wrong. A name given to the constructor, from code or from storage, is expected to be valid, so an invalid one is a bug, and throws. Either way, no `Document` holds an invalid name.
