# Scripts em Python

O subsistema de scripts do DWSIM permite ao usuário automatizar tarefas, estender a lógica de cálculo e interagir programaticamente com a simulação por meio de scripts Python. Os scripts têm acesso completo a todos os objetos do fluxograma, ao solver e ao ambiente de simulação.

Os usos típicos incluem manipular objetos do fluxograma, fazer cálculos do pacote de propriedades fora da sequência normal do solver, ler dados de fontes externas, executar estudos paramétricos variando propriedades entre chamadas do solver e pós-processar resultados.

Os blocos de script podem ser associados a eventos do fluxograma, ou seja, eles podem ser executados quando um objeto específico é calculado ou quando ocorre um erro no cálculo. Um script também pode ser executado quando a simulação é aberta, fechada e salva.




![Gerenciador de scripts Python (Interface Clássica)](images/screens67/pythonscripting.png)

*Gerenciador de scripts Python (Interface Clássica)*



#### Interpretadores Python

O DWSIM usa dois interpretadores Python: **IronPython** e **Python.NET**.

O IronPython é uma implementação .NET da linguagem Python embutida diretamente no DWSIM. Ele vem com uma biblioteca padrão correspondente ao Python 2.7, mas os scripts também podem acessar diretamente toda a biblioteca de classes do .NET Framework (por exemplo, System.IO para operações com arquivos), o que muitas vezes é preferível.

O Python.NET liga o DWSIM a uma instalação do Python na sua máquina. Ele executa os seus scripts com esse ambiente Python externo.

A menos que seja necessário um pacote Python externo específico (por exemplo, NumPy, SciPy, TensorFlow, Matplotlib)—que é a principal razão de existir do interpretador Python.NET—, o IronPython é a escolha recomendada, porque oferece uma execução significativamente mais rápida e uma integração mais estreita com o modelo de objetos interno do DWSIM.

#### Console interativo IronPython (Interface Clássica)

O IronPython Interactive Console oferece um REPL (Read-Eval-Print Loop) para interação em tempo real com o fluxograma. Os usuários podem modificar parâmetros de correntes ou de operações unitárias, disparar cálculos do solver e inspecionar os resultados de forma interativa. Esse console é particularmente útil durante simulações dinâmicas, porque permite alterar variáveis enquanto o integrador está em execução e observar imediatamente o efeito sobre outras variáveis do fluxograma.

**[Intellisense](https://en.wikipedia.org/wiki/Intelligent_code_completion#Visual_Studio)** está disponível no IronPython Interactive Console.




![Console interativo IronPython (Interface Clássica)](images/screens67/interactiveconsole.png)

*Console interativo IronPython (Interface Clássica)*



##### Funções disponíveis







solve()



Solicita um cálculo do fluxograma.







save()



Salva o fluxograma atual no arquivo associado a ele.







apihelp()



Abre a página Ajuda da API (*API Help*) em uma nova janela do navegador.

##### Alteração das propriedades dos objetos

Quando acessar objetos do fluxograma a partir do console, remova os espaços em branco e os sublinhados do nome do objeto; por exemplo, para alterar o valor da temperatura de uma corrente de matéria chamada *’MSTR-01*’, faça o seguinte:

    MSTR01.SetTemperature(400)

O comando acima define a temperatura de MSTR-01 como 400 K.

Você também pode definir uma variável da corrente com unidades específicas, por exemplo:

    MSTR01.SetPressure('10 bar')

O comando acima define a pressão de MSTR-01 como 10 bar, ou 1000000 Pa.

