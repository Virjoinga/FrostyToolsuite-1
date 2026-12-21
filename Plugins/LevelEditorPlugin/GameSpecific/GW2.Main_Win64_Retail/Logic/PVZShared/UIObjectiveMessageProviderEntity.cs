using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIObjectiveMessageProviderEntityData")]
	public class UIObjectiveMessageProviderEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIObjectiveMessageProvider";

		public UIObjectiveMessageProviderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

