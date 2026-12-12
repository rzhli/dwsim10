# Urea Stripper

The reactor effluent enters at the top and the stripping gas (CO<sub>2</sub>) at the bottom of counter-current equilibrium stages (8 by default). The block takes the K values of each stage from the package and solves the stages by one of two methods:

- **Sum-rates:** the method of Burningham and Otto \[7\] for the HP stripper, whose stages carry much gas and wide-boiling components;

- **Bubble point:** the method of Wang and Henke \[8\] for a dilute, narrow-boiling column such as the process condensate desorber.

The heat comes from the steam rate per tonne of urea and the steam pressure, or from an energy stream. The heat can be shared equally among the stages, put on the bottom stage, or shared by the temperature difference to the steam: then a stage gets its full share while it is 10 K or more below the steam, and less as it approaches the steam temperature, as in a falling film. The tube area comes from the duty, an overall coefficient and the temperature difference to the steam.

**Check:** On the stripper of US 4,321,410 with 0.72 t of steam per t of urea, the stripped solution keeps 7.2 t/d of NH<sub>3</sub> and 8.7 t/d of CO<sub>2</sub> against 11.5 and 7.5 t/d, and the bottom runs at 209 °C against 190 °C. Equilibrium stages strip NH<sub>3</sub> more than the real falling film does.

