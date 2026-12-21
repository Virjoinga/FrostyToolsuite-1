using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SelectIntEntityData")]
	public class SelectIntEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SelectInt";
		public override dynamic Realm => Data.Realm;

		public SelectIntEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

