namespace Hidistro.Entities.NewTwoDev
{
    using Hidistro.Entities;
    using System;
    using System.Runtime.CompilerServices;

    [Serializable, TableName("Rogs_Dough_Detail")]
    public class Rogs_Dough_Detail
    {
        [FieldType(FieldType.KeyField), FieldType(FieldType.IncrementField)]
        public int AutoID { get; set; }

        [FieldType(FieldType.CommonField)]
        public int? MainID { get; set; }

        [FieldType(FieldType.CommonField)]
        public int? Fperiod { get; set; }

        [FieldType(FieldType.CommonField)]
        public int ThisAmount { get; set; }

        [FieldType(FieldType.CommonField)]
        public int? AddUp { get; set; }

        [FieldType(FieldType.CommonField)]
        public int? Fuser { get; set; }

        [FieldType(FieldType.CommonField)]
        public DateTime Fdaytime { get; set; }

        [FieldType(FieldType.CommonField)]
        public int? Fsource { get; set; }

        [FieldType(FieldType.CommonField)]
        public int? Medal { get; set; }

        [FieldType(FieldType.CommonField)]
        public string FGuID { get; set; }

        public int Farea { get; set; }
    }
}
