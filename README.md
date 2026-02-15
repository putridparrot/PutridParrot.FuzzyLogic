# PutridParrot.FuzzyLogic

Fuzzy logic is a way of definitng the "degrees of truth" of something, as opposed to binary logic where something is either true or false. We use the range [0, 1] of decimal numbers to represent that degree of truth - just like probability a 0 means something is absolutely not true and 1 means it's absolutely true, values in between represent the degree of that truth. 

For example a 0.8 suggests something is mostly true.

## Concepts

The canonical example of fuzzy logic is something like a thermostat system. Where the thermostat is  set to automatically change based upon some natural language concepts that as COLD, WARM and HOT. In other words if the temperature is COLD then we would expect the thermostat to tell the boiler to start heating our house. If it's WARM then maybe the heaters drop in temperature, if it's HOT maybe the boiler is turned off. 

The words COLD, WARM and HOT mean different things to different people depending on their view of what COLD is etc.

* Fuzzy variables are the inputs and outputs of our fuzzy system, so for example temperature, risk etc. are our variables. These are then associated with one or more fuzzy sets.
* Fuzzy sets define a liguistic value to a fuzzy variable using membership functions. For example a temperature may have the sets Cold, Warm and Hot.
* Fuzzy rules are used as the IF..THEN statements, for example IF temperature is Hot AND humidity is High THEN fan speed is fast

How this fits together into a fuzzy controller is

* Fuzzification takes place, we take "crips" intputs, such as temperaturs is 28 degrees C and humity is 70% and these get converted to fuzzy values, maybe in this instance Temperature is 0.7 Warm and 0.3 Hot along with Humidity being 0.8 High
* Fuzzy rules are evaluated using the degrees of membership, i.e. Rule IF temperator is Hot AND humidity is Hight THEN fan speed is FAST and firing strength min (0.3, 0.8) gives is a 0.3 value
* Aggregation is the process of combining rules that affect the same output (fan speed) to form an output set
* Defuzzification takes the fuzzy output, for example fan speed 0.3 Fast, 0.6 Medium and converting back to a crisp value, for example 75% fan speed.