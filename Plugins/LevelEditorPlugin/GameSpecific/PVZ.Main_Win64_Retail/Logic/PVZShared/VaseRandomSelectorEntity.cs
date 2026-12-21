using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VaseRandomSelectorEntityData")]
	public class VaseRandomSelectorEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VaseRandomSelector";

		public VaseRandomSelectorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

