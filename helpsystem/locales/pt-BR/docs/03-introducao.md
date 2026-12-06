# Introdução

Este documento oferece um guia completo para configurar, executar e analisar simulações de processos em estado estacionário e dinâmicas no DWSIM. O material está organizado de acordo com o fluxo de trabalho típico de uma simulação: seleção dos modelos termodinâmicos, definição da topologia do fluxograma, especificação das condições de operação, resolução do sistema de equações e interpretação dos resultados. Cada etapa é ilustrada com capturas de tela anotadas e com descrições detalhadas dos elementos relevantes da interface.

O DWSIM tem duas interfaces gráficas de usuário: a Interface Clássica (*Classic UI*) e a Interface Multiplataforma (*Cross-Platform UI*).

- A Interface Clássica é construída sobre a biblioteca de classes gráficas **Windows Forms** ([link](https://en.wikipedia.org/wiki/Windows_Forms)) e é a interface original, usada desde as primeiras versões do DWSIM. Como o Windows Forms é um toolkit nativo do Windows, essa interface está disponível somente no Microsoft Windows.




![Interface Clássica (<em>Classic UI</em>) no Windows 10 + .NET Framework 4.8.](images/screens100/15.png)

*Interface Clássica (<em>Classic UI</em>) no Windows 10 + .NET Framework 4.8.*



- A Interface Multiplataforma é construída sobre o **Avalonia** ([link](https://avaloniaui.net/)), um framework de interface multiplataforma para .NET que roda no Windows, no Linux e no macOS, em processadores x64 e ARM64. Ao contrário de um wrapper de toolkit, o Avalonia não delega o desenho aos widgets do próprio sistema operacional: cada controle é desenhado pelo próprio Avalonia sobre uma tela *Skia* ([link](https://skia.org/)), que é a mesma biblioteca gráfica que o DWSIM já usa para desenhar o fluxograma. Por isso, a interface tem a mesma aparência e o mesmo comportamento nos três sistemas operacionais, e este manual a descreve uma única vez.

Até o DWSIM 9, a Interface Multiplataforma era baseada no Eto.Forms e era renderizada por meio do WPF no Windows, do GTK no Linux e do Cocoa no macOS. O DWSIM 10 substitui essa camada pelo Avalonia. A mudança alterou a forma como as janelas são organizadas - as simulações agora são documentos em abas dentro de uma única janela principal com painéis acopláveis, em vez de janelas separadas de nível superior - e eliminou as diferenças de recursos que ainda restavam em relação à Interface Clássica.

No Windows, as duas interfaces são instaladas e qualquer uma delas pode ser usada; a Interface Clássica abre por padrão. No Linux e no macOS, a Interface Multiplataforma é a única interface disponível. Ela é distribuída como um aplicativo autocontido: o runtime do .NET acompanha o aplicativo, por isso não é necessário instalar o Mono nem um runtime separado.

