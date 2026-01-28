## Descrição do Desafio ##

    A terceira etapa aqui do nosso processo seletivo é a elaboração de um projeto como prova técnica para a vaga.

    O projeto terá que ser entregue até a quarta que vem, dia 29/01 às 23:59 horas. Pode enviar o link do projeto no github/outro repositório para o e-mail dev4@magnadata.com.br, inclusive com a documentação de como rodar o projeto e programas que precisa ser instalado (BD, Node, ASP Net e qual versão).

    Para o projeto é necessário o desenvolvimento de uma aplicação que controle uma lista de tarefas, onde para manter a lista será necessário armazenar as informações no banco de dados. O usuário poderá incluir, editar e concluir as tarefas, assim como visualizar tarefas anteriores (já concluídas).

    A linguagem base a ser utilizada é C#, é a principal linguagem que utilizamos aqui hoje, onde pode ser uma aplicação desktop ou web (criação do website com Vue JS por exemplo)

    As informações que precisam ser salvas das tarefas:
    * descrição da tarefa
    * data de criação da tarefa
    * quando a tarefa foi concluída

    Serão avaliados:

    * Layout de tela
    * Criação do banco de dados e tabela(s)
    * Estrutura do código fonte
    * Se utilizou a stack de linguagens aqui da Magnadata


# Comando de criação do ambiente #
    ## Instalando vuetify ##
    npx create-vuetify@latest ScheduleFront --preset essentials --ts --pm npm --install

    ## Criando maquina no Docker ##
    docker run --name postgres-schedule -e POSTGRES_USER=admin -e POSTGRES_PASSWORD=senha123 -e POSTGRES_DB=scheduledb -p 5432:5432 -d postgres:latest

## Versões e tecnologias ##
    .NET SDK: 9.0 (ou superior) O projeto utiliza o TargetFramework net9.0.
    Node.js: 22.x (Recomendado) ou superior.
    Vue.js: 3.5.21
    Vite: 7.1.5
    
## Critérios para rodar a aplicação ##
   
    Iniciar o banco de dados na Docker
        Iniciado pela CLI.
    Inicar backend C#
        Iniciado pela CLI.
        A string de conexão com o banco fica em appsettings.json.
        É necessário rodar as migrations antes de iniciar o projeto.
    Iniciar forntend vue
        yarn install | npm install
        yarn dev | npm run dev

## O comportamento esperado da aplicação ##

    Realizar login sendo que o email é obrigatório já o nome somente é obrigatório no primeiro login.
    Após o primeiro login a aplicação identifica o email e apresenta somente as tarefas para esse e-mail.
    É possível ter múltiplos e mails cadastrados.
    Cada cadastro terá suas tasks específicas.
    Um cadastro não pode ver as tasks dos outros cadastros.
    Além disso temos o crude completo inserção, delete e edição.
    A possibilidade de dar check na task.
    Sempre que é feito um check a data de realização é atualizada.
    Também é possível criar novas tasks.
    Fazer logout na aplicação.
    As informações de usuário é salva no stories do navegador com objetivo de manter a sessão.
