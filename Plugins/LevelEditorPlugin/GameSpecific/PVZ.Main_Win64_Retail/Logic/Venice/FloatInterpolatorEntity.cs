using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "FloatInterpolatorEntityData")]
	public class FloatInterpolatorEntity : PropertyInterpolatorEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FloatInterpolator";
		public override dynamic Realm => Data.Realm;

		public FloatInterpolatorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

