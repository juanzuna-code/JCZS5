using JCZS5.Modelo;
using JCZS5.Utils;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace JCZS5.Repositories
{
    public class PersonRepository
    {
        string _dbPath;
        private SQLiteConnection _conn;
        public string Status { get; set; }
        public PersonRepository(string dbPath)
        {
            _dbPath = dbPath;

        }
        private void Init()
        {
            if (_conn is not null)
            {
                return;
            }
            _conn = new(_dbPath);
            _conn.CreateTable<Persona>();
        }
        public void AddNewPerson(string nombre)
        {
            int result = 0;
            try
            {
                Init();
                if (string.IsNullOrEmpty(nombre))
                {
                    throw new ArgumentException("El nombre es requerido");
                }
                Persona person = new Persona { Nombre = nombre };
                result = _conn.Insert(person);
                Status = string.Format("Dato ingresado");

            }


            catch (Exception ex)
            {
                Status = string.Format("Error" + ex.Message);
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
        public void DeletePersonById(int id)
        {
            try
            {
                Init();
                _conn.Delete<Persona>(id);
                Status = string.Format("El dato ha sido eliminado");
            }
            catch (Exception ex)
            {
                Status = string.Format("Error" + ex.Message);
            }

        }
        public void UpdatePerson(int id, string nuevoNombre)
        {
            try
            {
                Init();
                if (string.IsNullOrEmpty(nuevoNombre))
                    throw new ArgumentException("El nombre es requerido");
                var persona = _conn.Get<Persona>(id);
                persona.Nombre = nuevoNombre;
                _conn.Update(persona);
                Status = string.Format("Persona actualizada correctamente");
            }
            catch (Exception ex)
            {
                Status = string.Format("Error: " + ex.Message);
            }
        }
    }
}
