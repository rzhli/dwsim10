# Uncertainty and calibration

*Utilities \> Wastewater Tools \> Uncertainty and Calibration* works on any flowsheet, because it reads and writes object properties by their names:

- the **uncertainty analysis** draws the chosen inputs from uniform, triangular, normal or lognormal distributions by Latin hypercube sampling, solves the flowsheet for each sample, and gives the statistics of the outputs, a histogram, and the standardized regression coefficients with the $R^{2}$ of the linear model (Sin et al. 2011);

- the **parameter estimation** adjusts writable properties to steady-state cases or to a time series of a dynamic run by weighted least squares (Levenberg-Marquardt), and gives the standard errors, the 95 % intervals, the correlation and the collinearity index of Brun et al. (2001).

The set-up and the data are saved in a `.dwcal` file, which opens by itself when it sits next to the flowsheet with the same name. When two parameters correlate strongly (as the autotrophic growth and decay rates do from effluent data), their single-parameter intervals understate the uncertainty, and the collinearity index says so.

