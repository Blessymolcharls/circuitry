# Digital logic lab notes · Phase 2

## Start with a prediction

Imagine two switches connected to inputs A and B. You want an indicator Y to be HIGH when the switches disagree. Which inputs should light the indicator? Write down your predictions for 00, 01, 10 and 11, then compare them with the output.

```sh
dotnet run --project src/Circuitry.CLI -- truth-table XOR
```

```text
Truth table: XOR

A  B  Y
0  0  0
0  1  1
1  0  1
1  1  0
```

XOR answers that question. OR would also give HIGH for 11. This distinction matters when interpreting two digital readings, such as two already-classified line sensor values. You supply the bits. The program has no model of the sensors, wiring, indicator or robot.

## The two-state model

| Signal | Bit accepted by the CLI | C# Boolean |
| --- | --- | --- |
| `Signal.Low` (LOW) | `0` | `false` |
| `Signal.High` (HIGH) | `1` | `true` |

A gate is a Boolean function. In combinational logic the current inputs determine the output. Repeating an evaluation gives the same answer regardless of previous evaluations. A pin is a named terminal with a direction. Input values are supplied in pin order. All eight gates have one output, Y.

Logical levels have no specific voltage here. A physical circuit needs defined voltage thresholds, loading and timing limits. This engine models no current, resistance, power or propagation delay. Floating inputs, undefined values and high impedance are unsupported. Leaving a pin out is an error. It does not assign LOW.

### Boolean algebra in one table

Read each output sequence from left to right. For inputs A and B the order is **00, 01, 10, 11**. For input A alone it is **0, 1**.

| Gate | Inputs | Expression | When Y is HIGH | Output sequence |
| --- | --- | --- | --- | --- |
| AND | A, B | Y = A AND B | Both are HIGH | 0 0 0 1 |
| OR | A, B | Y = A OR B | At least one is HIGH | 0 1 1 1 |
| NOT | A | Y = NOT A | A is LOW | 1 0 |
| NAND | A, B | Y = NOT (A AND B) | At least one is LOW | 1 1 1 0 |
| NOR | A, B | Y = NOT (A OR B) | Both are LOW | 1 0 0 0 |
| XOR | A, B | Y = A XOR B | The inputs differ | 0 1 1 0 |
| XNOR | A, B | Y = NOT (A XOR B) | The inputs match | 1 0 0 1 |
| BUFFER | A | Y = A | A is HIGH | 0 1 |

NOT complements a bit. Complementing the result of AND, OR or XOR gives NAND, NOR or XNOR respectively. BUFFER preserves the logical value. This model makes no claims about how much electrical load a real buffer can drive.

## Using the public Core API

The following example assumes a C# project that references `Circuitry.Core`. It requires no console, GUI or device access.

```csharp
using Circuitry.Core.DigitalLogic;

var gate = LogicGates.Get(GateType.Xor);
var a = SignalConversions.FromBoolean(true);
var y = LogicGates.Evaluate(gate.Type, a, Signal.Low);
bool different = y.ToBoolean(); // true

var rows = TruthTable.Generate(gate.Type);
var third = rows[2]; // Inputs [High, Low], Output High
```

| Source | Public behavior |
| --- | --- |
| [Signal.cs](../src/Circuitry.Core/DigitalLogic/Signal.cs) | `Signal` and its checked Boolean conversions. |
| [GateType.cs](../src/Circuitry.Core/DigitalLogic/GateType.cs) | Names the eight operations. |
| [GateDefinition.cs](../src/Circuitry.Core/DigitalLogic/GateDefinition.cs) | Each definition provides `Type`, `DisplayName`, `Description`, `Expression`, `InputCount`, `OutputCount`, `InputPins` and `OutputPins`. Each `GatePin` has a name and a `PinDirection`. |
| [LogicGates.cs](../src/Circuitry.Core/DigitalLogic/LogicGates.cs) | `All` lists definitions, `Get` looks one up by type and `Evaluate` computes one `Signal`. |
| [TruthTable.cs](../src/Circuitry.Core/DigitalLogic/TruthTable.cs) | `Generate` returns immutable rows. Each `TruthTableRow` exposes ordered `Inputs` and one `Output`. |

### Input errors

Core throws `ArgumentOutOfRangeException` for undefined gate or signal values, `ArgumentException` for a wrong input count and `ArgumentNullException` for a null array. The CLI validates text and counts before calling the evaluator. For an ordinary input error it writes a hint to standard error, leaves standard output empty and returns `2`. A successful command returns `0`.

An important edge case is `evaluate AND 0 2`. In C#, `false && expression` can skip the expression. If B were converted only inside that expression, an invalid value could pass unnoticed. The evaluator converts every supplied input before applying the gate operation.

## How a truth table is generated

For **n** binary pins there are **2ⁿ** combinations. The generator counts from zero through **2ⁿ − 1** and treats the first pin as the most significant bit. It reads each bit with a mask and asks `LogicGates.Evaluate` for the output.

For two pins, row index 2 is binary 10. The mask 10 selects A, while 01 selects B. This gives A = HIGH and B = LOW. The generator copies these inputs into an immutable row before reusing its working array. Otherwise changing the working array could accidentally change earlier rows.

There are two unary and six binary gates. That gives **2 × 2 + 6 × 4 = 28** input combinations across the catalog. [GateTests.cs](../tests/Circuitry.Core.Tests/DigitalLogic/GateTests.cs) specifies all 28 expected results directly. A test that generated its expected answers with the evaluator could repeat the same mistake as the implementation.

## C# learning path

### Beginner

- A [Boolean](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool) holds true or false. An [enumeration](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/enum) gives related values names. `GateType.And` and `Signal.High` belong to different types, so the compiler can catch a mix-up.
- [Boolean operators](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/boolean-logical-operators) combine or invert values. Look for `&&`, `||`, `!` and `^` in the evaluator. Equality implements XNOR for two bits.
- A [class](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/classes) describes objects. A `GateDefinition` object exposes properties such as `InputCount`. A method performs work. `Evaluate` is static, so callers do not need to create an evaluator instance.

### Intermediate

- A [switch expression](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression) selects a result for a gate type. Casting an integer to an enum can still create an unnamed value. Validation and [exceptions](https://learn.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions) keep these mistakes visible.
- A `params` argument lets callers pass individual signals or an array. Collections preserve pin order. [Bitwise operators and shifts](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators) turn a row number into a sequence of signals.
- In [xUnit testing](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit), a fact checks one case. A theory runs once for each supplied example. `MemberData` connects a theory to the reference rows and `InlineData` supplies short test cases directly.

### Advanced

- [Immutable arrays](https://learn.microsoft.com/en-us/dotnet/api/system.collections.immutable.immutablearray-1?view=net-10.0) protect shared gate definitions and result rows. Their elements here are enum values or objects with read-only properties. This prevents a caller from changing a catalog entry or a prior result through a collection.
- Separation of responsibilities lets tests call Core without a terminal. The CLI chooses how to spell a bit and display pins. Core owns their meaning. An eventual editor could use the same typed results.
- The [architecture guide](architecture.md) discusses what connected gates would require, including instance identity, wiring validation, evaluation order and policies for feedback. Phase 2 has no network, clock or stored state.

## Independent practice

1. Cover the output column of the NAND table. Predict every row, then check your predictions with the CLI.
2. Write a short C# practice method that accepts a `Signal` and returns the text LOW or HIGH. Decide how it should respond to an invalid cast.
3. In a practice copy, use `LogicGates.All` to list only the gates with one input. Read the pin names from metadata.
4. Add a parameterized test in a practice copy for one pair of complementary gates. Explain why this property alone cannot establish that both gates are correct.
5. Choose one two-input gate. Compute the pin masks on paper for each row index and check the resulting input sequence against the printed table.
6. Sketch a hypothetical pair of digital line sensors. Decide what HIGH means for each, choose a gate to answer a question about their readings and identify one physical effect the gate model leaves out.
