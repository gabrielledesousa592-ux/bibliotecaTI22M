using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class ControlMenu
    {
        //Declarar a Variável que representará as classes control
        private ControlLivro controleLivro;
        private ControlAutor controleAutor;
        private ControlCategoria controleCategoria;
        private int opcaoPrincipal;
        private int opcaoGeral;


        public ControlMenu()
        {
            controleLivro = new ControlLivro();
            controleAutor = new ControlAutor(); 
            controleCategoria= new ControlCategoria();
        }//fim do construtor

        //Métodos GETs e SETs
        public int ModificarOpcaoPrincipal
        {
            get { return opcaoPrincipal; }
            set { opcaoPrincipal = value; }
        }//fim do método

        public int ModificarOpcaoGeral
        {
            get { return opcaoGeral; }
            set { opcaoGeral = value; }
        }//fim do getSet

        //Mostrar Menu
        public void MostrarMenu()
        {
            Console.Clear();//Limpar o console
            Console.WriteLine("\n\n Menu Principal \n\n" +
                              "Escolha uma das opções abaixo: " +
                              "\n0. Sair" +
                              "\n1. Livro" +
                              "\n2. Autor" +
                              "\n3. Categoria");
            ModificarOpcaoPrincipal = Convert.ToInt32(Console.ReadLine());
        }//fim do método

        public void ExecutarMenuPrincipal()
        {
            //Mostrar Menu - Chamar o método do menu
            do
            {
                MostrarMenu();
                switch (ModificarOpcaoPrincipal)
                {
                    case 0:
                        Console.WriteLine("Obrigado!");
                        break;//fim de cada caso
                    case 1:
                        Console.WriteLine("Livro");
                        ExecutarLivro();
                        break;
                    case 2:
                        Console.WriteLine("Autor");
                        ExecutarAutor();
                        break;
                    case 3:
                        Console.WriteLine("Categoria");
                        executarCategoria();
                        break;
                    default:
                        Console.WriteLine("Opção Inválida!");
                        break;
                }//fim do escolha
            } while (ModificarOpcaoPrincipal != 0);//fim do while
        }//fim do executar

        public void MenuGeral()
        {
            Console.WriteLine("\n\nEscolha uma das ações do CRUD" +
                             "\n0. Voltar ao menu anterior" +
                             "\n1. Cadastrar" +
                             "\n2. Consultar" +
                             "\n3. Atualizar" +
                             "\n4. Excluir");
            ModificarOpcaoGeral = Convert.ToInt32(Console.ReadLine());//Coleto a opção do usuário
        }//fim do método

        public void ExecutarLivro()
        {
            do
            {
                Console.WriteLine("\n\nMENU LIVRO\n\n");
                MenuGeral();//Escolher a opção correta
                switch (ModificarOpcaoGeral)
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu anterior");
                        break;
                    case 1:
                        Console.WriteLine("\nCadastrar\n");
                        //Pegar os dados do livro
                        Console.WriteLine("\nInforme o código do livro: ");
                        int codigo = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("\nInforme o ISBN do livro: ");
                        long ISBN = Convert.ToInt64(Console.ReadLine());

                        Console.WriteLine("\nInforme o Título do livro: ");
                        string titulo = Console.ReadLine();

                        Console.WriteLine("\nInforme o Ano de Lançamento do Livro: ");
                        DateTime ano = Convert.ToDateTime(Console.ReadLine());

                        Console.WriteLine("\nInforme a Editora do Livro: ");
                        string editora = Console.ReadLine();

                        Console.WriteLine("\nInforme a Categoria do Livro: ");
                        int codigoCategoria = Convert.ToInt32(Console.ReadLine());
                        //Chamar o livro
                        this.controleLivro = new ControlLivro(codigo, ISBN, titulo, ano, editora, codigoCategoria);
                        //Finaliza
                        Console.WriteLine("Cadastrado com sucesso!!!!!!!");
                        break;
                    case 2:
                        Console.WriteLine("\nConsultar");
                        //Chamar os dados do livro
                        this.controleLivro.Imprimir();
                        break;
                    case 3:
                        Console.WriteLine("\nAtualizar");
                        Console.WriteLine("\nInforme qual dos campos abaixo você deseja atualizar: " +
                                          "\n1. Título" +
                                          "\n2. Ano" +
                                          "\n3. Editora" +
                                          "\n4. Categoria");
                        int opcao = Convert.ToInt32(Console.ReadLine());
                        //Coletando o dado para atualizar
                        Console.WriteLine("Informe o novo dado: ");
                        string dado = Console.ReadLine();
                        //Atualizando...
                        this.controleLivro.Atualizar(opcao, dado);
                        break;
                    case 4:
                        Console.WriteLine("\nExcluir");
                        this.controleLivro = new ControlLivro();//Zerando todos os dados - Exclui
                        Console.WriteLine("Dado Excluido com Sucesso!!!");
                        break;
                    default:
                        Console.WriteLine("Opção Escolhida não é válida! Tente Novamente!");
                        break;
                }//fim do switch
            } while (ModificarOpcaoGeral != 0);//Fim da repetição
        }//fim do método ExecutarLivro

        public void ExecutarAutor()
        {
            do
            {
                Console.WriteLine("\n\nMenu Autor\n\n");
                MenuGeral();
                switch (ModificarOpcaoGeral)
                {


                    case 0: Console.WriteLine("Voltar ao menu anteriror");
                        break;
                    //inserindo dados
                    case 1: Console.WriteLine("cadastrar autor:");
                        int codigo = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("informar o nome do autor:");
                        string nome = Console.ReadLine();
                        Console.WriteLine("informar a sua nacionalidade:");
                        string nacionalidade = Console.ReadLine();
                        // criar o construtor
                        this.controleAutor = new ControlAutor(codigo, nome, nacionalidade);
                        Console.WriteLine("Cadatrado com sucesso!");
                        break;

                    case 2: Console.WriteLine("consultar autor");

                        this.controleAutor.Imprimir();
                        break;

                    case 3: Console.WriteLine("\nAtualizar");
                        Console.WriteLine("\nInforme o que deseja atualizar:" +
                                           "\n1. nome" +
                                           "\n2.nacionalidade");
                        int opcao = Convert.ToInt32(Console.ReadLine());
                        //pegar o novo dado 
                        Console.WriteLine("infore o novo dado:");
                        string dado = Console.ReadLine();
                        //exexutar a operaçao 
                        this.controleAutor.atualizar(opcao, dado);
                        break;
                    case 4: Console.WriteLine("\n Excluir");
                        this.controleAutor = new ControlAutor();
                        Console.WriteLine("\n excluindo!");
                        break;
                    default: Console.WriteLine("opção escolhida não existe");
                        break;
                }//fim do escolha
            } while (ModificarOpcaoGeral != 0);




        }//fim do metodo 
        public void executarCategoria()
        {  //do 
            do
            {

                Console.WriteLine("\n\nMenu Categoria");
                MenuGeral();
                switch (ModificarOpcaoGeral)
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu anterior");
                        break;
                    case 1:
                        Console.WriteLine("cadastrar categoria");
                        //solicitar os dados
                        Console.WriteLine("Cadastrar Categoria;");
                        int codigo = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("informar descriçao;");
                        string descricao = Console.ReadLine();
                        // criar estrutura 
                        this.controleCategoria = new ControlCategoria(codigo, descricao);
                        Console.WriteLine("Cadastrado com sucesso !");
                        break;
                    case 2:
                        Console.WriteLine("consultar catergoria");
                        this.controleCategoria.Imprimir();
                        break;
                    case 3:
                        Console.WriteLine("Atualizar Categoria");
                        Console.WriteLine("Informar o novo titulo de categoria");
                        string categoria = Console.ReadLine();
                        this.controleCategoria.Atualizar(categoria); Console.WriteLine("Atualizado com sucesso! ");
                        break;
                    case 4:
                        this.controleCategoria = new ControlCategoria();
                        Console.WriteLine("Excluido com sucesso");
                        break;
                    default:
                        Console.WriteLine("Codigo informado não é valido ");
                        break;
                }
            } while (ModificarOpcaoGeral != 0);

        
        }//fim do método 

    }//fim da classe
}//fim do Projeto
