using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZSaveGetValueEntityData")]
	public class PVZSaveGetValueEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSaveGetValue";
		public override dynamic Realm => Data.Realm;

		public PVZSaveGetValueEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

