using System;
using System.Collections.Generic;
using System.Text;
using davels.models;
namespace davels.Interface
{
    public interface IPatientRepository
    {
        void Add(Patient patient);
        void Update(Patient patient);
        void Delete(int id);
        List<Patient> GetAll();
    }
}
