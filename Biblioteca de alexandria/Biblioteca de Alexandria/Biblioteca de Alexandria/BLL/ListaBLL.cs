using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca_de_Alexandria.Models;
using Biblioteca_de_Alexandria.DAL;

namespace Biblioteca_de_Alexandria.BLL
{

    public class ListaDesejoBLL
    {
        public static void validaInclusao(ListaDesejo umaLista)
        {
            Erro.setErro(false);

            //VER SE FOI SELECIONADO NO COMBO BOX
            if (umaLista.getCdLivro() <= 0)
            {
                Erro.setErro(true);
                Erro.setMsg("Selecione um livro válido para adicionar à lista!");
                return;
            }

            // VER NA DAL PRA VER SE N TEM DOIS LIVRO IGUAL

            if (!Erro.getErro())
            {
                ListaDesejoDAL.salvarDesejo(umaLista);
            }
        }

        public static void validaExclusao(int cdUsuario, int cdLivro)
        {
            Erro.setErro(false);

            // CD VÁLIDOS
            if (cdUsuario <= 0 || cdLivro <= 0)
            {
                Erro.setErro(true);
                Erro.setMsg("Dados inválidos para exclusão!");
                return;
            }

            //CHAMA A DAL DE EXCLUSÃO
            if (!Erro.getErro())
            {
                ListaDesejoDAL.excluirDesejo(cdUsuario, cdLivro);
            }
        }

    }
}
