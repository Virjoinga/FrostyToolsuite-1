using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIPlayerStatusEntityData")]
	public class UIPlayerStatusEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPlayerStatus";

		public UIPlayerStatusEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

