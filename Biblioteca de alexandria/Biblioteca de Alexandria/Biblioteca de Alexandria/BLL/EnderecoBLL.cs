using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca_de_Alexandria.DAL;
using Biblioteca_de_Alexandria.Models;



namespace Biblioteca_de_Alexandria.BLL
{
   
    public class EnderecoBLL
    {
        public static void validaDados(Endereco umEndereco)
        {
            Erro.setErro(false);

            // CEP VAZIO OU BRANCO
            if (string.IsNullOrWhiteSpace(umEndereco.getCEP()))
            {
                Erro.setErro(true);
                Erro.setMsg("O CEP é obrigatório!");
                return;
            }

            // RUA VAZIA OU EM BRANCO
            if (string.IsNullOrWhiteSpace(umEndereco.getRua()))
            {
                Erro.setErro(true);
                Erro.setMsg("O campo Rua é obrigatório!");
                return;
            }

            // BAIRRO VAZIO OU EM BRANCO
            if (string.IsNullOrWhiteSpace(umEndereco.getBairro()))
            {
                Erro.setErro(true);
                Erro.setMsg("O campo Bairro é obrigatório!");
                return;
            }

            // CIDADE VAZIA OU EM BRANCO
            if (string.IsNullOrWhiteSpace(umEndereco.getCidade()))
            {
                Erro.setErro(true);
                Erro.setMsg("O campo Cidade é obrigatório!");
                return;
            }

            // ESTADO VAZIO OU EM BRANCO OU COM MAIS DE DOIS CARACTERES
            if (string.IsNullOrWhiteSpace(umEndereco.getEstado()) || umEndereco.getEstado().Length != 2)
            {
                Erro.setErro(true);
                Erro.setMsg("UF inválida!");
                return;
            }

            //ENTRA NA DAL PRA CADASTRAR
            if (!Erro.getErro())
            {
                EnderecoDAL.cadastrarEndereco(umEndereco);
            }
        }
    }
}
