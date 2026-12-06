# Forno Rotativo

O Forno Rotativo (*Rotary Kiln*) completa a calcinação e queima a farinha quente até clínquer com o seu combustível, o ar primário, o ar secundário e o ar falso da coifa.

**Fases do clínquer:** o bloco usa a estequiometria de Bogue em mols. O ferro vai para C4AF (para C2F quando excede a alumina), o restante da alumina vai para C3A, a cal livre é separada como uma fração do clínquer, e a cal restante vai para C3S e C2S. A cal além de três CaO por SiO2 permanece livre, e a sílica além da cal permanece como quartzo; o bloco avisa nos dois casos. A magnésia permanece como periclásio. Os resultados dão as fases, o fator de saturação de cal, os módulos de sílica e de alumina e o calor das reações do forno.

**Calor de fusão:** a 1450 °C, cerca de um quarto do clínquer é líquido. As fontes abertas não dão a entalpia desse líquido, e o balanço do resfriador do CEMCAP precisa de mais calor do que as fases sólidas contêm a 1450 °C. Por isso o bloco carrega um calor de fusão empírico por kg de clínquer (348 kJ/kg, ajustado ao resfriador do CEMCAP); o forno fornece esse calor e o Resfriador de Grelha (*Grate Cooler*) o recebe de volta.

**Balanço de energia:** no modo padrão, o bloco escreve a vazão de combustível para uma temperatura definida do gás do forno, com o clínquer saindo a uma temperatura definida; no outro modo, ele calcula a temperatura do gás do forno para a vazão de combustível.

