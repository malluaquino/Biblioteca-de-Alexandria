using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca_de_Alexandria.DAL;
using Biblioteca_de_Alexandria.Models;
using System.Text.RegularExpressions;// Necessário para o REGEX

namespace Biblioteca_de_Alexandria.BLL
{
    
    public class UsuarioBLL
    {
        public static void validaDados(Usuario umUsuario, Endereco umEndereco)
        {
            Erro.setErro(false);

            // nome vazio
            if (string.IsNullOrWhiteSpace(umUsuario.getNome()))
            {
                Erro.setErro(true);
                Erro.setMsg("O nome é obrigatório!");
                return;
            }

            // REGEX de E-mail (valida de a forma do email ta certa)
            string padraoEmail = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(umUsuario.getEmail(), padraoEmail))
            {
                Erro.setErro(true);
                Erro.setMsg("Formato de e-mail inválido!");
                return;
            }

            //  REGEX de Telefone
            // Aceita (11) 99999-9999 ou 11999999999
            string padraoTelefone = @"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$";
            if (!Regex.IsMatch(umUsuario.getTelefone(), padraoTelefone))
            {
                Erro.setErro(true);
                Erro.setMsg("Formato de telefone inválido! Use (XX) XXXXX-XXXX");
                return;
            }

            //senha de 4 caracteres
            if (umUsuario.getSenha().Length < 4)
            {
                Erro.setErro(true);
                Erro.setMsg("A senha deve ter pelo menos 4 caracteres!");
                return;
            }

            if (umUsuario.getUser().ToLower().StartsWith("admin_"))
            {
                umUsuario.setIc_admin(true);
            }
            else
            {
                umUsuario.setIc_admin(false);
            }

            
            if (!Erro.getErro())
            {
                // Criptografa a senha usando a Model
                umUsuario.setSenha(Criptografia.GerarHash(umUsuario.getSenha()));

                
            }
        
        }
    }
}
