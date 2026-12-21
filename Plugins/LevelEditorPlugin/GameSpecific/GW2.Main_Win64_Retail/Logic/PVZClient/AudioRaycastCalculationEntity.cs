using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AudioRaycastCalculationEntityData")]
	public class AudioRaycastCalculationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AudioRaycastCalculation";

		public AudioRaycastCalculationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

