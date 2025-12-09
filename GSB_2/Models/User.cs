using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace GSB_2.Models
{
    public class User
    {
        //Ceci est une propriété, elle permet d'accèder en lecture et en écriture à notre attribut de classe via les méthodes get set.
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Firstname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool Role { get; set; }

        //Ceci est le contructeur par default
        //Il permet de créer une instance de la classe qui nous permettre d'acceder aux méthides et propriété de celle ci
        public User() { }

        //Ceci est une surcharge du constructeur, elle permettra la création d'objet User qui sera instancier avec les valeur passer en paramètre
        public User(int id, string name, string firstname, bool role)
        {
            this.UserId = id;
            this.Name = name;
            this.Firstname = firstname;
            this.Role = role;
        }
        
        //Ceci est une surcharge du constructeur, elle permettra la création d'objet User qui sera instancier avec les valeur passer en paramètre
        public User(string name, string firstname)
        {
            this.Name = name;
            this.Firstname = firstname;
        }

        //Ceci est une surcharge du constructeur, elle permettra la création d'objet User qui sera instancier avec les valeur passer en paramètre
        public User(int id, string name, string firstname)
        {
            this.UserId = id;
            this.Name = name;
            this.Firstname = firstname;
        }

    }
}
