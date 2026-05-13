using JCZS5.Utils;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace JCZS5.Repositories
{
   public class PersonaRepository
    {
        string _dbPath;
        private SQLiteConnection _conn;
        public string Status { get; set; }
        public PersonaRepository(string dbPath)
        {
            _dbPath = dbPath;
            
        }
        private void Init()
        {
         if(_conn is not null)
            {
                return;
            }
            _conn = new (_dbPath);
            _conn.CreateTable<Persona>();
        }
        public void AddNewPerson(string name)
        {
           int  result = 0;
            try
            {
                Init();
                if (string.IsNullOrEmpty(name))
                {
                    throw new ArgumentException("El nombre es requerido");
                    Persona person = new Persona { Name = name };   
                    result = _conn.Insert(person);
                 Status = string.Format("Dato ingresado");
                }

            }
            catch (Exception ex)
            {
                Status = string.Format("Error" +ex.Message);
            }
        }
        public List<Persona> GetAllPersons()
        {
            try
            {
                Init();
                return _conn.Table<Persona>().ToList();
            }
            catch (Exception ex)
            {
                Status = string.Format("Error" + ex.Message);
            }
            return new List<Persona>();
        }
        }
}
