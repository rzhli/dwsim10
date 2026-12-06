# Paquete de propiedades Licores kraft

El paquete se basa en la base de coeficientes de actividad de DWSIM, como Sugar Solutions. Los sólidos disueltos de un licor se agrupan por su contenido de sólidos secos.

#### Funciones de los compuestos {#funciones-de-los-compuestos-.unnumbered}

- **Agua**.

- **Sólidos disueltos:** las sales de la base de datos de electrolitos, los pseudocompuestos *Pulp* y *Sugar*, y cualquier compuesto que hierva por encima de 800 K. No precipitan, por lo que permanecen en el licor o en el fundido (smelt).

- **Sólidos:** la madera, la pulpa y la cal, y las sales de calcio del lodo de cal. Son sólidos forzados.

- **Compuestos volátiles:** todo lo demás (metanol, los gases de azufre reducido, el aire y los gases de combustión), con NRTL entre sí y con el agua.

#### Actividad del agua y elevación del punto de ebullición {#actividad-del-agua-y-elevación-del-punto-de-ebullición-.unnumbered}

El contenido de sólidos secos $S$ es la masa de los sólidos disueltos sobre el agua y los sólidos disueltos del líquido. La actividad del agua es la que sitúa el punto de ebullición normal del licor en la elevación del punto de ebullición atmosférica de la correlación, y se traslada a otras temperaturas con la entalpía de exceso parcial del agua (Gibbs-Helmholtz):



\[
\ln a_{w}(T)=\ln\frac{101325}{P^{sat}_{w}(T_{b})}+\frac{\bar{h}^{E}_{w}}{R}\left(\frac{1}{T}-\frac{1}{T_{b}}\right),\qquad T_{b}=373.124+\Delta T_{b}(S)
\]


Hay dos correlaciones disponibles para la elevación del punto de ebullición. **Eucalipto** (*Eucalyptus*), la opción por defecto, es la correlación de Ferreira et al. \[9\] para licor de E. globulus hasta 72 % de sólidos, con $X=S/(1-S)$:



\[
\Delta T_{b}=7.454\,X\quad(S<0.43),\qquad\Delta T_{b}=3.231+3.148\,X\quad(S\geq0.43)
\]


**Generic** es $\Delta T_{b}=BPR_{50}\cdot9.1\,S/(8.1-7.1\,S)$ \[10\], con $BPR_{50}=7.5$ K por defecto.

#### Entalpía y otras propiedades {#entalpía-y-otras-propiedades-.unnumbered}

- **Capacidad calorífica y entalpía:** la forma del informe IR3 de Fricke et al. \[8\], ajustada a las 32 entalpías de su Tabla 2 (10 a 80 % de sólidos, 45 a 120 °C, rms 0.52 kJ/kg), con $t$ en °C y $x$ la fracción másica de sólidos:


\[
c_{p}=c_{p,w}(1-x)+(1.5420+0.009850\,t)\,x+(2.5611-0.047927\,t)(1-x)\,x^{2.5638}
\]


  El calor de dilución hasta dilución infinita a 80 °C es $Q(x)=222.23\,x-84.29\,x^{2}+43.34\,x^{3}$ kJ/kg de sólidos, y la entalpía de exceso del licor es $x\,(Q(x)-Q(1))$ a 80 °C más la capacidad calorífica de exceso integrada desde 80 °C.

- **Densidad:** $\rho_{25}=997+649\,S$ (Frederick) hasta 60 % de sólidos, y un segundo tramo ajustado a Karlsson et al. \[11\] por encima de ese valor, con el factor de temperatura de Frederick.

- **Viscosidad:** $\ln(\mu/\mu_{w})=(6.6359\,S-14.8325\,S^{2}+25.5113\,S^{3})\left(1+1.3625\,(373.15/T-1)\right)$, ajustada a Karlsson et al. \[11\] y Clay \[10\]. La viscosidad del licor negro varía mucho de una planta a otra, por lo que el paquete tiene un factor de viscosidad para reproducir un licor medido.

- **Conductividad térmica y tensión superficial:** Clay \[10\] y Ferreira et al.

Los ajustes del paquete (correlación de elevación del punto de ebullición, $BPR_{50}$ y el factor de viscosidad) se editan en la ventana Análisis de corrientes de pulpa (*Pulp Stream Analysis*).

#### Qué esperar {#qué-esperar-2-.unnumbered}







| Magnitud | Paquete | Referencia |
|:---|:--:|:--:|
| Elevación del punto de ebullición a 1 atm, 15 a 72 % de sólidos | dentro de 0.02 K | \[9\] |
| Elevación del punto de ebullición, tabla genérica | dentro de 0.04 K | \[10\] |
| Densidad, 44 a 85 % de sólidos, 110 a 175 °C | dentro de 1.4 % | \[11\] |
| Capacidad calorífica a 50 y 65 % de sólidos, 104 °C | dentro de 1.3 y 3.2 % | IFRF |
| Aumento de entalpía de 80 a 100 °C, 20 a 80 % de sólidos | dentro de 0.4 kJ/kg | \[8\] |



