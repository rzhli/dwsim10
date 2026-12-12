# Solubilidades medidas

As solubilidades medidas são digitadas uma por linha, como o solvente, a temperatura na unidade do fluxograma e a fração molar do soluto na solução saturada, separados por ponto e vírgula:

    Ethanol; 25; 0.024
    Ethanol; 40; 0.050
    Toluene; 25; 0.29

O separador decimal é o do sistema operacional. O solvente tem que ser um componente da simulação, com o nome que o fluxograma mostra. Os pontos aparecem como marcadores no gráfico das curvas de solubilidade, na cor da curva do seu solvente, e na aba Medido (*Measured*).

O coeficiente de atividade de um ponto medido é aquele que os dados de fusão implicam para ele, o lado direito da equação [1 (Cálculo da solubilidade)](61-calculo-da-solubilidade.md#eq:solscreen_sle) dividido pela fração molar medida. Se você o comparar com o do modelo, verá se um desvio vem dos parâmetros de interação. Quando os dois concordam e as solubilidades ainda diferem de outras fontes, são os dados de fusão que devem ser verificados.

