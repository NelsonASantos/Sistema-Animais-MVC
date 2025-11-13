using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace SistemaAnimaisMVC.Models
{
    public abstract class Animal
    {
        [Key]
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;

        protected Animal() { }  

        protected Animal(string nome)
        {
            Nome = nome;
        }

        public abstract string EmitirSom();
        public abstract string TipoAlimentacao();
    }
}


