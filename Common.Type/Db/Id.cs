using MongoDB.Bson.Serialization.Attributes;

namespace Common.Type.Db
{
    public class Id
    {
        [BsonGuidRepresentation(MongoDB.Bson.GuidRepresentation.CSharpLegacy)]
        public Guid _Id { get; private set; }
        public Id() { }
        public Id(Guid id) { _Id = id; }


        public static implicit operator Guid(Id id) { return id._Id; }
        public static implicit operator Id(Guid guid) { return new Id(guid); }
        public override string ToString() => _Id.ToString();
    }
}
