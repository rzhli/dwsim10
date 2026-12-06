# Digestor de Ácido Fosfórico (*Phosphoric Acid Digester*)

A rocha, o ácido sulfúrico, o ácido de reciclo e eventual água se misturam no tanque de ataque. A calcita reage primeiro a sulfato de cálcio e CO<sub>2</sub>. As apatitas reagem conforme a eficiência de ataque:


\[
\ce{Ca10(PO4)6F2 + 10 H2SO4 + 20 H2O -> 6 H3PO4 + 10 CaSO4.2H2O + 2 HF}
\]




\[
\ce{Ca10(PO4)6(OH)2 + 10 H2SO4 + 18 H2O -> 6 H3PO4 + 10 CaSO4.2H2O}
\]


com o hemi-hidrato como opção. A apatita que não reage fica na torta, por isso a eficiência de ataque inclui juntos o P<sub>2</sub>O<sub>5</sub> não atacado e o co-cristalizado. Do HF liberado, uma parcela sai com o gás de exaustão como SiF<sub>4</sub> enquanto restar quartzo, uma parcela fica na torta como CaF<sub>2</sub>, e o restante forma H<sub>2</sub>SiF<sub>6</sub> no ácido.

**Energia:** o bloco opera adiabático, com a carga térmica de uma corrente de energia, a uma temperatura fixa (o calor a remover vai para a corrente de energia) ou com um resfriador flash a vácuo. Com o resfriador flash, o bloco mantém a polpa na sua temperatura evaporando água, e esse vapor sai com o gás de exaustão na pressão de ebulição do líquido, $a_w P^{sat}(T)$.

**Limite dos hidratos:** o bloco informa a temperatura do limite gesso/hemi-hidrato do seu líquido,


\[
1.5\ln a_w = -\frac{\Delta H}{R}\left(\frac{1}{T}-\frac{1}{T_0}\right),\qquad
\Delta H = 17.15\ \mathrm{kJ/mol},\ T_0 = 373.15\ \mathrm{K}
\]


e avisa quando o hidrato escolhido fica do lado errado desse limite. Ele dá 96.6, 90.7, 80.4 e 61.1 °C com 10, 20, 30 e 40 % de P<sub>2</sub>O<sub>5</sub>, contra 99.8, 94.2, 81.7 e 58.7 °C lidos da EFMA \[11\].

**Verificações:** fluorapatita, H<sub>2</sub>SO<sub>4</sub> a 100 %, água e quartzo a 25 °C reagem até ácido com 30 % de P<sub>2</sub>O<sub>5</sub> com um calor que fica dentro de 0.05 % da entalpia de reação do NBS 1982. A 82 °C, o mesmo digestor remove 1.46 GJ/t de P<sub>2</sub>O<sub>5</sub>; a UNIDO dá 1.69 GJ/t com a entalpia mais antiga da apatita de Farr e Elmore.

