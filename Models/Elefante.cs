namespace SistemaAnimaisMVC.Models
{
    public class Elefante : Animal
    {
        public Elefante() { }
        public Elefante(string nome) : base(nome) { }

        public override string EmitirSom() => "Barrito";
        public override string TipoAlimentacao() => "Herbívoro";
    }
}
