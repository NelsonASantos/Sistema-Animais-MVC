
namespace SistemaAnimaisMVC.Models
{
    public class Leao : Animal
    {
        public Leao() { }
        public Leao(string nome) : base(nome) { }

        public override string EmitirSom() => "Rugido";
        public override string TipoAlimentacao() => "Carnívoro";
    }
}
