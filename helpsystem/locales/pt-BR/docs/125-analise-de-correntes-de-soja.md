# Análise de Correntes de Soja

O utilitário fica no menu Utilitários (*Utilities*). Ele trabalha com a composição global de uma corrente e informa:

- **Composição:** a umidade, o óleo (triglicerídeos, ácidos graxos livres, fosfatídeos, esteróis, tocoferóis e esqualeno), o hexano em ppm, a proteína (N $\times$ 6.25), o carboidrato solúvel, a fibra, as cinzas, o óleo em uma miscela (óleo sobre óleo e hexano), o sabão e os reagentes de refino;

- **Farelo em base seca:** a proteína, o óleo, a fibra e as cinzas sem a água e o hexano;

- **Qualidade do óleo:** os ácidos graxos livres como ácido oleico, os índices de acidez, de iodo e de saponificação, a matéria insaponificável, os tocoferóis, os esteróis e o esqualeno em mg/kg de óleo, o fósforo em mg/kg de óleo, os fosfatídeos, o sabão e o perfil de ácidos graxos.

Os índices de iodo e de saponificação vêm dos ácidos graxos do óleo, e o esqualeno, os esteróis e os fosfatídeos somam as suas ligações duplas ao índice de iodo como fazem na titulação de Wijs. O valor predefinido de óleo bruto dá um índice de iodo de 131.5 e um índice de saponificação de 191.2 mg KOH/g, dentro das faixas do Codex.

O utilitário também grava uma corrente a partir das grandezas da planta. Ele tem cinco tipos de corrente: grão ou flocos de soja, farelo, miscela, óleo bruto e óleo refinado. Cada tipo recebe um perfil de ácidos graxos, os ácidos graxos livres, os esteróis, os tocoferóis com a sua fração alfa, o esqualeno e o fósforo. Os valores predefinidos são o grão da base de projeto (13 % de umidade, 35.5 % de proteína, 19.5 % de óleo), um farelo hipro de 48 % de proteína, uma miscela concentrada de 28 % de óleo, um óleo bruto com 0.5 % de AGL e 720 ppm de fósforo, e um óleo RBD. Substitua-os pelos dados da planta.

Depois de cada cálculo, o pacote grava as propriedades de corrente *Soybean: ...* (umidade, óleo, proteína, proteína em base seca, hexano, óleo na miscela, ácidos graxos livres, índice de iodo, fósforo e sabão), para que os ajustes, as especificações e a planilha possam lê-las.

