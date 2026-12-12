# Pulido y desinfección

El **Filtro terciario** (*Tertiary Filter*) lleva los TSS a un valor fijado (menos de 5 mg/L para un filtro granular bien operado) y con ellos la COD y el P particulados, y devuelve los sólidos capturados en una fracción fijada del flujo como agua de retrolavado. El **Contacto con cloro** (*Chlorine Contact*) da la inactivación de coliformes con el modelo de Collins-Selleck,


\[
\frac{N}{N_{0}}=\left(\frac{Ct}{b}\right)^{-n}\ \mathrm{for}\ Ct>b,
\]


con $b=4$ mg min/L y $n=2.8$ de forma predeterminada, la dosis de punto de quiebre para el amoníaco (7.59 mg $\ce{Cl2}$/mg N) y el bisulfito para la decloración. Para el cloro libre, las mediciones de Kesar y Bhatti (2022) se ajustan con $b\approx0.5$ mg min/L, por lo que $b$ debe calibrarse en la planta. La **Desinfección UV** (*UV Disinfection*) inactiva los coliformes libres como $e^{-kD}$ con $k=0.48$ cm$^{2}$/mJ para el efluente de lodos activados y deja los coliformes dentro de partículas como una cola de $0.06\,\mathrm{TSS}^{2.42}$ por 100 mL; por encima de 30 mg/L de TSS advierte que la UV de baja presión pierde eficacia.

