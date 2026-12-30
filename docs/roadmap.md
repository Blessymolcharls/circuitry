# Development roadmap

Phase 1 is the current scope. Each later phase requires explicit approval. The milestones below are proposals that can be revised or split to match course priorities and implementation findings. They do not promise hardware support or delivery dates.

| Phase | Proposed outcome | Evidence to look for |
| --- | --- | --- |
| 1 · Project foundation | Three .NET projects, shared settings, metadata CLI, xUnit tests, documentation and CI configuration. | Restore and build the solution, run tests and verify CLI output and exit codes. |
| 2 · Digital logic engine | Begin with two-state combinational operations independent of any UI. | Check each allowed input combination against an independently written truth table. |
| 3 · Electronic component engine | Introduce a small set of documented behavioral models and typed inputs or outputs as needed. | Check units, valid ranges, boundary conditions and a known input/output trace. |
| 4 · Visual circuit editor | Add an Avalonia workspace for placing, connecting and inspecting supported models. | Compare results from a small edited circuit with the same domain evaluation in a test. |
| 5 · Embedded Systems Lab | Explore board I/O, pinouts, PWM, serial data and firmware tool integration. | Demonstrate a documented I/O example for an explicitly selected board or virtual profile. |
| 6 · Robotics Lab | Introduce differential-drive motion, sensors and simple controllers. | Compare straight motion, turning and a repeatable sensor scenario with expected results. |
| 7 · Physical hardware integration | Add optional communication and diagnostics for confirmed devices. | Test transport errors with recorded input first. Require separate approval for live hardware actions. |
| 8 · ROS Studio | Inspect nodes, messages, services, bags, scans and maps through supported ROS tools. | Compare a known recording or sample graph with the output of the selected ROS tools. |
| 9 · Advanced digital engineering | Explore sequential logic, memory, Boolean analysis, Karnaugh maps, Verilog and processor concepts. | Check state transitions, representative expressions and exported behavior against independent references. |
| 10 · Production release | Assess reliability, accessibility, packaging, documentation and supported platforms. | Publish a verified compatibility matrix only after testing. Check that release packages include the [MIT License](../LICENSE) and copyright notice. |

Engineering Toolbox calculations can accompany the phases where they help explain an experiment. See the [lab mapping](robotics-lab.md) for topics that depend on more than one phase.

## Recommended first increment of Phase 2

Start with the smallest two-state operations, such as NOT, AND and OR, and exhaustive xUnit truth tables. Decide how to represent low and high and document whether unknown or disconnected inputs are excluded. Keep the initial evaluation deterministic. Defer network wiring, feedback, clocks, delays, continuous voltages, rendering and hardware integration until separately scoped.

No Phase 2 code is included in the foundation.
