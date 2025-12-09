using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSB_2.Models
{
    public class Medicine
    {
        //Ceci est une propriété, elle permet d'accèder en lecture et en écriture à notre attribut de classe via les méthodes get set.
        public int MedicineId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public int Dosage { get; set; }
        public string Description { get; set; }
        public string Molecule { get; set; }

        //Ceci est le contructeur par default
        //Il permet de créer une instance de la classe qui nous permettre d'acceder aux méthides et propriété de celle ci
        public Medicine() { }

        //Ceci est une surcharge du constructeur, elle permettra la création d'objet User qui sera instancier avec les valeur passer en paramètre
        public Medicine(int medicineId, int userId, string name, int dosage, string description, string molecule)
        {
            this.MedicineId = medicineId;   
            this.UserId = userId;   
            this.Name = name;
            this.Dosage = dosage;
            this.Description = description;
            this.Molecule = molecule;
        }
        
        //Ceci est une surcharge du constructeur, elle permettra la création d'objet User qui sera instancier avec les valeur passer en paramètre
        public Medicine(int medicineId, string name, int dosage, string description, string molecule)
        {
            this.MedicineId = medicineId;   
            this.Name = name;
            this.Dosage = dosage;
            this.Description = description;
            this.Molecule = molecule;
        }
        
        //Ceci est une surcharge du constructeur, elle permettra la création d'objet User qui sera instancier avec les valeur passer en paramètre
        public Medicine( string name)
        { 
            this.Name = name;
        }

    }
}
