namespace GSB_2.Models
{
    public class Patient
    {
        //Ceci est une propriété, elle permet d'accèder en lecture et en écriture à notre attribut de classe via les méthodes get set.
        public int PatientId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Firstname { get; set; }
        public int Age { get; set; }
        public bool Gender { get; set; }

        //Ceci est le contructeur par default
        //Il permet de créer une instance de la classe qui nous permettre d'acceder aux méthides et propriété de celle ci
        public Patient() { }

        //Ceci est une surcharge du constructeur, elle permettra la création d'objet User qui sera instancier avec les valeur passer en paramètre
        public Patient(int patientId, int userId, string name, string firstname, int age, bool gender)
        {
            this.PatientId = patientId;   
            this.UserId = userId;   
            this.Name = name;
            this.Firstname = firstname;
            this.Age = age;
            this.Gender = gender;
        }

        //Ceci est une surcharge du constructeur, elle permettra la création d'objet User qui sera instancier avec les valeur passer en paramètre
        public Patient(string name, string firstname)
        {
            this.Name = name;
            this.Firstname = firstname;

        }

        public override string ToString() => Name + " - " + Firstname;
    }
}
