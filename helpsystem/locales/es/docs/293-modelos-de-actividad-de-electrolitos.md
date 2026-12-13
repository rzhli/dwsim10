# Modelos de actividad de electrolitos

Los modelos de electrolitos agregan una contribución electrostática y, en la práctica, se acoplan a un equilibrio de especiación química que también se resuelve por iteración de Newton. Las derivadas analíticas de los coeficientes de actividad sirven a dos consumidores. El primero es ese solver de especiación, que recibe un jacobiano exacto en lugar de una reconstrucción por diferencias finitas de todo el modelo en cada iteración. El segundo es el propio paquete de propiedades: las derivadas de los coeficientes de actividad se ensamblan en derivadas de los valores K, que es lo que necesita el solver riguroso de columnas, y se describen en la última subsección a continuación.

#### UNIQUAC extendido {#uniquac-extendido}

El coeficiente de actividad está formado por los términos combinatorio y residual de UNIQUAC (como arriba) más un término electrostático de Debye-Huckel. El término residual usa $\psi_{ji}=\exp\!\big[-(u_{ji}-u_{ii})/T\big]$ con $u_{ij}(T)=u_{ij}^{0}+u_{ij}^{T}(T-298.15)$ , por lo que, si se escribe $\Delta u_{ji}=u_{ji}-u_{ii}$ y $\Delta u_{ji}^{T}=u_{ji}^{T}-u_{ii}^{T}$ ,



<a id="eq:d-exu-dpsidt"></a>

\[
\frac{\partial\psi_{ji}}{\partial T}=\psi_{ji}\!\left(-\frac{\Delta u_{ji}^{T}}{T}+\frac{\Delta u_{ji}}{T^{2}}\right)\tag{1}
\]


que alimenta la derivada con respecto a la temperatura del término residual de UNIQUAC dada arriba. El término de Debye-Huckel es lineal en el parámetro $A(T)$ , por lo que $\ln\gamma_{i}^{\mathrm{DH}}=A(T)f_{i}(I_{x})$ y $\partial\ln\gamma_{i}^{\mathrm{DH}}/\partial T=(A'(T)/A(T))\ln\gamma_{i}^{\mathrm{DH}}$ . Aquí $I_{x}=\tfrac{1}{2}\sum_{k}m_{k}z_{k}^{2}$ es la fuerza iónica basada en la molalidad, $m_{k}=x_{k}/(x_{w}M_{w})$ , y, con $s=\sqrt{I_{x}}$ , $b=1.5$ , $\beta=1+bs$ , las partes del agua y de los iones son $f_{w}=\tfrac{2M_{w}}{b^{3}}(1+bs-1/\beta-2\ln\beta)$ y $f_{i}=-z_{i}^{2}s/\beta$ . La derivada con respecto a la composición entra a través de $s$ :



<a id="eq:d-exu-dx"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{w}^{\mathrm{DH}}}{\partial x_{k}} & =\frac{2AM_{w}s^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}},\qquad\frac{\partial\ln\gamma_{i}^{\mathrm{DH}}}{\partial x_{k}}=-\frac{Az_{i}^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}}\\
\frac{\partial s}{\partial x_{k}} & =\frac{1}{2s}\frac{\partial I_{x}}{\partial x_{k}},\qquad\frac{\partial I_{x}}{\partial x_{k}}=\frac{z_{k}^{2}}{2M_{w}x_{w}}-\frac{I_{x}\delta_{wk}}{x_{w}}
\end{aligned}\tag{2}
\]


La referencia de los iones a dilución infinita es constante en la composición; su parte residual depende de la temperatura, y su derivada con respecto a la temperatura se resta en el caso de los iones.

#### NRTL de electrolitos (eNRTL) {#nrtl-de-electrolitos-enrtl}

El coeficiente de actividad eNRTL es la suma de un término de largo alcance de Pitzer-Debye-Huckel y un término de corto alcance de composición local. Sus parámetros de interacción son independientes de la temperatura, por lo que la única dependencia de la temperatura es la constante de Debye-Huckel $A_{\varphi}(T)\propto T^{-3/2}$ . Como el término de largo alcance es lineal en $A_{\varphi}$ , la derivada con respecto a la temperatura es exacta:



<a id="eq:d-enr-dt"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial T}=-\frac{3}{2T}\,\ln\gamma_{i}^{\mathrm{LR}}\tag{3}
\]


La derivada del término de largo alcance con respecto a la composición tiene forma cerrada a través de la fuerza iónica en fracción molar $I_{x}=\tfrac{1}{2}\sum_{k}x_{k}z_{k}^{2}$ (por lo que $\partial I_{x}/\partial x_{k}=\tfrac{1}{2}z_{k}^{2}$ ): con $s=\sqrt{I_{x}}$ , $\rho=14.9$ , $\beta=1+\rho s$ y el prefactor $P=(1000/M_{s})^{1/2}A_{\varphi}$ , las derivadas para los iones y el solvente son



<a id="eq:d-enr-lr"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{i}^{\mathrm{LR}}}{\partial x_{k}} & =-P\!\left[\frac{2z_{i}^{2}}{\beta}+\frac{(z_{i}^{2}-6I_{x})\beta-(z_{i}^{2}s-2I_{x}s)\rho}{\beta^{2}}\right]\!\frac{\partial s}{\partial x_{k}}\\
\frac{\partial\ln\gamma_{m}^{\mathrm{LR}}}{\partial x_{k}} & =(1000/M_{s})^{1/2}\,2A_{\varphi}M_{s}\frac{s^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}}
\end{aligned}\tag{4}
\]


El término de corto alcance de múltiples pares es una función explícita de la composición construida solo con sumas, productos, cocientes y exponenciales; su derivada con respecto a la composición se obtiene exactamente, con precisión de máquina, por diferenciación automática en modo directo de la misma expresión, lo que evita una derivación manual propensa a errores.

#### De los coeficientes de actividad a los valores K

Las dos subsecciones anteriores dan $\partial\ln\gamma_{i}/\partial T$ y $\partial\ln\gamma_{i}/\partial n_{j}$ para los propios modelos. Para llegar a los valores K se necesita la expresión que el paquete evalúa realmente a su alrededor, que está definida por partes: un electrolito acuoso contiene especies iónicas, solutos por encima de su temperatura crítica y componentes condensables ordinarios, y cada uno toma una forma diferente. Si se escribe $m_{i}$ para la molalidad de la especie $i$ y $w$ para la masa de solvente por mol de mezcla,



<a id="eq:d-elec-phi"></a>

\[
\varphi_{i}^{L}=\begin{cases}
m_{i}\,\gamma_{i} & \text{ions and salts}\\
K_{H,i}(T)/P & \text{supercritical solutes}\\
\gamma_{i}\,P_{i}^{\mathrm{sat}}(T)/P & \text{condensable components}
\end{cases}\tag{5}
\]


Cada rama se deriva según sus propios términos. La molalidad no depende de la temperatura, por lo que, para un ion, $\partial\ln\varphi_{i}/\partial T=\partial\ln\gamma_{i}/\partial T$ . Para un componente condensable también contribuye la presión de vapor, lo que da $\partial\ln\gamma_{i}/\partial T+\partial\ln P_{i}^{\mathrm{sat}}/\partial T$ . La rama supercrítica no depende en absoluto de la composición. El dióxido de carbono y el sulfuro de hidrógeno son la excepción que vale la pena mencionar: sus constantes de Henry se dan mediante correlaciones explícitas de la forma $\exp\!\left(a-b/T-c\ln T+eT\right)$ , cuya derivada logarítmica $b/T^{2}-c/T+e$ es exacta. Las demás constantes de Henry y las presiones de vapor provienen de cualquiera de una docena de correlaciones por compuesto y se derivan por diferencias centrales en la temperatura; como cada una es una sola función suave de una variable, esto es prácticamente exacto y no es lo mismo que derivar por diferencias un valor K completo.

La derivada con respecto a la composición sigue la misma división. Solo la rama iónica contiene composición fuera del coeficiente de actividad, a través de la molalidad $m_{i}=x_{i}/w$ con $w=\sum_{k\in\mathrm{solv}}x_{k}M_{k}$ . En la base de moles totales que usan los solvers, los dos términos unitarios de $\partial\ln x_{i}/\partial n_{j}$ y $\partial\ln w/\partial n_{j}$ se cancelan y dejan



<a id="eq:d-elec-dlnm"></a>

\[
\frac{\partial\ln m_{i}}{\partial n_{j}}=\frac{\delta_{ij}}{x_{i}}-\begin{cases}
M_{j}/w & j\in\mathrm{solv}\\
0 & \text{otherwise}
\end{cases}\tag{6}
\]


La fase vapor es ideal por defecto, y en ese caso sus coeficientes de fugacidad son constantes y desaparecen; con la opción de gas real, la fase vapor es Peng-Robinson y reutiliza la forma cerrada de la primera sección. Las derivadas de los valores K se obtienen entonces de las relaciones generales de la sección Alcance y notación.

Un punto práctico se aplica a cualquier modelo de actividad al que se llegue de esta manera. La derivada y el valor deben evaluarse en la misma composición. Parece trivial, y es la forma más común de que una forma cerrada correcta en todo lo demás falle: si un modelo renormaliza la composición que recibe y se llama desde la mitad de una rutina de derivadas que ya había leído la composición sin normalizar, devolverá un valor en una base y una derivada en otra. La discrepancia es lo bastante pequeña para pasar una verificación superficial y lo bastante grande para estropear una dirección de Newton.

