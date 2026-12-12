# Calcinador

El Calcinador (*Calciner*) es el precalcinador con su ciclón. La harina del precalentador se calcina en el gas del horno y el aire terciario, donde se quema el combustible del calcinador.

**Especificación:** el usuario fija el grado de calcinación de la harina caliente, es decir, la fracción de su calcio que ya no es carbonato (94 % de forma predeterminada). El bloque calcina lo que la harina y el polvo todavía llevan hasta ese grado. Una fracción fija del carbonato que entra lo superaría, porque el polvo que sube desde el ciclón del calcinador devuelve cal a la harina. Los demás carbonatos y la caolinita se descomponen, y una fracción fijada de la sílice libre puede formar belita.

**Balance de calor:** en el modo predeterminado el bloque escribe el flujo de combustible que mantiene la temperatura de salida (el balance de calor es lineal en el flujo de combustible con reacciones fijas); en el otro modo toma el flujo de combustible y calcula la temperatura. Si el aire deja al combustible con un déficit de oxígeno menor que la mitad de lo que necesita, el bloque igualmente escribe sus salidas, advierte en el diagrama de flujo e informa el déficit, para que un reciclo pueda pasar por un estado deficitario; un déficit mayor lo detiene.

