using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "ObjectVariationMultiSwitchEntityData")]
	public class ObjectVariationMultiSwitchEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ObjectVariationMultiSwitch";

		public ObjectVariationMultiSwitchEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

