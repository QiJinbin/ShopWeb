namespace Hidistro.Entities.NewTwoDev
{
    using Hidistro.Entities;
    using System;
    using System.Runtime.CompilerServices;

    [Serializable, TableName("Rogs_HubeiDay")]
    public class Rogs_HubeiDay
    {
        [FieldType(FieldType.KeyField), FieldType(FieldType.IncrementField)]
        public int AutoID { get; set; }

        [FieldType(FieldType.CommonField)]
        public int FAmount { get; set; }

        [FieldType(FieldType.CommonField)]
        public int OrderSum { get; set; }

        [FieldType(FieldType.CommonField)]
        public int FType { get; set; }

        [FieldType(FieldType.CommonField)]
        public int FinishState { get; set; }

        public string Period { get; set; }


        [FieldType(FieldType.CommonField)]
        public DateTime CreateDate { get; set; }

        [FieldType(FieldType.CommonField)]
        public DateTime ProcessDate { get; set; }
    }
}
