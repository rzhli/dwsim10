# Calcinador

O Calcinador (*Calciner*) é o pré-calcinador com o seu ciclone. A farinha do pré-aquecedor calcina no gás do forno e no ar terciário, onde o combustível do calcinador queima.

**Especificação:** o usuário define o grau de calcinação da farinha quente, que é a fração do seu cálcio que não é mais carbonato (94 % por padrão). O bloco calcina o que a farinha e a poeira ainda carregam até esse grau. Uma fração do carbonato que entra ultrapassaria esse grau, porque a poeira que sobe do ciclone do calcinador traz cal de volta para a farinha. Os outros carbonatos e a caulinita se decompõem, e uma fração definida da sílica livre pode formar belita.

**Balanço de energia:** no modo padrão, o bloco escreve a vazão de combustível que mantém a temperatura de saída (o balanço de energia é linear na vazão de combustível com reações fixas); no outro modo, ele recebe a vazão de combustível e calcula a temperatura. Se o ar deixar o combustível com uma falta de oxigênio menor que a metade do que ele precisa, o bloco ainda escreve as suas saídas, avisa no fluxograma e informa o déficit, para que um reciclo possa passar por um estado com falta de ar; um déficit maior interrompe o cálculo.

