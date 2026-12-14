# PutridParrot.FuzzyLogic

[![CI](https://github.com/putridparrot/PutridParrot.FuzzyLogic/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/putridparrot/PutridParrot.FuzzyLogic/actions/workflows/ci.yml)

Fuzzy logic is a way of defining the "degrees of truth" of something, as opposed to binary logic where something is either true or false. We use the range [0, 1] of decimal numbers to represent that degree of truth - just like probability a 0 means something is absolutely not true and 1 means it's absolutely true, values in between represent the degree of that truth. 

For example a 0.8 suggests something is mostly true.

## Concepts

The canonical example of fuzzy logic is something like a thermostat system. Where the thermostat is set to automatically change based upon some natural language concepts such as COLD, WARM and HOT. In other words if the temperature is COLD then we would expect the thermostat to tell the boiler to start heating our house. If it's WARM then maybe the heaters drop in temperature, if it's HOT maybe the boiler is turned off. 

The words COLD, WARM and HOT mean different things to different people depending on their view of what COLD is etc.

* Fuzzy variables are the inputs and outputs of our fuzzy system, so for example temperature, risk etc. are our variables. These are then associated with one or more fuzzy sets.
* Fuzzy sets define a linguistic value of a fuzzy variable using membership functions. For example a temperature may have the sets Cold, Warm and Hot.
* Fuzzy rules are used as the IF..THEN statements, for example IF temperature is Hot AND humidity is High THEN fan speed is Fast

How this fits together into a fuzzy controller is

* Fuzzification takes place, we take "crisp" inputs, such as temperature is 28 degrees C and humidity is 70% and these get converted to fuzzy values, maybe in this instance Temperature is 0.7 Warm and 0.3 Hot along with Humidity being 0.8 High
* Fuzzy rules are evaluated using the degrees of membership, i.e. the rule IF temperature is Hot AND humidity is High THEN fan speed is Fast has a firing strength of min(0.3, 0.8) = 0.3
* Aggregation is the process of combining rules that affect the same output (fan speed) to form an output set
* Defuzzification takes the fuzzy output, for example fan speed 0.3 Fast, 0.6 Medium and converts it back to a crisp value, for example 75% fan speed.

## Usage

```csharp
using PutridParrot.FuzzyLogic;
using PutridParrot.FuzzyLogic.Functions;

var temperature = new FuzzyVariable("Temperature")
    .Add("Cold", new LeftShoulderFunction(5, 15))      // 1 at or below 5, 0 from 15
    .Add("Warm", new TriangularFunction(10, 20, 30))
    .Add("Hot", new RightShoulderFunction(25, 35));    // 0 at or below 25, 1 from 35

var humidity = new FuzzyVariable("Humidity")
    .Add("Low", new LeftShoulderFunction(30, 60))
    .Add("High", new RightShoulderFunction(50, 80));

// Output variables are sampled across their range when defuzzifying. Give the range
// explicitly, or leave it out to infer it from the sets' bounds
var fanSpeed = new FuzzyVariable("FanSpeed", 0, 100)
    .Add("Slow", new LeftShoulderFunction(20, 50))
    .Add("Medium", new TriangularFunction(30, 50, 70))
    .Add("Fast", new RightShoulderFunction(50, 80));

var engine = new FuzzyInferenceEngine()
    .AddInputVariable(temperature)
    .AddInputVariable(humidity)
    .AddOutputVariable(fanSpeed)
    .AddRule(FuzzyRule.If(temperature.Is("Cold")).Then(fanSpeed.Is("Slow")))
    .AddRule(FuzzyRule.If(temperature.Is("Warm") & !humidity.Is("High")).Then(fanSpeed.Is("Medium")))
    .AddRule(FuzzyRule.If(temperature.Is("Hot") | humidity.Is("High")).Then(fanSpeed.Is("Fast")))
    .AddRule(FuzzyRule.If(temperature.Is("Warm") & humidity.Is("High")).Then(fanSpeed.Is("Fast"), weight: 0.5));

var result = engine.Infer(new Dictionary<string, double>
{
    ["Temperature"] = 28,
    ["Humidity"] = 70
});

Console.WriteLine(result["FanSpeed"]);
```

### Membership functions

| Function | Shape |
| --- | --- |
| `TriangularFunction(a, b, c)` | 0 at a, 1 at b, 0 at c (a == b or b == c gives a vertical edge) |
| `TrapezoidalFunction(a, b, c, d)` | 0 at a, 1 from b to c, 0 at d |
| `GaussianFunction(sigma, center)` | bell curve, 1 at center |
| `LeftShoulderFunction(a, b)` | 1 at or below a, falls to 0 at b |
| `RightShoulderFunction(a, b)` | 0 at or below a, rises to 1 at b |

Triangular, trapezoidal and Gaussian functions are 0 outside their bounds, so use the shoulder functions for the lowest and highest sets of a variable if values beyond the expected domain should still be members.

Implement `IMembershipFunction` for your own shapes. Override `Bounds` if you want output variable ranges to be inferred from it.

### Rules

Conditions are created with `variable.Is("Set")` and combined with `&` (AND), `|` (OR) and `!` (NOT), or the `And`, `Or` and `Not` methods. A rule may also have a weight in [0, 1] which scales its firing strength.

The simple `new FuzzyRule("Cold", "Slow")` form is still supported for single input systems. It resolves the variables by set name, so the engine throws if a set name exists in more than one variable.

### Engine options

| Property | Default | Options |
| --- | --- | --- |
| `AndOperator` | `FuzzyOperators.And_Min` | any `FuzzyOperator`, e.g. `And_Product` |
| `OrOperator` | `FuzzyOperators.Or_Max` | any `FuzzyOperator`, e.g. `Or_Probabilistic` |
| `Implication` | `Minimum` (clip) | `Product` (scale) |
| `Aggregation` | `Max` | `Sum`, `ProbabilisticSum` |
| `DefuzzificationMethod` | `Centroid` | `Bisector`, `MeanOfMaximum`, `SmallestOfMaximum`, `LargestOfMaximum` |
| `Resolution` | 100 | number of sample intervals across an output's range |

Every registered input variable must be given a value. If no rule fires for an output, the engine returns the output variable's `DefaultValue`, or the midpoint of its range if none is set.
