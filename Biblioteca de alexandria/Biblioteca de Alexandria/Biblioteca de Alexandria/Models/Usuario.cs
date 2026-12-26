using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_de_Alexandria.Models
{
     public class Usuario
    {
            private int cd_usuario;
            private String nome;
            private String user;
            private String email;
            private String senha;
            private String telefone;
            private bool ic_admin;
            private int cd_end;

            public void setCd_usuario(int _cd_usuario) { cd_usuario = _cd_usuario; }
            public int getCd_usuario() { return cd_usuario; }

            public void setNome(String _nome) { nome = _nome; }
            public String getNome() { return nome; }

            public void setUser(String _user) { user = _user; }
            public String getUser() { return user; }

            public void setEmail(String _email) { email = _email; }
            public String getEmail() { return email; }

            public void setSenha(String _senha) { senha = _senha; }
            public String getSenha() { return senha; }

            public void setTelefone(String _telefone) { telefone = _telefone; }
            public String getTelefone() { return telefone; }

            public void setIc_admin(bool _ic_admin) { ic_admin = _ic_admin; }
            public bool getIc_admin() { return ic_admin; }

            public void setCd_end(int _cd_end) { cd_end = _cd_end; }
            public int getCd_end() { return cd_end; }


    }
}
