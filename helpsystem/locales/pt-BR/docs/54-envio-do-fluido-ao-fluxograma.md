# Envio do fluido ao fluxograma

**Enviar ao fluxograma** (*Send to flowsheet*) grava o fluido da última execução ou do último ajuste no fluxograma aberto:

- os componentes definidos tornam-se componentes do banco de dados, e os pseudocomponentes tornam-se pseudocomponentes de petróleo, todos com as propriedades críticas, os fatores acêntricos e as massas molares do fluido;

- um pacote de propriedades da equação de estado do estudo, identificado como `PVT Analysis`, recebe todos os parâmetros de interação e as translações de volume;

- uma corrente de matéria identificada como `PVT fluid` recebe a composição, na temperatura do reservatório e na pressão de saturação.

Um novo envio atualiza os mesmos componentes, o mesmo pacote e a mesma corrente. O algoritmo de flash do fluxograma não é alterado. Muito perto do ponto crítico do fluido, o flash do fluxograma pode diferir do flash da ferramenta.

