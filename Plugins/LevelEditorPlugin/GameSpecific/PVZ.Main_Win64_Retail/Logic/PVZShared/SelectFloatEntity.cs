using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SelectFloatEntityData")]
	public class SelectFloatEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SelectFloat";
		public override dynamic Realm => Data.Realm;

		public SelectFloatEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

