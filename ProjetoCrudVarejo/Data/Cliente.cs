using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoCrudVarejo.Data
{
    /// <summary>
    /// Representa um cliente com campos encapsulados.
    /// </summary>
    public class Cliente
    {
        private int id;
        private string nome;
        private string telefone;
        private string sexo;

        public int GetId() => id;
        public void SetId(int id) => this.id = id;
        public string GetNome() => nome;
        public void SetNome(string nome) => this.nome = nome;
        public string GetTelefone() => telefone;
        public void SetTelefone(string telefone) => this.telefone = telefone;
        public string GetSexo() => sexo;
        public void SetSexo(string sexo) => this.sexo = sexo;
    }
}
