# Modules: features across, layers inside

The parts above are layers. In an application with several features, group by feature first and by layer inside each, so that a feature can be understood, changed, replaced or removed as one unit:

```
documents/   domain/  useCases/  ports/  adapters/  ui/
billing/     domain/  useCases/  ports/  adapters/  ui/
shared/      what several features use: generic values (dates, money), the clock's port…
```

The other features reach one only through its entry point (its public use cases and their DTOs), never its insides; what several share moves down into a shared module, which knows none of them. A small application may keep the layers alone, and split by feature once a layer holds several unrelated things.
