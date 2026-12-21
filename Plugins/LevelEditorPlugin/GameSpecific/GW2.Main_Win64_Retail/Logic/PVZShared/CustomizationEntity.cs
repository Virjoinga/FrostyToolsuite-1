using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CustomizationEntityData")]
	public class CustomizationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Customization";

		public CustomizationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

