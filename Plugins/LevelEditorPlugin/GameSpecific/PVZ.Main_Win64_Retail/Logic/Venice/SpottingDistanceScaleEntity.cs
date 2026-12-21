using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SpottingDistanceScaleEntityData")]
	public class SpottingDistanceScaleEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SpottingDistanceScale";

		public SpottingDistanceScaleEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

