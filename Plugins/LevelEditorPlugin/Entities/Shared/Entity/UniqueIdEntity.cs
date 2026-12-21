using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "UniqueIdEntityData")]
	public class UniqueIdEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UniqueId";
		public override dynamic Realm => Data.Realm;

		public UniqueIdEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

