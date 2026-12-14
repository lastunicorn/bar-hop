# Errors

- An **expected failure** (not found, invalid input, a conflict, storage full) is part of the outcome of the port or use case where it happens, named in the application's words.
- An **adapter** turns the technology's errors into its port's failures, and throws for none it expected.
- A **use case** decides what each failure means for its action: retry, ignore, or return it.
- The **UI** turns an outcome's failure into a message: a use case returns no text meant for the user, so the wording, and its language, stay in the UI.
- An **unexpected failure** (a bug) is an exception, caught at the top (an error boundary, a global handler) and reported, the user offered a way out (reload, save their work).
