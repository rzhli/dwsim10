# Construcción de un ingenio azucarero

El caso *Raw sugar mill* de la Biblioteca de casos (*Case Library*) construye un ingenio de 100 t/h de caña con estos bloques:

- **Extracción:** un separador de componentes que envía la fibra y parte del jugo al bagazo.

- **Efecto evaporador:** un enfriador que condensa el vapor de calentamiento a líquido saturado, cuya carga térmica se envía mediante una corriente de energía a un Evaporador de película descendente en modo Corriente de energía (*Energy Stream*). El jugo entra en el evaporador a la presión del efecto, por lo que el evaporador también lo somete a un flash.

- **Tacho al vacío:** un calentador a la temperatura de ebullición del tacho, seguido de un recipiente que separa el vapor de la masa cocida.

- **Centrífuga:** un separador de sólidos; su eficiencia de separación de líquido es la proporción de licor madre que sale con la melaza.

- **Cristalizador por enfriamiento:** un enfriador.

Los reciclos que llevan cristales de azúcar (azúcares B y C devueltos como semilla) convergen mejor con una tolerancia de flujo másico de 0.1 % del flujo reciclado y aceleración de Wegstein, partiendo de una estimación cercana a la respuesta.

