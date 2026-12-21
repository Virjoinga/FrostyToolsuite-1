using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SelectUIntEntityData")]
	public class SelectUIntEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SelectUInt";
		public override dynamic Realm => Data.Realm;

		public SelectUIntEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

