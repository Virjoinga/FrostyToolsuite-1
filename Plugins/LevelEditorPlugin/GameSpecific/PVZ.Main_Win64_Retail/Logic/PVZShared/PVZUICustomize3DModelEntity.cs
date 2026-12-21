using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZUICustomize3DModelEntityData")]
	public class PVZUICustomize3DModelEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUICustomize3DModel";
		public override dynamic Realm => Data.Realm;

		public PVZUICustomize3DModelEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

