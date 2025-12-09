using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GSB_2.Models
{
    public class Prescription
    {
        //Ceci est une propriété, elle permet d'accèder en lecture et en écriture à notre attribut de classe via les méthodes get set.
        public int PrescriptionId { get; set; }
        [Browsable(false)]
        public int PatientId { get; set; }
        [Browsable(false)]
        public int UserId { get; set; }
        public string Patient { get; set; }
        public string Medecin { get; set; }
        public string Medicine { get; set; }
        public int Quantity { get; set; }
        public DateTime Validity { get; set; }

        //Ceci est le contructeur par default
        //Il permet de créer une instance de la classe qui nous permettre d'acceder aux méthides et propriété de celle ci
        public Prescription() { }

        //Ceci est une surcharge du constructeur, elle permettra la création d'objet User qui sera instancier avec les valeur passer en paramètre
        public Prescription(int prescriptionId, DateTime validity, string nameUser, string namePatient, string nameMedicine, int quantity)
        {
            this.PrescriptionId = prescriptionId;
            this.Validity = validity;
            this.Patient = nameUser;
            this.Medecin = namePatient;
            this.Medicine = nameMedicine;
            this.Quantity = quantity;
        }

        //Ceci est une surcharge du constructeur, elle permettra la création d'objet User qui sera instancier avec les valeur passer en paramètre
        public Prescription(int prescriptionId, int patientId, int userId, DateTime validity, string nameUser, string namePatient, string nameMedicine, int quantity)
        {
            this.PrescriptionId = prescriptionId;
            this.PatientId = patientId;
            this.UserId = userId;
            this.Validity = validity;
            this.Patient = nameUser;
            this.Medecin = namePatient;
            this.Medicine = nameMedicine;
            this.Quantity = quantity;
        }

    }
}
