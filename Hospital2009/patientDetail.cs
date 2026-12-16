using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Linq.Mapping;

namespace Hospital2009
{
    public class PatientsAll : Patient
    {

        private int _serviceTypeId;

        public int serviceTypeId
        {
            get { return _serviceTypeId; }
            set { _serviceTypeId = value; }
        }


        private string _serviceDesc;

        [Column(Storage = "_serviceDesc", DbType = "VarChar(30)")]
        public string serviceDesc
        {
            get { return _serviceDesc; }
            set
            {
                _serviceDesc = value;
            }
        }

        public bool isIndoor;

        public string feesWord
        {
            get
            {
                string s = "";

                char[] cs = feesCharged.ToString().ToCharArray();
                string[] ws = { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };

                foreach (char ch in cs)
                {
                    s = s + " " + ws[int.Parse(ch.ToString())];
                }
                return s;
            }
            set { ;}
        }
    }
}

