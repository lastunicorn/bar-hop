# Testing

| Part      | How                                                                           | How many                     |
| --------- | ----------------------------------------------------------------------------- | ---------------------------- |
| Domain    | Unit tests; property tests for calculations                                   | Most                         |
| Use cases | With fake ports: the outcome, and what the ports were asked                   | One per path of each         |
| Adapters  | Contract tests with the real technology, the same suite run against the fake  | One suite per port           |
| UI        | Its presentation logic as unit tests; its components for their structure only | Few                          |
| The whole | End-to-end, through the real UI and adapters                                  | A handful, on the main paths |
