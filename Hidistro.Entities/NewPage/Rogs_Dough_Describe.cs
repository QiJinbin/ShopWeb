using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 区域
/// </summary>
namespace Hidistro.Entities.NewPage
{
    [Serializable]
    [TableName("Rogs_Dough_Describe")]
    public class Rogs_Dough_Describe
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
        public DateTime FBegin
        {
            get;
            set;
        }

        

        [FieldType(FieldType.CommonField)]
        public DateTime FEnd
        {
            get;
            set;
        }

        [FieldType(FieldType.CommonField)]
        public int FSeq
        {
            get;
            set;
        }
       
    }
}
