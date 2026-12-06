# Análise de Correntes de Suco de Laranja (*Orange Juice Stream Analysis*)

O utilitário fica no menu Utilitários (*Utilities*). Ele trabalha com a composição global de uma corrente, por isso não precisa que a corrente esteja calculada, e informa:

- **O soro (água e sólidos solúveis):** o Brix, que conta todos os sólidos solúveis, por isso é o Brix corrigido pela acidez do laboratório da planta; os açúcares totais, a sacarose, a glicose e a frutose; a acidez como ácido cítrico; os não açúcares; e a razão Brix/acidez. A polpa não é um soluto.

- **A densidade do soro a 20 °C:** a da solução de sacarose com o mesmo Brix.

- **A corrente:** água, sólidos solúveis, sólidos insolúveis, óleo (os terpenos, o linalol e os aldeídos) e etanol, em %.

- **Óleo recuperável:** o volume do óleo a 845 kg/m$^3$ dividido pelo volume da corrente a 20 °C, e a parcela de d-limoneno no óleo.

- **Aroma:** etanol, metanol, acetaldeído, os ésteres, os aldeídos e o linalol, em mg/kg.

- **Vazões:** os sólidos solúveis e o concentrado a 66 Brix que eles produzem.

O utilitário também escreve uma corrente a partir das grandezas do laboratório da planta: o Brix ou a umidade, a acidez, os não açúcares, a divisão dos açúcares, os sólidos insolúveis, o óleo e o seu perfil (óleo da casca prensado a frio ou óleo de essência, Tabela 8.1 do Orange Book \[11\]), o etanol e quatro componentes do aroma. Nove predefinições cobrem uma planta: a fruta (composição do USDA), o suco integral a 11.5 Brix, o FCOJ a 66 Brix, a essência aquosa, o óleo de essência, o óleo da casca prensado a frio, a emulsão dos extratores, o resíduo da casca e os pellets. Substitua-as pelos dados da planta.

Como as outras ferramentas de análise de correntes, o utilitário copia a tabela da corrente selecionada, exporta-a para um arquivo CSV ou de texto e exporta uma tabela com uma coluna para cada corrente de matéria.

