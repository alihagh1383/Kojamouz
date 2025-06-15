using MongoDB.Bson.Serialization.Attributes;

namespace Common.Type.Db
{
    public class Id
    {
        private Guid _Id { get; set; }
        [BsonGuidRepresentation(MongoDB.Bson.GuidRepresentation.CSharpLegacy)]
        public Guid Value
        {
            get => _Id; set
            {
                _Id = value;
            }
        }
        public Id() { }
        public Id(Guid id) { Value = id; }

        public static implicit operator Guid(Id id) { return id._Id; }
        public static implicit operator Id(Guid guid) { return new Id(guid); }
        public override string ToString() => _Id.ToString();
    }
}
