using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PropertyInterpolatorEntityData")]
	public class PropertyInterpolatorEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PropertyInterpolator";
		public override dynamic Realm => Data.Realm;

		public PropertyInterpolatorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

