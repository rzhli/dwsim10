# Componentes e perfis

Um componente encontra o seu perfil no banco de dados pelo número CAS ou pelo nome. Todo componente da simulação precisa de um perfil. Quando um componente não o tem, o cálculo para com uma mensagem que informa o componente; remova-o da simulação ou use outro pacote de propriedades.

Um componente também pode ter o seu próprio perfil, que tem precedência sobre o banco de dados. Um perfil é construído a partir de um arquivo de saída do GAMESS gerado como o LVPP gera os seus (as instruções estão no repositório do banco de dados) e é armazenado no componente por meio de um script:

    DWSIM.Extensions.PropertyPackages.CosmoSac.SigmaProfileDatabase
        .ImportGamessOutput(compound, path)

