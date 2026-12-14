# When it pays, and when not

The parts cost files, types, and a hop between them to follow one action. The cost is small in a functional style (a function and a type) and larger in a class-based one (a class, an interface, a DTO, a registration), so:

- no interface with one implementation and no fake;
- no DTO identical to an entity, but at a process boundary;
- no layer a feature has nothing for (a feature without rules needs no domain module).

It pays most in an application whose rules outlive its technologies, with many integrations, several clients or a long life; least in a prototype, a script, or an application without rules of its own (a thin screen over a database whose rules are its schema). There, a lighter version is a documented adjustment, not a failure of the architecture.
