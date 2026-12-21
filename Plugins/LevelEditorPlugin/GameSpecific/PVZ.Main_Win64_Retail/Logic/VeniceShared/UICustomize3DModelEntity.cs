using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICustomize3DModelEntityData")]
	public class UICustomize3DModelEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICustomize3DModel";
		public override dynamic Realm => Data.Realm;

		public UICustomize3DModelEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

