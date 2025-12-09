namespace GSB_2.Models
{
    public class Liaison
    {
        public int PrescriptionId { get; set; }
        public int MedicineId { get; set; }
        public int Quantity { get; set; }
        public Medicine Medicine { get; set; }

        //Ceci est le contructeur par default
        //Il permet de créer une instance de la classe qui nous permettre d'acceder aux méthides et propriété de celle ci
        public Liaison() { }

        //Ceci est une surcharge du constructeur, elle permettra la création d'objet User qui sera instancier avec les valeur passer en paramètre
        public Liaison(int prescriptionId, int medicineId, int quantity)
        {
            this.PrescriptionId = prescriptionId;
            this.MedicineId = medicineId;
            this.Quantity = quantity;
        }
    }
}
