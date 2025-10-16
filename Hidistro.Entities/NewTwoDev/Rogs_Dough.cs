namespace Hidistro.Entities.NewTwoDev
{
    using Hidistro.Entities;
    using System;
    using System.Runtime.CompilerServices;

    [Serializable, TableName("Rogs_Dough")]
    public class Rogs_Dough
    {
        [FieldType(FieldType.KeyField), FieldType(FieldType.IncrementField)]
        public int AutoID { get; set; }

        [FieldType(FieldType.CommonField)]
        public int Farea { get; set; }

        [FieldType(FieldType.CommonField)]
        public DateTime FstartTime { get; set; }

        [FieldType(FieldType.CommonField)]
        public DateTime FendTime { get; set; }

        [FieldType(FieldType.CommonField)]
        public string Ftime { get; set; }

        [FieldType(FieldType.CommonField)]
        public int Famount { get; set; }

        [FieldType(FieldType.CommonField)]
        public int Finishamount { get; set; }

        [FieldType(FieldType.CommonField)]
        public int Fperiod { get; set; }

        [FieldType(FieldType.CommonField)]
        public int Fclear { get; set; }

        [FieldType(FieldType.CommonField)]
        public int Fstate { get; set; }

        [FieldType(FieldType.CommonField)]
        public int Fdisplay { get; set; }

        [FieldType(FieldType.CommonField)]
        public int Fupamount { get; set; }

        public string FstartTimeStr { get; set; }

        public string FendTimeStr { get; set; }

        public string FareaName { get; set; }

        public string FclearName { get; set; }

        public string FstateName { get; set; }

        public string FdisplayName { get; set; }
    }
}
