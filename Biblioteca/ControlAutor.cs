using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class ControlAutor
    {
        private Autor autor;

        public ControlAutor()
        {
            autor = new Autor();
        }//fim do construtor

        public ControlAutor(int codigo, string nome, string nacionalidade)
        {
            autor = new Autor(codigo, nome, nacionalidade);
        }//fim do construtor

        public void Imprimir()
        {
            Console.WriteLine(autor.Imprimir());
        }//fim do imprimir

        public void atualizar (int opcao,string dado)
        {
            switch (opcao)
            {
                case 1:
                    this.autor.ModificarNome = dado;
                    Console.WriteLine ("Nome atualizado com sucesso!");
                    break;
                    case 2:
                    this.autor.ModificarNacionalidade= dado;
                    Console.WriteLine("nacionalidade atualizada ocm sucesso!");
                    break;
                    default: Console.WriteLine("opçao nao é validade!");
                    break;




            }//fim do escolha 
                






        }//fim do metodo atualizar
    }//fim da classe
}//fim do projeto
