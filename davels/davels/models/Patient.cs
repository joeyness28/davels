using System;
using System.Collections.Generic;
using System.Text;

namespace davels.models
{
    public class Patient
    {
        public int PatientID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Diagnosis { get; set; }
        public string ContactNo { get; set; }
        public string Address { get; set; }
    }
}
