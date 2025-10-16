using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 静态发放
/// </summary>
namespace Hidistro.Entities.NewPage
{
    [Serializable]
    [TableName("Rogs_Smoney_Count")]
    public class Rogs_Smoney_Count
    {
        public int AutoID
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
        public string Freffer
        {
            get;
            set;
        }
        
        [FieldType(FieldType.CommonField)]
        public int FreferrNum
        {
            get;
            set;
        }

        

        [FieldType(FieldType.CommonField)]
        public decimal FDownNmoney
        {
            get;
            set;
        }


        [FieldType(FieldType.CommonField)]
        public int FLevel
        {
            get;
            set;
        }
        [FieldType(FieldType.CommonField)]
        public decimal Smoney
        {
            get;
            set;
        }
        
        [FieldType(FieldType.CommonField)]
        public DateTime Fday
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
        public string FLevelName
        {
            get;
            set;
        }
    }
}
