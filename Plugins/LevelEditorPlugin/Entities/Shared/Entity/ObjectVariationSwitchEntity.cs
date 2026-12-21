using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "ObjectVariationSwitchEntityData")]
	public class ObjectVariationSwitchEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ObjectVariationSwitch";

		public ObjectVariationSwitchEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

