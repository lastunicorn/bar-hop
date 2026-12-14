# UI

The UI interacts with the user, through the mouse, the keyboard, touch and the screen: it turns what the user does into calls to use cases, and shows their outcomes, success or failure.

In ports-and-adapters terms, the UI is a primary (driving) adapter, and the use cases' entry points are the application's primary ports. It is one primary adapter among possibly several (an HTTP API, a command line, a scheduled job, and the tests, which drive the use cases as the UI does), all using the same use cases.

The UI holds what is about the screen alone, its presentation state and logic: which panel is open, the focus and the scroll, the zoom, a field's half-typed text, a dialog waiting for an answer, how a value is formatted for display, animations. Any of it beyond the trivial is kept in plain functions beside the components (presenters, view models), tested without drawing anything. The components are then humble objects, like the [adapters](adapters.md): hard to test, since they need rendering, they are made so thin that there is little left to test, only wiring those functions to the screen ([examples](glossary.md#humble-objects-by-example)).

The UI never calls the domain itself, nor a port or an adapter: what it shows comes from queries, and what it changes goes through commands.

## Business logic in the UI

The UI never holds a business rule, a decision of what is allowed, what changes or what is kept: it is the part hardest to test (it needs rendering, events, timing) and the one most often rewritten, so a rule kept there is the least tested and the first lost.

- **A rule may be repeated as a hint**, for immediate feedback: a field's limits, a disabled button. The use case still applies it, and its outcome wins.
- **Effects** (React's `useEffect`, a component's lifecycle hooks, observers) keep the UI in step with what is outside it: a subscription, a timer, the page. An effect may _start_ a use case (save after a change, load once shown): the effect says when, the use case what. An effect computing state from other state, or carrying out an action's steps, is application logic in the wrong place; React's own guidance agrees, such state being derived while rendering, and an action's steps belonging in its event handler.
- **A flow waiting for the user** keeps the waiting in the UI and the decisions in the use cases (see [Use cases](use-cases.md)).
- **Logic in the UI is fine** for a feature that is only presentation (a theme, an arrangement of panels), a prototype meant to be thrown away, or a screen with no rules. The test: if it deserves a test that draws nothing, it does not belong in a component.
