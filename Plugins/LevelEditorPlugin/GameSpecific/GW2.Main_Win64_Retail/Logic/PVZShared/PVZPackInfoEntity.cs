using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPackInfoEntityData")]
	public class PVZPackInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPackInfo";
		public override dynamic Realm => Data.Realm;

		public PVZPackInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

