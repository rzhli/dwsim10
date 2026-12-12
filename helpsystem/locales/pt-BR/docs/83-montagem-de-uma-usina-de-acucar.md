# Montagem de uma usina de açúcar

O caso *Raw sugar mill* da Biblioteca de Casos (*Case Library*) monta uma usina de 100 t/h de cana com estes blocos:

- **Extração:** um separador de componentes que envia a fibra e parte do caldo para o bagaço.

- **Efeito de evaporação:** um resfriador que condensa o vapor de aquecimento até líquido saturado, com a sua carga térmica enviada por uma corrente de energia a um Evaporador de Filme Descendente (*Falling Film Evaporator*) no modo Corrente de Energia (*Energy Stream*). O caldo entra no evaporador na pressão do efeito, de modo que o evaporador também faz o flash dele.

- **Cozedor a vácuo:** um aquecedor na temperatura de ebulição do cozedor, seguido de um vaso que separa o vapor da massa cozida.

- **Centrífuga:** um separador de sólidos; a sua eficiência de separação de líquido é a fração do licor-mãe que sai com o melaço.

- **Cristalizador de resfriamento:** um resfriador.

Os reciclos que carregam cristais de açúcar (açúcares B e C retornados como semente) convergem melhor com uma tolerância de vazão mássica de 0.1 % da vazão reciclada e com a aceleração de Wegstein, partindo de uma estimativa próxima da resposta.

