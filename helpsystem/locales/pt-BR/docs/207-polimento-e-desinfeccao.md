# Polimento e desinfecção

O **Filtro Terciário** (*Tertiary Filter*) leva os SST a um valor definido (abaixo de 5 mg/L para um filtro granular bem operado), e com eles a DQO e o P particulados, e devolve os sólidos capturados em uma fração definida da vazão como água de retrolavagem. O **Contato com Cloro** (*Chlorine Contact*) dá a inativação de coliformes pelo modelo de Collins-Selleck,


\[
\frac{N}{N_{0}}=\left(\frac{Ct}{b}\right)^{-n}\ \mathrm{for}\ Ct>b,
\]


com $b=4$ mg min/L e $n=2.8$ por padrão, a dose de breakpoint para a amônia (7.59 mg $\ce{Cl2}$/mg N) e o bissulfito para a descloração. Para o cloro livre, as medições de Kesar e Bhatti (2022) se ajustam a $b\approx0.5$ mg min/L, por isso $b$ deve ser calibrado na estação. A **Desinfecção UV** (*UV Disinfection*) inativa os coliformes livres como $e^{-kD}$ com $k=0.48$ cm$^{2}$/mJ para efluente de lodo ativado e deixa os coliformes dentro de partículas como uma cauda de $0.06\,\mathrm{TSS}^{2.42}$ por 100 mL; acima de 30 mg/L de SST, ela avisa que a UV de baixa pressão perde eficácia.

