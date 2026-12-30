# Development roadmap

Phase 1 is complete. Phase 2 is the current scope. Phases 3 through 10 are proposals. Each later phase requires explicit approval and can be revised or split to match course priorities and implementation findings. The roadmap makes no promises about hardware support or delivery dates.

| Phase | Scope | Evidence to look for |
| --- | --- | --- |
| 1 · Project foundation | Three .NET projects, shared settings, metadata CLI, xUnit tests, documentation and CI configuration. | Restore and build the solution, run tests and verify CLI output and exit codes. |
| 2 · Digital logic engine | Evaluate eight ideal gates and generate per-gate tables in Core. Expose these operations through the CLI. | Check all 28 allowed combinations against independent reference rows, reject invalid inputs and verify CLI results. |
| 3 · Electronic component engine | Introduce a small set of documented behavioral models and typed inputs or outputs as needed. | Check units, valid ranges, boundary conditions and a known input/output trace. |
| 4 · Visual circuit editor | Add an Avalonia workspace for placing, connecting and inspecting supported models. | Compare results from a small edited circuit with the same domain evaluation in a test. |
| 5 · Embedded Systems Lab | Explore board I/O, pinouts, PWM, serial data and firmware tool integration. | Demonstrate a documented I/O example for an explicitly selected board or virtual profile. |
| 6 · Robotics Lab | Introduce differential-drive motion, sensors and simple controllers. | Compare straight motion, turning and a repeatable sensor scenario with expected results. |
| 7 · Physical hardware integration | Add optional communication and diagnostics for confirmed devices. | Test transport errors with recorded input first. Require separate approval for live hardware actions. |
| 8 · ROS Studio | Inspect nodes, messages, services, bags, scans and maps through supported ROS tools. | Compare a known recording or sample graph with the output of the selected ROS tools. |
| 9 · Advanced digital engineering | Explore sequential logic, memory, Boolean analysis, Karnaugh maps, Verilog and processor concepts. | Check state transitions, representative expressions and exported behavior against independent references. |
| 10 · Production release | Assess reliability, accessibility, packaging, documentation and supported platforms. | Publish a verified compatibility matrix only after testing. Check that release packages include the [MIT License](../LICENSE) and copyright notice. |

Engineering Toolbox calculations can accompany the phases where they help explain an experiment. See the [lab mapping](robotics-lab.md) for topics that depend on more than one phase.

## Phase 2 boundary

The [digital logic engine](digital-logic.md) accepts explicit LOW and HIGH values. It evaluates one gate independently of prior calls. Wires, multi-gate networks, feedback, clocks, propagation delays, continuous voltages, rendering and hardware integration remain outside this phase.
