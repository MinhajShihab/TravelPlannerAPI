using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Tables
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Uname { get; set; }
        public string Pass { get; set; }

        public string Role { get; set; }

        
        public virtual ICollection<Token> Tokens { get; set; }
        public virtual ICollection<Trip> Trips { get; set; }



        

        public User()
        {
            Tokens = new List<Token>();
            Trips = new List<Trip>();
        }
    }
}
