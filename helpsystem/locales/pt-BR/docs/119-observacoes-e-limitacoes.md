# Observações e limitações

- O vapor é sempre um gás ideal, qualquer que seja a configuração de vapor do pacote.

- Se uma alimentação sem $\ce{SO3}$ for mais forte que o azeótropo e ferver acima de cerca de 250 °C, o seu vapor é mais rico em $\ce{SO3}$ que o próprio $\ce{H2SO4}$. O flash não consegue escrever esse vapor apenas com água e $\ce{H2SO4}$, de modo que faltam unidades de $\ce{SO3}$ no vapor.

- Os gases dissolvidos ($\ce{SO2}$, $\ce{O2}$, $\ce{N2}$) seguem a lei de Henry na água, sem nenhum tratamento específico para o ácido forte.

- O leito conversor modela o equilíbrio com uma aproximação; ele não integra uma lei de taxa ao longo do catalisador.

- Os bancos de dados do DWSIM não têm dados utilizáveis para o enxofre elementar. O caso dá ao enxofre que ele incorpora os dados do $\ce{S8}$, para que o queimador libere o calor que o JANAF dá.

- O registro do ácido sulfúrico no banco de dados traz uma entalpia de formação de gás ideal de $-$<!-- -->801.14 kJ/mol, enquanto o JANAF dá $-$<!-- -->735.13 para o $\ce{H2SO4}$ gasoso. O pacote refere as suas entalpias ao JANAF, de modo que um reator do DWSIM que forma $\ce{H2SO4}$ com este pacote obtém um calor de reação com um erro de 66 kJ/mol; para a absorção, use a Torre de Ácido Forte (*Strong Acid Tower*).

