namespace GSB_2.Models
{
    public class Molecule
    {
        public int MoleculeId { get; set; }
        public string Nom { get; set; }

        //Ceci est le contructeur par default
        //Il permet de créer une instance de la classe qui nous permettre d'acceder aux méthides et propriété de celle ci
        public Molecule() { }

        //Ceci est une surcharge du constructeur, elle permettra la création d'objet User qui sera instancier avec les valeur passer en paramètre
        public Molecule(int moleculeId, string nom)
        {
            this.MoleculeId = moleculeId;
            this.Nom = nom;
        }

        public override string ToString() => Nom;
    }
}
