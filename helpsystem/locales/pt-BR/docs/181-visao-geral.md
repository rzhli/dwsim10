# Visão geral

As ferramentas de cloro-soda modelam uma planta de cloro-soda de membrana: a salmoura, as células de eletrólise, os trens de cloro, de hidrogênio e de soda cáustica e o circuito de salmoura que devolve a salmoura empobrecida às células. Elas fazem parte da edição Patreon, para os membros Premium, nas interfaces Clássica e Multiplataforma:

- o pacote de propriedades **Chlor-Alkali (NaCl-NaOH-H2O)** da extensão de eletrólitos do Plus;

- a operação unitária **Eletrolisador de Membrana** (*Membrane Electrolyzer*);

- quatro componentes adicionais e uma correção da pressão crítica e do fator acêntrico do cloro no banco de dados de componentes;

- uma nova opção do **Trem de Evaporadores** (*Evaporator Train*), que obtém o ponto de ebulição do pacote de propriedades em vez da correlação do licor negro;

- o caso *Membrane chlor-alkali plant* da Biblioteca de Casos (*Case Library*) e o tutorial avançado sobre uma sala de células de cloro-soda.

O Eletrolisador de Membrana fica em *Produtos Químicos e Polímeros* (*Chemicals and Polymers*) na paleta. O saturador, a purificação da salmoura, o desclorador, o acabamento com sulfito, os resfriadores de cloro, os compressores e o liquefator usam os blocos Misturador (*Mixer*), Aquecedor (*Heater*), Resfriador (*Cooler*), Reator de Conversão (*Conversion Reactor*), Separador de Sólidos (*Solids Separator*), Válvula (*Valve*), Separador (*Separator*) e Compressor do DWSIM. A torre de secagem é a Torre de Ácido Forte (*Strong Acid Tower*) das ferramentas de ácido sulfúrico, e o evaporador de soda cáustica é o Trem de Evaporadores.

#### Componentes

Quatro componentes com a etiqueta *Cloro-Soda* (*Chlor-Alkali*) vêm na pasta de componentes adicionais. As suas entalpias de formação vêm do NBS 1982, lidas nas imagens das páginas das tabelas.







| Componente | Fórmula | Tipo | Entalpia de formação (kJ/mol) |
|:---|:---|:---|:---|
| Ácido hipocloroso | $\ce{HClO}$ | soluto | -120.9 (dissolvido, não dissociado) |
| Hipoclorito de sódio | $\ce{NaClO}$ | soluto | -347.3 (dissolvido, ionizado) |
| Bissulfito de sódio | $\ce{NaHSO3}$ | soluto | -866.34 (dissolvido, ionizado) |
| Hidróxido de magnésio (brucita) | $\ce{Mg(OH)2}$ | sólido | -924.54 (cristal) |



Um soluto permanece no líquido e não vaporiza; um sólido sempre permanece sólido. As capacidades caloríficas dos três solutos não estão nas tabelas abertas, por isso os seus arquivos contêm valores aproximados, marcados nos seus comentários.

O banco de dados de componentes continha uma pressão crítica de 77.0 bar e um fator acêntrico de 0.073 para o cloro. As tabelas da IUPAC (Angus et al. 1984) dão 79.914 bar, e o fator acêntrico que corresponde a essa pressão e à pressão de vapor de Stull é 0.090. Com os dois valores corrigidos, o Peng-Robinson dá a pressão de vapor do cloro com desvio de até 0.9 % de 240 a 380 K, enquanto antes o desvio ia de -2.4 a +5.2 %. Um fluxograma salvo antes da mudança mantém a sua própria cópia dos dados do cloro.

