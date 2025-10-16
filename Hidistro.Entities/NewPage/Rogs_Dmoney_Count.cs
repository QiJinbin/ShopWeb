using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 发放
/// </summary>
namespace Hidistro.Entities.NewPage
{
    [Serializable]
    [TableName("Rogs_Dmoney_Count")]
    public class Rogs_Dmoney_Count
    {
        public int AutoID
        {
            get;
            set;
        }

        [FieldType(FieldType.CommonField)]
        public string MainID
        {
            get;
            set;
        }
        
        [FieldType(FieldType.CommonField)]
        public string Fperiod
        {
            get;
            set;
        }

        

        [FieldType(FieldType.CommonField)]
        public int Fplan
        {
            get;
            set;
        }

        [FieldType(FieldType.CommonField)]
        public string Fuser
        {
            get;
            set;
        }
        [FieldType(FieldType.CommonField)]
        public decimal Finput
        {
            get;
            set;
        }
        [FieldType(FieldType.CommonField)]
        public decimal Dmoney
        {
            get;
            set;
        }
        [FieldType(FieldType.CommonField)]
        public decimal Nmoney
        {
            get;
            set;
        }
        [FieldType(FieldType.CommonField)]
        public decimal Fmoney
        {
            get;
            set;
        }
        [FieldType(FieldType.CommonField)]
        public DateTime Fdaytime
        {
            get;
            set;
        }
        [FieldType(FieldType.CommonField)]
        public int Fstate
        {
            get;
            set;
        }

        public string FstateName
        {
            get;
            set;
        }
        
        public string FuserName
        {
            get;
            set;
        }
    }
}
