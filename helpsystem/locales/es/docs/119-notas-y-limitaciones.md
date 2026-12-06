# Notas y limitaciones

- El vapor siempre es un gas ideal, cualquiera que sea la opción de vapor del paquete.

- Si una alimentación sin $\ce{SO3}$ es más fuerte que el azeótropo y hierve por encima de aproximadamente 250 °C, su vapor es más rico en $\ce{SO3}$ que el propio $\ce{H2SO4}$. El flash no puede escribir ese vapor solo con agua y $\ce{H2SO4}$, por lo que a las unidades de $\ce{SO3}$ del vapor les falta una parte.

- Los gases disueltos ($\ce{SO2}$, $\ce{O2}$, $\ce{N2}$) siguen la ley de Henry en agua, sin ningún tratamiento específico para el ácido fuerte.

- El lecho convertidor modela el equilibrio con una aproximación; no integra una ley de velocidad a lo largo del catalizador.

- Las bases de datos de DWSIM no tienen datos utilizables para el azufre elemental. El caso da al azufre que incorpora los datos de $\ce{S8}$, para que el quemador libere el calor que da JANAF.

- El registro del ácido sulfúrico en la base de datos lleva una entalpía de formación de gas ideal de $-$<!-- -->801.14 kJ/mol, mientras que JANAF da $-$<!-- -->735.13 para el $\ce{H2SO4}$ gaseoso. El paquete refiere sus entalpías a JANAF, por lo que un reactor de DWSIM que forma $\ce{H2SO4}$ con este paquete obtiene un calor de reacción con un error de 66 kJ/mol; para la absorción, use en cambio la Torre de ácido fuerte (*Strong Acid Tower*).

