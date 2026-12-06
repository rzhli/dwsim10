# Formas sólidas

Um componente que cristaliza em mais de uma forma (polimorfos) pode ter a lista das suas formas. A lista é inserida no editor de componentes, no grupo sólido, no campo **Formas sólidas (polimorfos)** (*Solid forms (polymorphs)*). Cada forma é escrita como o seu nome, o ponto de fusão em K, a entalpia de fusão em kJ/mol e, opcionalmente, a variação de capacidade calorífica na fusão em J/(mol.K) e a massa específica em kg/m<sup>3</sup>, separados por ponto e vírgula, com uma barra vertical entre as formas:

    Form I; 441.75; 28.1 | Form II; 429.55; 27.6

A lista sozinha não altera nenhum cálculo. O campo **Forma sólida em uso** (*Solid form in use*), logo abaixo dela, recebe o nome de uma das formas e copia os seus dados para o ponto de fusão, a entalpia de fusão e a variação de capacidade calorífica do componente, que todos os cálculos sólido-líquido da simulação passam então a usar: os flashes com sólidos, o Cristalizador (*Crystallizer*) e esta ferramenta.

Cada forma tem o seu próprio lado direito na equação [1 (Cálculo da solubilidade)](61-calculo-da-solubilidade.md#eq:solscreen_sle). A uma dada temperatura, a forma com o menor valor é a estável, e ela é também a menos solúvel; uma forma metaestável dissolve mais. Duas formas são monotrópicas quando a mesma forma é estável até o seu ponto de fusão, e enantiotrópicas quando a forma estável muda a uma temperatura de transição abaixo dos dois pontos de fusão.

Com um nome em **Forma sólida do soluto** (*Solid form of the solute*), o estudo é calculado para essa forma, qualquer que seja a forma em uso no componente. Quando o soluto tem formas, a aba Mensagens (*Messages*) mostra a forma estável na temperatura fria, quantas vezes mais solúveis as outras formas são nessa temperatura, e, para cada par, se ele é monotrópico ou enantiotrópico, com a temperatura de transição. O Cristalizador tem a mesma escolha no seu campo **Forma Cristalina** (*Crystal Form*).

A comparação entre as formas se baseia apenas nos seus dados de fusão. Pequenos erros nas entalpias de fusão deslocam uma temperatura de transição em dezenas de kelvin, de modo que uma transição calculada aqui é uma indicação a ser confirmada por experimento. A forma em uso não muda sozinha quando a temperatura cruza uma transição.

