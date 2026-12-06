# Dynamic mode

Every wastewater block runs in the dynamic mode of DWSIM. A steady-state solve clears the dynamic state, so a dynamic run starts from the last steady solution. Each step holds the inlet and takes a TR-BDF2 step of length $h$: a trapezoidal stage to $t_{n}+\gamma h$ and a BDF2 stage through $t_{n}$, $t_{n}+\gamma h$ and $t_{n+1}$,


\[
\begin{align}
y_{\gamma}-\frac{\gamma h}{2}f\left(y_{\gamma}\right) & =y_{n}+\frac{\gamma h}{2}f\left(y_{n}\right),\\
y_{n+1}-\frac{1-\gamma}{2-\gamma}\,h\,f\left(y_{n+1}\right) & =\frac{y_{\gamma}-\left(1-\gamma\right)^{2}y_{n}}{\gamma\left(2-\gamma\right)},
\end{align}
\]


with $\gamma=2-\sqrt{2}$, so that both stages have the same factor $\gamma h/2$ and share the Newton matrix. The method is second order and L-stable, and it doesn’t use any state before the step, so an inlet that changes at every step, as a measured influent does, doesn’t reduce its order. When Newton fails on the whole step, the block covers it with substeps that start small and double. The Activated Sludge Bioreactor and the Secondary Clarifier integrate the tanks and the clarifier layers; in the clarifier, ten layers also carry each soluble fraction with the bulk flows, as in BSM1, so the solubles of the effluent and of the return sludge are delayed and mixed. The Sludge Digester and the kinetic UASB integrate ADM1. The Equalization Tank holds a liquid volume and the mass of each compound: with an overflow outlet it stays full, and with a pumped outlet its level follows the inflow less the outflow. The Primary Clarifier, the Stabilization Pond, the API separator, the Chlorine Contact and the empirical UASB lag their outlets by the residence time of their volume,


\[
C_{n+1}=\frac{C_{n}+\left(\Delta t/\tau\right)C_{ss}}{1+\Delta t/\tau},
\]


and the other blocks follow their inlet at every step.

