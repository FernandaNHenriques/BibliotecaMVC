using Microsoft.EntityFrameworkCore;
using P1504_MVCBiblio3_PROG21.Models;

namespace P1504_MVCBiblio3_PROG21.Data
{
    public class P1504_MVCBiblio3_PROG21Context : DbContext
    { 
        //1.Dados
        // Declaração e inicialização de tabelas
        // Dinâmicas - uma para cada modelo ou classe

        public DbSet<Leitor> Leitores { get; set; } 

        public DbSet<Livro> Livros { get; set; }

        public DbSet<Requisicao> Requisicoes { get; set; }





        //2. Funções
        //2.1 Função Construtora

        public P1504_MVCBiblio3_PROG21Context(
            DbContextOptions<P1504_MVCBiblio3_PROG21Context> options)
            : base(options)
        {
         // Construtor da classe que recebe as opções de configuração do contexto
        }// Fim do construtor.


    }// Fim da classe P1504_MVCBiblio3_PROG21Context.
}// Fim do namespace P1504_MVCBiblio3_PROG21.Data
