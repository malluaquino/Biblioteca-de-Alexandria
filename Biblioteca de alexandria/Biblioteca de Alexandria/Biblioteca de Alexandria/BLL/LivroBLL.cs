using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca_de_Alexandria.DAL;
using Biblioteca_de_Alexandria.Models;

namespace Biblioteca_de_Alexandria.BLL
{

    public class LivroBLL
    {
        public static void validaDados(Livro umLivro)
        {
            Erro.setErro(false);

            // TITULO VAZIO OU EM BRANCO
            if (string.IsNullOrWhiteSpace(umLivro.getTitulo()))
            {
                Erro.setErro(true);
                Erro.setMsg("O título do livro é obrigatório!");
                return;
            }

            // AUTOR VAZIO OU EM BRANCO
            if (string.IsNullOrWhiteSpace(umLivro.getAutor()))
            {
                Erro.setErro(true);
                Erro.setMsg("O nome do autor é obrigatório!");
                return;
            }

            //NEM NO FUTURO NEM MUITO NO PASSADO
            int anoAtual = DateTime.Now.Year;//PEGA O ANO ATUAL
            if (umLivro.getAno() < 1450 || umLivro.getAno() > anoAtual + 1)
            {
                Erro.setErro(true);
                Erro.setMsg("O ano do livro parece inválido!");
                return;
            }

            // EDITORA EM BRANCO OU VAZIA
            if (string.IsNullOrWhiteSpace(umLivro.getEditora()))
            {
                Erro.setErro(true);
                Erro.setMsg("A editora é obrigatória!");
                return;
            }
            
        }

        // PRA USAR NA EXCLUSÃO
        public static void validaId(int id)
        {
            Erro.setErro(false);
            if (id <= 0)
            {
                Erro.setErro(true);
                Erro.setMsg("Selecione um livro válido para esta operação!");
            }
        }
    }
}
