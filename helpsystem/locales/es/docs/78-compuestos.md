# Compuestos

El paquete reconoce los compuestos de una solución de azúcar por sus números CAS (o sus nombres) y asigna a cada uno un papel:

- **Agua** y **etanol**: solventes.

- **Sacarosa**: el soluto que cristaliza.

- **Glucosa** y **fructosa**: los azúcares reductores. Permanecen disueltos a cualquier concentración, como ocurre en una fábrica de azúcar crudo.

- **Ceniza de caña** y **no azúcares orgánicos de caña**: las impurezas disueltas, no volátiles, de la carpeta de compuestos adicionales.

- **Fibra de caña de azúcar** y **sólidos de cachaza**: sólidos insolubles de la carpeta de compuestos adicionales. El paquete los mantiene en la fase sólida.

Los demás compuestos (aire, gases de combustión) toman un coeficiente de actividad de uno y permanecen en el vapor, de modo que los gases de combustión de una caldera de bagazo o el aire de un secador pueden compartir el diagrama de flujo con el jugo.

Los cuatro pseudocompuestos de la caña están en la carpeta de compuestos adicionales (*Sugarcane fibre*, *Cane ash*, *Cane organic non-sugars* y *Cane mud solids*). La fibra es C$_{6}$H$_{8.94}$O$_{4.32}$, con una entalpía de formación tomada del poder calorífico superior del bagazo seco \[5\], por lo que puede quemarse en un reactor. La ceniza tiene la masa molar del cloruro de potasio, los no azúcares orgánicos la fórmula del ácido aconítico, y los sólidos de cachaza son cuarzo.

