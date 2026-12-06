# Neutralizador de AN (*AN Neutralizer*)

A amônia, o ácido nítrico e eventual solução de reciclo ou água se misturam no neutralizador, e $\ce{NH3 + HNO3 -> NH4NO3}$ converte a alimentação limitante até a conversão definida no bloco. O calor de reação vem das entalpias do pacote e das entalpias de formação do DWSIM. Quando o neutralizador é adiabático, a solução ferve na pressão do neutralizador, e a água sai como vapor com o nitrato de amônio da dissociação e a amônia livre. Com uma temperatura de saída fixa, a corrente de energia recebe o calor.

O bloco informa o AN produzido e a sua concentração, o vapor e o vapor por t de AN, o NH<sub>3</sub>, o HNO<sub>3</sub> e o AN do vapor, o NH<sub>3</sub> e o nitrogênio perdidos por t de AN, o ácido ou a amônia livre da solução, a sua atividade da água, a temperatura de cristalização e a margem até ela, a carga térmica e, com um volume, o tempo de residência. Ele avisa acima do limite de temperatura (180 °C por padrão), quando a solução fica ácida e quando a margem até a cristalização é pequena (10 K por padrão).

**Verificações:** as verificações são os casos de validação das fontes:

- **Laço da US 4,645,656:** 5.31 t/h de NH<sub>3</sub> e 36.46 t/h de ácido a 54 % a 65 °C com 299.52 t/h da solução a 59.86 % a 155 °C saem a 177.7 °C (patente: 180 °C) e 59.85 %. A patente indica 4.6 bar para o laço, mas a 4.6 bar essa solução ferveria (pressão de bolha de 5.98 bar), por isso a verificação é feita a 10 bar.

- **Estados do BREF:** a 4 bar com ácido a 55 %, a saída fica a 176.3 °C e 74.9 % com as alimentações a 25 °C, e a 182.6 °C e 79.5 % com as alimentações a 65 °C. O estado do BREF de 180 °C e 76 % fica entre eles, porque o BREF não informa as temperaturas das alimentações. Um reator tubular com ácido a 63 % a 60 °C dá 96.7 % a 1 atm (BREF 97 %).

- **Flashes da US 4,645,656, Tabela I:** uma solução a 180 °C que sofre flash em um estágio até 0.085 a 0.2 bar fica 0.5 a 1.1 % acima das concentrações impressas.

- **Planta do BREF a 4 bar com ácido a 60 %:** o vapor do neutralizador, descontados o pré-aquecimento das alimentações e um evaporador a 0.3 bar até 96 %, deixa 218 kg de vapor de 5 bar por t de AN, onde o BREF dá um valor líquido de 190 kg/t.

- **Perdas de nitrogênio do AP-42:** com alimentações estequiométricas, apenas a dissociação envia NH<sub>3</sub> para o vapor (277 mg/kg a 4 bar). Com 0.5 % de excesso de NH<sub>3</sub>, o neutralizador perde 1.0 kg de NH<sub>3</sub> por t, dentro dos 0.43 a 18 kg/t do AP-42 \[14\]. Um evaporador a 0.3 bar de 76 a 98 % perde no máximo 0.63 kg de NH<sub>3</sub> por t pela dissociação (AP-42: 0.27 a 16.7 kg/t).

